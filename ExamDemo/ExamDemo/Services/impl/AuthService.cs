// 文件路径：/Services/Impl/AuthService.cs
using System;
using System.Diagnostics;
using ExamDemo.Infrastructure;
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using ExamDemo.Repositories;

namespace ExamDemo.Services.Impl
{
    /// <summary>认证业务实现</summary>
    public class AuthService : IAuthService
    {
        private static readonly TimeSpan CaptchaExpiry = TimeSpan.FromMinutes(5);

        /// <summary>同一账号 + IP 连续失败达到该次数后锁定 15 分钟</summary>
        private const int LoginMaxFailCount = 5;

        /// <summary>累计失败达到该次数后要求输入图形验证码</summary>
        private const int LoginCaptchaThreshold = 3;

        //TimeSpan：表示一段时间间隔的类型
        private static readonly TimeSpan LoginFailExpiry = TimeSpan.FromMinutes(15);

        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly ILogService _logService;
        private readonly IRedisHelper _redisHelper;

        public AuthService(IUserRepository userRepository, IRoleRepository roleRepository,
            ILogService logService, IRedisHelper redisHelper)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _logService = logService;
            _redisHelper = redisHelper;
        }

        //生成验证码
        public Result<CaptchaVO> GetCaptcha()
        {
            try
            {
                string code;
                var imageBase64 = CaptchaHelper.Generate(out code);
                var captchaId = Guid.NewGuid().ToString("N");

                _redisHelper.Set(RedisKeys.Captcha(captchaId), code, CaptchaExpiry);

                return Result<CaptchaVO>.Ok(new CaptchaVO
                {
                    CaptchaId = captchaId,
                    ImageBase64 = imageBase64
                });
            }
            catch (Exception ex)
            {
                Trace.WriteLine("[AuthService] 生成验证码失败：" + ex);
                return Result<CaptchaVO>.Fail(500, "验证码服务不可用，请稍后重试");
            }
        }

        public Result Register(RegisterRequest request, string clientIp, string requestUrl)
        {
            try
            {
                // 1. 验证码：先取后删，保证一次性（成功失败都作废）
                var captchaKey = RedisKeys.Captcha(request.CaptchaId);
                var expectedCode = _redisHelper.Get(captchaKey);
                _redisHelper.Delete(captchaKey);

                if (string.IsNullOrEmpty(expectedCode) ||
                    !string.Equals(expectedCode, request.CaptchaCode, StringComparison.OrdinalIgnoreCase))
                {
                    _logService.Write(null, request.UserName, OperationTypeEnum.Register,
                        requestUrl, clientIp, "验证码错误或已失效", false);
                    return Result.Fail(400, "验证码错误或已失效，请重新获取");
                }

                // 2. 用户名判重
                if (_userRepository.ExistsUserName(request.UserName))
                {
                    _logService.Write(null, request.UserName, OperationTypeEnum.Register,
                        requestUrl, clientIp, "用户名已存在", false);
                    return Result.Fail(400, "用户名已存在，请更换用户名");
                }

                // 3. 默认角色：普通用户
                var defaultRole = _roleRepository.GetByRoleCode(RoleCodes.User);
                if (defaultRole == null)
                {
                    _logService.Write(null, request.UserName, OperationTypeEnum.Register,
                        requestUrl, clientIp, "系统未初始化「普通用户」角色", false);
                    return Result.Fail(500, "系统初始化数据缺失，请联系管理员");
                }

                // 4. 创建用户：密码 BCrypt 加密，用户与角色关系一次提交
                var now = DateTime.Now;
                var user = new User
                {
                    UserName = request.UserName,
                    Password = PasswordHelper.Hash(request.Password),
                    IsBanned = false,
                    CreateTime = now,
                    UpdateTime = now
                };
                //一个用户可以有多个角色
                user.UserRoles.Add(new UserRole { RoleId = defaultRole.Id, CreateTime = now });

                _userRepository.Add(user);
                
                //防止用户拿着不存在的账号一直注册，导致注册后去登录就显示锁定
                _redisHelper.Delete(RedisKeys.LoginFail(request.UserName,clientIp));
                _redisHelper.Delete(RedisKeys.LoginLock(request.UserName, clientIp));
                // 5. 成功日志（不记录密码、验证码明文）
                _logService.Write(user.Id, user.UserName, OperationTypeEnum.Register,
                    requestUrl, clientIp, "注册成功，已分配「普通用户」角色", true);

                return Result.Ok("注册成功");
            }
            catch (Exception ex)
            {
                Trace.WriteLine("[AuthService] 注册异常：" + ex);
                _logService.Write(null, request.UserName, OperationTypeEnum.Register,
                    requestUrl, clientIp, "注册异常", false);
                return Result.Fail(500, "系统异常，请稍后重试");
            }
        }

        //删除Redis里面的图形验证码
        public void RemoveCaptcha(string captchaId)
        {
            if (string.IsNullOrWhiteSpace(captchaId))
            {
                return;
            }

            try
            {
                _redisHelper.Delete(RedisKeys.Captcha(captchaId));
            }
            catch (Exception ex)
            {
                // 缓存异常不影响主流程，验证码会依靠 5 分钟 TTL 自然过期
                Trace.WriteLine("[AuthService] 删除验证码失败：" + ex);
            }
        }

