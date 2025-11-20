namespace HybridCryptoSystem.ChaosLayer
{
    public class ChaoticMixer
    {
        private double _logisticX;
        private double _henonX;
        private double _henonY;

        public ChaoticMixer(double logisticSeed, double henonX0, double henonY0)
        {
            _logisticX = logisticSeed;
            _henonX = henonX0;
            _henonY = henonY0;
        }

        public byte[] GenerateHybridKey(byte[] initialKey)
        {
            byte[] hybrid = new byte[initialKey.Length];
            const double r = 3.99;
            const double a = 1.4;
            const double b = 0.3;

            for (int i = 0; i < initialKey.Length; i++)
            {
                // تطبيق خريطة Logistic للحصول على قيمة جديدة حساسة للبذرة
                _logisticX = r * _logisticX * (1 - _logisticX);
                
                // تطبيق خريطة Hénon لإضافة مصدر فوضى ثانٍ غير خطي
                double nextX = 1 - a * _henonX * _henonX + _henonY;
                double nextY = b * _henonX;
                _henonX = nextX;
                _henonY = nextY;

                // دمج قيم الخريطتين وتحويلها إلى بايت واحد
                byte chaotic = (byte)(((int)(_logisticX * 255) ^
                                      (int)((_henonX + _henonY) * 255)) & 0xFF);

                // مزج البايت الفوضوي مع البايت الأصلي عبر XOR
                hybrid[i] = (byte)(initialKey[i] ^ chaotic);
            }

            return hybrid;
        }
    }
}

