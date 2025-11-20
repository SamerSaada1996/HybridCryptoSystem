namespace HybridCryptoSystem.QuantumLayer
{
    public interface IQRNGSource
    {
        void FillBuffer(byte[] buffer);
    }
}

