using System;
using System.Linq;
using HybridCryptoSystem.AdaptiveLayer;
using HybridCryptoSystem.Utils;

namespace HybridCryptoSystem.SymmetricEngines
{
    public class HybridEngine : ICryptoEngine
    {
        private readonly AesEngine _aes = new AesEngine();
        private readonly ChaChaEngine _chacha = new ChaChaEngine();

        public byte[] DeriveKey(byte[] baseKey, AdaptiveDecision decision)
        {
            // نُجبر كل محرك على الحصول على طول المفتاح المثالي له (32 بايت)
            var aesDecision = decision with { KeyLength = Math.Max(32, decision.KeyLength) };
            var chachaDecision = decision with { KeyLength = 32 };

            byte[] aesKey = _aes.DeriveKey(baseKey, aesDecision);
            byte[] chachaKey = _chacha.DeriveKey(baseKey, chachaDecision);

            // المفتاح النهائي هو concatenation لضمان توفر 32 بايت على الأقل لكل نصف
            return aesKey.Take(32)
                         .Concat(chachaKey.Take(32))
                         .ToArray();
        }

        public byte[] Encrypt(byte[] data, byte[] key)
        {
            if (key.Length < 64)
                throw new ArgumentException("Hybrid engine requires 64 bytes of key material.");

            // المرحلة الأولى: تشفير AES بالـ 32 بايت الأولى
            byte[] partA = _aes.Encrypt(data, key[..32]);
            // المرحلة الثانية: تمرير الناتج من جديد عبر ChaCha بالـ 32 بايت الأخيرة
            return _chacha.Encrypt(partA, key[32..64]);
        }

        public byte[] Decrypt(byte[] data, byte[] key)
        {
            if (key.Length < 64)
                throw new ArgumentException("Hybrid engine requires 64 bytes of key material.");

            byte[] decryptedChaCha = _chacha.Decrypt(data, key[32..64]);
            return _aes.Decrypt(decryptedChaCha, key[..32]);
        }
    }
}

