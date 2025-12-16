using BLL.DTOs;
using BLL.Helper;
using DAL;
using DAL.Models;
using System;

namespace BLL.Services
{
    public class AuthService
    {
        private const int hour = 1;

        public static TokenDTO Authenticate(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return null;

            var hash = HashPassHelper.GetMd5Hash(password);
            var u = DataAccessFactory.Authenticate().Authenticate(email.Trim().ToLowerInvariant(), hash);
            if (u == null) return null;

            var token = new Token
            {
                Key = Guid.NewGuid().ToString(),
                CreatedAt = DateTime.Now,
                ExpiredAt = DateTime.Now.AddHours(hour),
                UserId = u.Id
            };

            var chechk = DataAccessFactory.Token().Create(token);
            return MapperHelper.GetMapper().Map<TokenDTO>(chechk);
        }

        public static bool IsTokenValid(string key)
        {
            if (string.IsNullOrEmpty(key)) return false;
            var t = DataAccessFactory.Token().Get(key);
            if (t == null) return false;
            return t.ExpiredAt.HasValue && t.ExpiredAt.Value > DateTime.Now;
        }

        public static bool Logout(string key)
        {
            if (string.IsNullOrEmpty(key)) return false;

            var t = DataAccessFactory.Token().Get(key);
            if (t == null) return false;

            t.ExpiredAt = DateTime.Now;
            DataAccessFactory.Token().Update(t, t.Id);

            return true;
        }
    }
}
