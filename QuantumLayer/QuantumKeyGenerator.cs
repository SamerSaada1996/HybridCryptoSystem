namespace HybridCryptoSystem.QuantumLayer
{
    public class QuantumKeyGenerator
    {
        private readonly IQRNGSource _source;

        public QuantumKeyGenerator(IQRNGSource source) => _source = source;

        public byte[] GenerateInitialKey(int size)
        {
            byte[] key = new byte[size];
            // يستدعي مصدر QRNG لملء المصفوفة بالكامل ببيانات عشوائية
            _source.FillBuffer(key);
            return key;
        }
    }
}

