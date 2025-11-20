using System.Text.Json;

namespace HybridCryptoSystem.Utils
{
    public class Config
    {
        public string QrngDevice { get; set; } = "COM3"; // منفذ الجهاز الحقيقي عند استخدام QRNG فعلي
        public int KeySize { get; set; } = 32; // طول المفتاح الكمّي الابتدائي بالبايت
        public ChaosSeeds ChaosSeeds { get; set; } = new ChaosSeeds(); // بذور خرائط الفوضى
        public string AdaptiveModelPath { get; set; } = "adaptive_model.onnx"; // مسار نموذج القرار التكيفي

        public static Config Load(string path)
        {
            if (File.Exists(path))
            {
                // تحميل ملف JSON وتحويله لكائن Config متخصص
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<Config>(json) ?? new Config();
            }
            return new Config();
        }
    }

    public class ChaosSeeds
    {
        public double LogisticSeed { get; set; } = 0.54321;
        public double HenonX { get; set; } = 0.1;
        public double HenonY { get; set; } = 0.1;
    }
}

