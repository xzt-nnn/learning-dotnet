/* =====================================================================
   权限管理系统 Demo —— 建库 / 建表 / 初始化数据脚本
   适用环境：SQL Server 2022
   执行方式：SSMS 中打开后整体执行（F5），或 sqlcmd -S . -i 本文件
   说明：
     1. 权限相关 4 张表（Modules/Links/ModuleLink/RoleModule）已按新需求改为扁平模块结构
     2. 若检测到旧结构（Modules 含 ModuleCode/ParentId），脚本会自动重建这 4 张表，
        仅清理这 4 张表的数据，Users/Roles/UserRole/OperationLog 数据保持不变
     3. 脚本可重复执行，已是新结构时不会重复重建或重复插入种子数据
     4. admin 密码哈希需替换后才能登录，替换方法见第 5 节注释
   ===================================================================== */

SET NOCOUNT ON;
GO

/* ---------------------------------------------------------------------
   1. 创建数据库
   --------------------------------------------------------------------- */
IF DB_ID(N'PermissionSystem') IS NULL
BEGIN
    CREATE DATABASE PermissionSystem;
END
GO

USE PermissionSystem;
GO

/* ---------------------------------------------------------------------
   2. 建表（8 张，按外键依赖顺序创建）
   --------------------------------------------------------------------- */

-- 2.1 用户表
IF OBJECT_ID(N'Users', N'U') IS NULL
CREATE TABLE Users (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,              -- 用户主键ID
    UserName NVARCHAR(50) NOT NULL UNIQUE,            -- 用户名，唯一
    Password NVARCHAR(256) NOT NULL,                  -- BCrypt 加密后的密码
    IsBanned BIT NOT NULL DEFAULT 0,                  -- 是否封禁 0否 1是
    LastLoginTime DATETIME NULL,                      -- 最后登录时间
    Remark NVARCHAR(500) NULL,                        -- 备注
    CreateTime DATETIME NOT NULL DEFAULT GETDATE(),   -- 创建时间
    UpdateTime DATETIME NOT NULL DEFAULT GETDATE()    -- 更新时间
);
GO

-- 2.2 角色表
IF OBJECT_ID(N'Roles', N'U') IS NULL
CREATE TABLE Roles (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,              -- 角色主键ID
    RoleName NVARCHAR(50) NOT NULL UNIQUE,            -- 角色名称
    RoleCode NVARCHAR(50) NOT NULL UNIQUE,            -- 角色唯一标识（SuperAdmin/Admin/User/Operator）
    IsSystemBuilt BIT NOT NULL DEFAULT 0,             -- 是否系统内置角色（内置不可修改权限）
    Remark NVARCHAR(500) NULL,                        -- 角色备注
    CreateTime DATETIME NOT NULL DEFAULT GETDATE(),   -- 创建时间
    UpdateTime DATETIME NOT NULL DEFAULT GETDATE()    -- 更新时间
);
GO

-- 2.3 用户角色中间表（用户多角色）
IF OBJECT_ID(N'UserRole', N'U') IS NULL
CREATE TABLE UserRole (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,              -- 主键ID
    UserId BIGINT NOT NULL,                           -- 用户ID，关联Users.Id
    RoleId BIGINT NOT NULL,                           -- 角色ID，关联Roles.Id
    CreateTime DATETIME NOT NULL DEFAULT GETDATE(),   -- 创建时间
    CONSTRAINT FK_UserRole_UserId FOREIGN KEY (UserId) REFERENCES Users(Id),
    CONSTRAINT FK_UserRole_RoleId FOREIGN KEY (RoleId) REFERENCES Roles(Id),
    CONSTRAINT UQ_UserRole UNIQUE (UserId, RoleId)    -- 联合唯一，避免重复绑定
);
GO

/* ---------------------------------------------------------------------
   2.4 权限相关表结构升级（扁平模块结构）
   旧结构 Modules 含 ModuleCode/ParentId、Links 含 IsEnabled，与新需求不兼容。
   这里只重建 Modules/Links/ModuleLink/RoleModule 四张表，
   Users/Roles/UserRole/OperationLog 完全不动。
   --------------------------------------------------------------------- */
IF COL_LENGTH(N'Modules', N'ModuleCode') IS NOT NULL
   OR COL_LENGTH(N'Links', N'IsEnabled') IS NOT NULL
