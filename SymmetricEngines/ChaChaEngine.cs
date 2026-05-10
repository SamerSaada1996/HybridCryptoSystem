using System.Security.Cryptography;
using HybridCryptoSystem.AdaptiveLayer;

namespace HybridCryptoSystem.SymmetricEngines
{
    public class ChaChaEngine : ICryptoEngine
    {
        public byte[] DeriveKey(byte[] baseKey, AdaptiveDecision decision)
        {
            // ChaCha20Poly1305 تتطلب 32 بايت (256 بت) حصراً
            // ChaCha20Poly1305 requires exactly 32 bytes (256 bits)
            using var sha = SHA256.Create();
            return sha.ComputeHash(baseKey);
        }

        public byte[] Encrypt(byte[] data, byte[] key)
        {
            // استخدام ChaCha20Poly1305 من .NET 8
            // Use ChaCha20Poly1305 from .NET 8
            byte[] nonce = RandomNumberGenerator.GetBytes(12);
            byte[] ciphertext = new byte[data.Length];
            byte[] tag = new byte[16]; // طول التوقيع في ChaCha20-Poly1305
            // Tag length in ChaCha20-Poly1305

            using var chacha = new ChaCha20Poly1305(key);
            chacha.Encrypt(nonce, data, ciphertext, tag, Array.Empty<byte>()); // لا نستخدم بيانات مرتبطة هنا
            // No associated data used here

            // نلحق الـ nonce ثم النص المشفر ثم التوقيع للتأكد من سلامة البيانات عند فك التشفير
            // Append nonce, ciphertext, and tag to ensure data integrity during decryption
            return nonce
                .Concat(ciphertext)
                .Concat(tag)
                .ToArray();
        }

        public byte[] Decrypt(byte[] cipher, byte[] key)
        {
            byte[] nonce = cipher[..12];
            byte[] tag = cipher[^16..];
            byte[] data = cipher[12..^16];
            byte[] plaintext = new byte[data.Length];

            using var chacha = new ChaCha20Poly1305(key);
            chacha.Decrypt(nonce, data, tag, plaintext, Array.Empty<byte>());

            return plaintext;
        }
    }
}

