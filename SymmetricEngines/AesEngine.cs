using System.Security.Cryptography;
using HybridCryptoSystem.AdaptiveLayer;

namespace HybridCryptoSystem.SymmetricEngines
{
    public class AesEngine : ICryptoEngine
    {
        public byte[] DeriveKey(byte[] baseKey, AdaptiveDecision decision)
        {
            // نستخدم SHA-512 ثم نقتطع الطول المطلوب حسب القرار
            using var sha = SHA512.Create();
            byte[] hash = sha.ComputeHash(baseKey);
            return hash.Take(decision.KeyLength).ToArray();
        }

        public byte[] Encrypt(byte[] data, byte[] key)
        {
            using var aes = Aes.Create();
            aes.Mode = CipherMode.CBC;
            aes.Key = key;
            aes.GenerateIV(); // IV جديد لكل جلسة

            using var encryptor = aes.CreateEncryptor();
            byte[] cipher = encryptor.TransformFinalBlock(data, 0, data.Length);
            // نلحق الـ IV ببداية النص المشفر ليسهل فك التشفير لاحقاً
            return aes.IV.Concat(cipher).ToArray();
        }

        public byte[] Decrypt(byte[] cipher, byte[] key)
        {
            using var aes = Aes.Create();
            aes.Mode = CipherMode.CBC;
            aes.Key = key;
            byte[] iv = cipher[..16];  // أول 16 بايت تحفظ الـ IV
            byte[] data = cipher[16..];

            using var decryptor = aes.CreateDecryptor(key, iv);
            return decryptor.TransformFinalBlock(data, 0, data.Length);
        }
    }
}

