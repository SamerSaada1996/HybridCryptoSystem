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
            // اشتق مفتاحين مستقلين ثم ادمجهما لزيادة التنوع الخوارزمي
            byte[] aesKey = _aes.DeriveKey(baseKey, decision);
            byte[] chachaKey = _chacha.DeriveKey(baseKey, decision);
            return KeyCombiner.Combine(aesKey, chachaKey);
        }

        public byte[] Encrypt(byte[] data, byte[] key)
        {
            // المرحلة الأولى: تشفير AES بالنصف الأول من المفتاح
            byte[] partA = _aes.Encrypt(data, key.Take(key.Length / 2).ToArray());
            // المرحلة الثانية: تمرير الناتج من جديد عبر ChaCha بالنصف الثاني
            return _chacha.Encrypt(partA, key.Skip(key.Length / 2).ToArray());
        }

        public byte[] Decrypt(byte[] data, byte[] key)
        {
            byte[] decryptedChaCha = _chacha.Decrypt(data, key.Skip(key.Length / 2).ToArray());
            return _aes.Decrypt(decryptedChaCha, key.Take(key.Length / 2).ToArray());
        }
    }
}

