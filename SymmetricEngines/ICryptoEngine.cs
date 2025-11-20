using HybridCryptoSystem.AdaptiveLayer;

namespace HybridCryptoSystem.SymmetricEngines
{
    public interface ICryptoEngine
    {
        byte[] DeriveKey(byte[] baseKey, AdaptiveDecision decision);
        byte[] Encrypt(byte[] data, byte[] key);
        byte[] Decrypt(byte[] cipher, byte[] key);
    }
}

