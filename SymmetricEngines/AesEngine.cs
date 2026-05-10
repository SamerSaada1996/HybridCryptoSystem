using System.Security.Cryptography;
using HybridCryptoSystem.AdaptiveLayer;

namespace HybridCryptoSystem.SymmetricEngines
{
    public class AesEngine : ICryptoEngine
    {
        public byte[] DeriveKey(byte[] baseKey, AdaptiveDecision decision)
        {
            // AES تدعم 16 أو 24 أو 32 بايت حصراً
            // AES supports exactly 16, 24, or 32 bytes
            int validSize = decision.KeyLength switch {
                <= 16 => 16,
                <= 24 => 24,
                _ => 32
            };
            
            using var sha = SHA512.Create();
            byte[] hash = sha.ComputeHash(baseKey);
            return hash.Take(validSize).ToArray();
        }

        public byte[] Encrypt(byte[] data, byte[] key)
        {
            using var aes = Aes.Create();
            aes.Mode = CipherMode.CBC;
            aes.Key = key;
            aes.GenerateIV(); // IV جديد لكل جلسة
            // New IV for each session

            using var encryptor = aes.CreateEncryptor();
            byte[] cipher = encryptor.TransformFinalBlock(data, 0, data.Length);
            // نلحق الـ IV ببداية النص المشفر ليسهل فك التشفير لاحقاً
            // Prepend IV to the ciphertext to ease later decryption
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