        public Result<LoginVO> Login(LoginRequest request, string clientIp, string requestUrl)
        {
            try
            {
                var failKey = RedisKeys.LoginFail(request.UserName, clientIp);
                var lockKey = RedisKeys.LoginLock(request.UserName, clientIp);

                var failCount = 0;
                int.TryParse(_redisHelper.Get(failKey), out failCount);

                // 1. 累计失败 ≥3 次后要求图形验证码
                if (failCount >= LoginCaptchaThreshold)
                {
                    if (string.IsNullOrWhiteSpace(request.CaptchaId) || string.IsNullOrWhiteSpace(request.CaptchaCode))
                    {
                        IncrementLoginFail(failKey, lockKey);
                        _logService.Write(null, request.UserName, OperationTypeEnum.Login,
                            requestUrl, clientIp, "验证码未填写", false);
                        return Result<LoginVO>.Fail(400, "验证码不能为空",
                            new LoginVO { NeedCaptcha = true });
                    }

                    var captchaKey = RedisKeys.Captcha(request.CaptchaId);
                    var expectedCode = _redisHelper.Get(captchaKey);
                    // 验证码校验后无论成败立即删除，保证一次性
                    _redisHelper.Delete(captchaKey);

                    if (string.IsNullOrEmpty(expectedCode) ||
                        !string.Equals(expectedCode, request.CaptchaCode, StringComparison.OrdinalIgnoreCase))
                    {
                        IncrementLoginFail(failKey, lockKey);
                        _logService.Write(null, request.UserName, OperationTypeEnum.Login,
                            requestUrl, clientIp, "验证码错误或已失效", false);
                        return Result<LoginVO>.Fail(400, "验证码错误或已失效，请重新获取",
                            new LoginVO { NeedCaptcha = true });
                    }
                }

                // 2. 账号 + IP 锁定检查：锁定期内密码正确也拒绝，不计数、不延长锁定
                if (_redisHelper.Get(lockKey) != null)
                {
                    _logService.Write(null, request.UserName, OperationTypeEnum.Login,
                        requestUrl, clientIp, "账号已锁定", false);
                    return Result<LoginVO>.Fail(400, "尝试次数过多，请 15 分钟后再试", new LoginVO());
                }

                // 3. 账号存在性 + 密码校验：对外统一提示，防账号枚举
                var user = _userRepository.GetByUserName(request.UserName);
                //if (user == null)
                //{
                //    _logService.Write(null, null,
                //        OperationTypeEnum.Login, requestUrl, clientIp, "该账号不存在");
                //    return Result<LoginVO>.Fail()
                //}
                if (user == null ||!PasswordHelper.Verify(request.Password, user.Password))
                {
                    var count = IncrementLoginFail(failKey, lockKey);
                    _logService.Write(null, request.UserName, OperationTypeEnum.Login,
                        requestUrl, clientIp, user == null ? "账号不存在" : "密码错误", false);
                    return Result<LoginVO>.Fail(401, user==null?"该账号不存在，请先注册":"账号或密码错误",
                        new LoginVO { NeedCaptcha = count >= LoginCaptchaThreshold });
                }

                // 4. 密码正确后再判断封禁，封禁不计数
                if (user.IsBanned)
                {
                    _logService.Write(user.Id, user.UserName, OperationTypeEnum.Login,
                        requestUrl, clientIp, "账号已封禁", false);
                    return Result<LoginVO>.Fail(403, "该账号已被封号", new LoginVO());
                }

                // 5. 登录成功：失败计数清零、更新最近登录时间、写日志
                _redisHelper.Delete(failKey);
                _userRepository.UpdateLastLoginTime(user.Id, DateTime.Now);
                _logService.Write(user.Id, user.UserName, OperationTypeEnum.Login,
                    requestUrl, clientIp, "登录成功", true);

                return Result<LoginVO>.Ok(new LoginVO
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    NeedCaptcha = false,
                    RedirectUrl = "/Home/Index"
                }, "登录成功");
            }
            catch (Exception ex)
            {
                Trace.WriteLine("[AuthService] 登录异常：" + ex);
                _logService.Write(null, request.UserName, OperationTypeEnum.Login,
                    requestUrl, clientIp, "登录异常", false);
                return Result<LoginVO>.Fail(500, "系统异常，请稍后重试");
            }
        }

        /// <summary>
        /// 失败次数 +1（15 分钟滑动窗口）；达到 5 次时写入锁定并清空计数，
        /// 锁定到期后自然从 0 重新开始。
        /// </summary>
        private long IncrementLoginFail(string failKey, string lockKey)
        {
            var count = _redisHelper.Increment(failKey, LoginFailExpiry);
            if (count >= LoginMaxFailCount)
            {
                _redisHelper.Set(lockKey, "1", LoginFailExpiry);
                _redisHelper.Delete(failKey);
            }

            return count;
        }
    }
}