BEGIN
    IF OBJECT_ID(N'RoleModule', N'U') IS NOT NULL DROP TABLE RoleModule;
    IF OBJECT_ID(N'ModuleLink', N'U') IS NOT NULL DROP TABLE ModuleLink;
    IF OBJECT_ID(N'Links', N'U') IS NOT NULL DROP TABLE Links;
    IF OBJECT_ID(N'Modules', N'U') IS NOT NULL DROP TABLE Modules;
END
GO

-- 2.4.1 模块表（权限最小分配单元，扁平结构，无父模块、无模块编码）
IF OBJECT_ID(N'Modules', N'U') IS NULL
CREATE TABLE Modules (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,              -- 模块主键ID
    ModuleName NVARCHAR(100) NOT NULL,                -- 模块名称，全局唯一
    Remark NVARCHAR(500) NULL,                        -- 模块备注
    CreateTime DATETIME NOT NULL DEFAULT GETDATE(),   -- 创建时间
    UpdateTime DATETIME NOT NULL DEFAULT GETDATE(),   -- 更新时间
    CONSTRAINT UQ_Modules_ModuleName UNIQUE (ModuleName)
);
GO

-- 2.4.2 角色模块中间表（角色分配模块权限，多对多）
IF OBJECT_ID(N'RoleModule', N'U') IS NULL
CREATE TABLE RoleModule (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,              -- 主键ID
    RoleId BIGINT NOT NULL,                           -- 角色ID，关联Roles.Id
    ModuleId BIGINT NOT NULL,                         -- 模块ID，关联Modules.Id
    CreateTime DATETIME NOT NULL DEFAULT GETDATE(),   -- 创建时间
    CONSTRAINT FK_RoleModule_RoleId FOREIGN KEY (RoleId) REFERENCES Roles(Id),
    CONSTRAINT FK_RoleModule_ModuleId FOREIGN KEY (ModuleId) REFERENCES Modules(Id),
    CONSTRAINT UQ_RoleModule UNIQUE (RoleId, ModuleId) -- 联合唯一，防止重复分配
);
GO

-- 2.4.3 链接资源表（页面/接口访问地址）
IF OBJECT_ID(N'Links', N'U') IS NULL
CREATE TABLE Links (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,              -- 链接主键ID
    LinkName NVARCHAR(100) NOT NULL,                  -- 链接名称
    LinkCode NVARCHAR(100) NOT NULL,                  -- 链接唯一标识
    Url NVARCHAR(500) NOT NULL,                       -- 访问地址（接口/页面路由）
    CreateTime DATETIME NOT NULL DEFAULT GETDATE(),   -- 创建时间
    UpdateTime DATETIME NOT NULL DEFAULT GETDATE(),   -- 更新时间
    CONSTRAINT UQ_Links_LinkCode UNIQUE (LinkCode)
);
GO

-- 2.4.4 模块链接中间表（模块绑定多个链接，链接归属多个模块，多对多）
IF OBJECT_ID(N'ModuleLink', N'U') IS NULL
CREATE TABLE ModuleLink (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,              -- 主键ID
    ModuleId BIGINT NOT NULL,                         -- 模块ID，关联Modules.Id
    LinkId BIGINT NOT NULL,                           -- 链接ID，关联Links.Id
    CreateTime DATETIME NOT NULL DEFAULT GETDATE(),   -- 创建时间
    CONSTRAINT FK_ModuleLink_ModuleId FOREIGN KEY (ModuleId) REFERENCES Modules(Id),
    CONSTRAINT FK_ModuleLink_LinkId FOREIGN KEY (LinkId) REFERENCES Links(Id),
    CONSTRAINT UQ_ModuleLink UNIQUE (ModuleId, LinkId) -- 联合唯一
);
GO

-- 2.5 操作日志表
IF OBJECT_ID(N'OperationLog', N'U') IS NULL
CREATE TABLE OperationLog (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,              -- 日志主键ID
    UserId BIGINT NULL,                               -- 操作人用户ID，游客为NULL
    UserName NVARCHAR(50) NULL,                       -- 操作人用户名
    OperationType INT NOT NULL,                       -- 操作类型，见枚举 OperationTypeEnum
    RequestUrl NVARCHAR(500) NULL,                    -- 请求地址
    ClientIp NVARCHAR(50) NOT NULL,                   -- 客户端IP
    LogContent NVARCHAR(2000) NOT NULL,               -- 日志详情描述
    Result NVARCHAR(20) NOT NULL,                     -- 操作结果：成功 / 失败
    CreateTime DATETIME NOT NULL DEFAULT GETDATE()    -- 操作时间
);
GO

