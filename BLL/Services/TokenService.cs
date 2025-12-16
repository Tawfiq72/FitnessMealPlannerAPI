using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class TokenService
    {
        public static int? GetUserId(string tokenKey)
        {
            if (string.IsNullOrEmpty(tokenKey)) return null;
            var t = DataAccessFactory.Token().Get(tokenKey);
            if (t == null)
                return null;
            return t.UserId;
        }
    }
}
