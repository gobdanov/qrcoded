using System.Security.Cryptography;
using System.Text;

namespace qrcoded.Classes
{
    public static class SHA256
    {
        private static string SecretKey = "#$9876ЕПРОлщ9876н!!пОЛЩ987Н8yhjko987Y^$253yhjrul698e745wtrwfghfjhkl;py0695r8675reyrhjkl";
        private static string SecretKey2 = "yanathebestvadikloha[a[a[a[a[a[281332uhrdjfbjsjdwjrwieuehoe/oj/fmxnvfvgFu&&&&&!@#$%^&*^%$#@!";
        private static string SecretKey3 = "h88675+w93v57b1245h7w61q2v45+587b24+5689gsjrotpeajgoriwaji34b64597n54+66w3+6ysugrfg3rf34";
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
        public static string ComputeSHA256forSignature(string stroke)
        {
            byte[] secretKeyBytes = Encoding.UTF8.GetBytes(SecretKey3);
            byte[] strokeBytes = Encoding.UTF8.GetBytes(stroke);

            byte[] hashBytes = HMACSHA256.HashData(strokeBytes, secretKeyBytes);

            return Convert.ToBase64String(hashBytes);
        }
    }
}
