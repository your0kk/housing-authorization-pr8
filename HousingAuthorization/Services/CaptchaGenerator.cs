using System;

namespace HousingAuthorization.Services
{
    internal static class CaptchaGenerator
    {
        private static readonly Random random = new Random();
        private const string Characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        public static string CreateCode()
        {
            char[] code = new char[6];
            for (int i = 0; i < code.Length; i++)
                code[i] = Characters[random.Next(Characters.Length)];

            return new string(code);
        }
    }
}
