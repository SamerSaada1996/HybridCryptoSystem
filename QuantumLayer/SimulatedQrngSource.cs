using System.Security.Cryptography;

namespace HybridCryptoSystem.QuantumLayer
{
    /// <summary>
    /// محاكاة لمصدر QRNG باستخدام RandomNumberGenerator الآمن
    /// في التطبيق الحقيقي، استبدل هذا بـ UsbQrngSource
    /// </summary>
    public class SimulatedQrngSource : IQRNGSource
    {
        private readonly RandomNumberGenerator _rng;

        public SimulatedQrngSource()
        {
            // استخدام RNG آمن من .NET لمحاكاة العشوائية الكمّية
            _rng = RandomNumberGenerator.Create();
        }

        public void FillBuffer(byte[] buffer)
        {
            // ملء المصفوفة مباشرة بقيم عشوائية قوية
            _rng.GetBytes(buffer);
        }
    }
}

