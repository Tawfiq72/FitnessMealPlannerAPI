using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Helper
{
    public static class HashPassHelper
    {
        public static string GetMd5Hash(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach (var b in hashBytes)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }

        public static bool VerifyMd5(string input, string hash)
        {
            if (input == null && hash == null) return true;
            if (input == null || hash == null) return false;
            var computed = GetMd5Hash(input);
            return string.Equals(computed, hash, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
