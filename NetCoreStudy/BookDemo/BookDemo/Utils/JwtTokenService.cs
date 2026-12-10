using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BookDemo.Models.VO;
using BookDemo.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
namespace BookDemo.Utils
{
    public class JwtTokenService
    {
        //private readonly IConfiguration _configuration;

        //public JwtTokenService(IConfiguration configuration)
        //{
        //    _configuration = configuration;
        //}

        private readonly IOptions<JwtOptions> _jwtOptions;

        public JwtTokenService(IOptions<JwtOptions> jwtOptions)
        {
            _jwtOptions = jwtOptions;
        }

        public string CreateToken(LoginResultVO result)
        {
            ////!:告诉编译器，我确定它不为空
            ////密钥，用来给令牌签名，防止令牌被篡改
            //string secretKey = _configuration["Jwt:SecretKey"]!;
            ////签发人，标记这个令牌是谁发出来的
            //string issuer = _configuration["Jwt:Issuer"]!;
            ////接收人：代表这个令牌给谁用的
            //string audience = _configuration["Jwt:Audience"]!;
            //// 定义变量，解析成功赋值，失败给默认值
            //int expireMinutes;
            //if (!int.TryParse(_configuration["Jwt:ExpireMinutes"], out expireMinutes))
            //{
            //    // 解析失败，设置默认过期时间
            //    expireMinutes = 60;
            //}

            JwtOptions opt = _jwtOptions.Value;

            string secretKey = opt.SecretKey;
            string issuer = opt.Issuer;
            string audience = opt.Audience;
            int expireMinutes = opt.ExpireMinutes;


            //准备签名用的密钥对象
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            SigningCredentials credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, result.UserId.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, result.UserName));
            claims.Add(new Claim("NickName", result.NickName ?? result.UserName));

            JwtSecurityToken token = new JwtSecurityToken(
                issuer:issuer,
                audience:audience,
                claims:claims,
                expires:DateTime.Now.AddMinutes(expireMinutes),
                signingCredentials:credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
