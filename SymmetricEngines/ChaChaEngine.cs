using System.Security.Cryptography;
using HybridCryptoSystem.AdaptiveLayer;

namespace HybridCryptoSystem.SymmetricEngines
{
    public class ChaChaEngine : ICryptoEngine
    {
        public byte[] DeriveKey(byte[] baseKey, AdaptiveDecision decision)
        {
            // ChaCha20Poly1305 يحتاج 256 بت، لذا نستخدم SHA-256 ونقص حسب المطلوب
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(baseKey);
            return hash.Take(decision.KeyLength).ToArray();
        }

        public byte[] Encrypt(byte[] data, byte[] key)
        {
            // استخدام ChaCha20Poly1305 من .NET 8
            byte[] nonce = RandomNumberGenerator.GetBytes(12);
            byte[] ciphertext = new byte[data.Length];
            
            using var chacha = new ChaCha20Poly1305(key);
            chacha.Encrypt(nonce, data, ciphertext, Array.Empty<byte>()); // لا نستخدم بيانات مرتبطة هنا
            
            // نلحق الـ nonce بالبداية لتستطيع جهة الاستقبال فك التشفير
            return nonce.Concat(ciphertext).ToArray();
        }

        public byte[] Decrypt(byte[] cipher, byte[] key)
        {
            byte[] nonce = cipher[..12];
            byte[] data = cipher[12..];
            byte[] plaintext = new byte[data.Length];
            
            using var chacha = new ChaCha20Poly1305(key);
            chacha.Decrypt(nonce, data, plaintext, Array.Empty<byte>());
            
            return plaintext;
        }
    }
}

