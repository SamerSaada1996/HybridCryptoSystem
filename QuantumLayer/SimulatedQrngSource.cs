using System.Security.Cryptography;

namespace HybridCryptoSystem.QuantumLayer
{
    /// <summary>
    /// محاكاة لمصدر QRNG باستخدام RandomNumberGenerator الآمن
    /// Simulation of a QRNG source using secure RandomNumberGenerator
    /// في التطبيق الحقيقي، استبدل هذا بـ UsbQrngSource
    /// In a real app, replace this with UsbQrngSource
    /// </summary>
    public class SimulatedQrngSource : IQRNGSource
    {
        private readonly RandomNumberGenerator _rng;

        public SimulatedQrngSource()
        {
            // استخدام RNG آمن من .NET لمحاكاة العشوائية الكمّية
            // Using secure .NET RNG to simulate quantum randomness
            _rng = RandomNumberGenerator.Create();
        }

        public void FillBuffer(byte[] buffer)
        {
            // ملء المصفوفة مباشرة بقيم عشوائية قوية
            // Directly fill the buffer with strong random values
            _rng.GetBytes(buffer);
        }
    }
}

