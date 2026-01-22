using System;
using System.Security.Cryptography;
using System.Text;

namespace MovieMate1
{
    public static class Security
    {
        public static string Sha256(string input)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BytesToHex(bytes);
            }
        }

        private static string BytesToHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            for (int i = 0; i < bytes.Length; i++)
            {
                sb.Append(bytes[i].ToString("x2")); // küçük harf hex
            }
            return sb.ToString();
        }
    }
}