/* ---------------------------------------------------------------------
   3. 初始化内置角色（4 个，均为系统内置）
   --------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM Roles)
BEGIN
    INSERT INTO Roles(RoleName, RoleCode, IsSystemBuilt, Remark) VALUES
    (N'超级管理员', N'SuperAdmin', 1, N'系统内置最高权限，拥有全部模块权限，页面不可修改'),
    (N'普通管理员', N'Admin',      1, N'拥有权限管理、用户管理、日志查看、基础配置权限'),
    (N'普通用户',   N'User',       1, N'默认注册用户角色，仅首页、个人中心'),
    (N'运营人员',   N'Operator',   1, N'内容运营、数据统计模块权限');
END
GO

/* ---------------------------------------------------------------------
   4. 权限基础数据说明
   模块、链接、模块链接、角色模块四张表不插入任何初始化数据，
   后续在「模块管理 / 链接管理 / 角色权限分配」页面中录入测试数据。
   --------------------------------------------------------------------- */

/* ---------------------------------------------------------------------
   5. 初始化默认超管账号 admin / 123456，并绑定超级管理员角色
   注意：Password 字段必须是 BCrypt 哈希，禁止明文。
   --------------------------------------------------------------------- */
-- 下列哈希对应明文 123456，由 BCrypt.Net-Next 4.0.3 生成（cost=11），已通过 Verify 校验
DECLARE @AdminPasswordHash NVARCHAR(256) = N'$2a$11$.BpsU79DvpVhtXLVNfKs8Or17ESwqoDoYOrEJl.sW2gTFhL7/2DE.';

IF NOT EXISTS (SELECT 1 FROM Users WHERE UserName = N'admin')
BEGIN
    INSERT INTO Users(UserName, Password, IsBanned, Remark)
    VALUES (N'admin', @AdminPasswordHash, 0, N'系统内置超级管理员');
END

INSERT INTO UserRole(UserId, RoleId)
SELECT u.Id, r.Id FROM Users u, Roles r
WHERE u.UserName = N'admin' AND r.RoleCode = N'SuperAdmin'
  AND NOT EXISTS (SELECT 1 FROM UserRole ur WHERE ur.UserId = u.Id AND ur.RoleId = r.Id);
GO

/* ---------------------------------------------------------------------
   6. 校验查询（可选执行，确认初始化结果）
   初次执行后 Modules/Links/ModuleLink/RoleModule 均应为 0 行
   --------------------------------------------------------------------- */
-- 各表数据量
SELECT N'Roles' AS TableName, COUNT(*) AS Cnt FROM Roles
UNION ALL SELECT N'Modules', COUNT(*) FROM Modules
UNION ALL SELECT N'Links', COUNT(*) FROM Links
UNION ALL SELECT N'ModuleLink', COUNT(*) FROM ModuleLink
UNION ALL SELECT N'RoleModule', COUNT(*) FROM RoleModule
UNION ALL SELECT N'Users', COUNT(*) FROM Users;

-- 各角色拥有的模块数量（初次执行后均为 0，测试录入后按实际统计）
SELECT r.RoleCode, COUNT(rm.Id) AS ModuleCount
FROM Roles r LEFT JOIN RoleModule rm ON rm.RoleId = r.Id
GROUP BY r.RoleCode ORDER BY r.RoleCode;

-- 检查是否存在未绑定模块的链接（预期 0 行）
SELECT l.LinkCode, l.Url FROM Links l
WHERE NOT EXISTS (SELECT 1 FROM ModuleLink ml WHERE ml.LinkId = l.Id);

-- admin 账号与角色
SELECT u.UserName, u.IsBanned, r.RoleCode
FROM Users u LEFT JOIN UserRole ur ON ur.UserId = u.Id
LEFT JOIN Roles r ON r.Id = ur.RoleId
WHERE u.UserName = N'admin';
GO
