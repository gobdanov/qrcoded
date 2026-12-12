using System.Security.Cryptography;
using System.Text;

namespace qrcoded.Classes
{
    public static class SHA256
    {
        private static string SecretKey = "#$9876ЕПРОлщ9876н!!пОЛЩ987Н8yhjko987Y^$253yhjrul698e745wtrwfghfjhkl;py0695r8675reyrhjkl";
        private static string SecretKey2 = "yanathebestvadikloha[a[a[a[a[a[281332uhrdjfbjsjdwjrwieuehoe/oj/fmxnvfvgFu&&&&&!@#$%^&*^%$#@!";
        public static string ComputeSHA256forPassword(string stroke)
        {
            byte[] secretKeyBytes = Encoding.UTF8.GetBytes(SecretKey);
            byte[] strokeBytes = Encoding.UTF8.GetBytes(stroke);

            byte[] hashBytes = HMACSHA256.HashData(strokeBytes, secretKeyBytes);

            return Convert.ToBase64String(hashBytes);
        }

        public static string ComputeSHA256forSecretKey(string stroke)
        {
            byte[] secretKeyBytes = Encoding.UTF8.GetBytes(SecretKey2);
            byte[] strokeBytes = Encoding.UTF8.GetBytes(stroke);

            byte[] hashBytes = HMACSHA256.HashData(strokeBytes, secretKeyBytes);

            return Convert.ToBase64String(hashBytes);
        }
    }
}
