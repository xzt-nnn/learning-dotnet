using LibraryDemo.Common;
using LibraryDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LibraryDemo.Services
{
    public class AuthService : IAuthService
    {

        private readonly LibraryContext _db;
        public AuthService(LibraryContext db)
        {
            _db = db;
        }

        public AdminUser Authenticate(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
                return null;

            var name = userName.Trim();

            var user = _db.AdminUsers.FirstOrDefault(u => u.UserName == name);
            if (user == null) return null;
            if (!user.IsActive) return null;

            if (!PasswordHasher.Verify(password, user.PasswordHash)) return null;

            user.LastLoginAt = DateTime.Now;
            _db.SaveChanges();

            return user;
        }
    }
}