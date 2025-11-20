using HybridCryptoSystem.AdaptiveLayer;
using HybridCryptoSystem.ChaosLayer;
using HybridCryptoSystem.PQCLayer;
using HybridCryptoSystem.QuantumLayer;
using HybridCryptoSystem.SymmetricEngines;
using HybridCryptoSystem.Utils;
using Org.BouncyCastle.Ocsp;

namespace HybridCryptoSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // نقطة الانطلاق للتجربة: تسجيل عنوان واضح في السجل
            Logger.Info("=== Hybrid Crypto Prototype ===");

            try
            {
                // قراءة الإعدادات العامة (حجم المفتاح، بذور الفوضى، مسار نموذج ML...)
                var config = Config.Load("appsettings.json");

                // إنشاء مولد مفاتيح كمّي يعتمد على مصدر QRNG (محاكى حالياً)
                var qrng = new SimulatedQrngSource(); // استخدام محاكاة بدلاً من USB
                var quantumGen = new QuantumKeyGenerator(qrng);

                // إنتاج مفتاح أولي خام بطول محدد في الإعدادات
                byte[] initialKey = quantumGen.GenerateInitialKey(config.KeySize);

                Logger.Info($"Initial key generated ({initialKey.Length} bytes).");

                // تهيئة المزج الفوضوي ببذور مشتقة من الإعدادات
                var chaos = new ChaoticMixer(config.ChaosSeeds.LogisticSeed,
                                             config.ChaosSeeds.HenonX,
                                             config.ChaosSeeds.HenonY);

                // مزج المفتاح الكمّي مع سلاسل فوضوية لتوليد مفتاح هجين
                byte[] hybridKey = chaos.GenerateHybridKey(initialKey);
                Logger.Info("Chaotic mixing applied.");

                // توصيف بيئة الأمان الحالية لتغذية نموذج القرار التكيفي
                var context = SecurityContext.FromInputs(
                    throughputRequired: 750,
                    latencyTolerance: 60,
                    dataSensitivity: DataSensitivity.High,
                    deviceCapability: DeviceCapability.Standard,
                    threatLevel: ThreatLevel.Warning,
                    channelNoise: 0.08f,
                    deviceCount: 12,
                    historicalAttacks: 2);

                AdaptiveDecision decision;

                // إذا توافر نموذج ONNX نستخدمه لاتخاذ القرار، وإلا نرجع لقيم افتراضية
                if (File.Exists(config.AdaptiveModelPath))
                {
                    var adaptive = new AdaptiveController(config.AdaptiveModelPath);
                    decision = adaptive.Decide(context);
                }
                else
                {
                    Logger.Info("ML model not found, using default decision.");
                    decision = new AdaptiveDecision
                    {
                        EngineType = EngineType.AES,
                        KeyLength = 32,
                        ChaosLayers = 2,
                        UseKyber = true
                    };
                }
                Logger.Info($"Adaptive Decision: {decision}");

                // اختيار محرك التشفير المتماثل المناسب
                ICryptoEngine engine = decision.EngineType switch
                {
                    EngineType.AES => new AesEngine(),
                    EngineType.ChaCha => new ChaChaEngine(),
                    EngineType.Hybrid => new HybridEngine(),
                    _ => throw new InvalidOperationException("Unsupported engine.")
                };

                // اشتقاق مفتاح نهائي بناءً على القرار (مثلاً طول المفتاح)
                byte[] derivedKey = engine.DeriveKey(hybridKey, decision);

                // في حال تفعيل Kyber، نقوم بتوليد سر مشترك وإضافته للمفتاح
                if (decision.UseKyber)
                {
                    var kyber = new KyberWrapper();
                    var (ciphertext, sharedSecret) = kyber.Encapsulate();
                    Logger.Info("Kyber encapsulation done.");
                    byte[] sessionKey = KeyCombiner.Combine(derivedKey, sharedSecret);
                    derivedKey = sessionKey;
                }

                // تجربة بسيطة لتأكيد أن دورة التشفير / فك التشفير تعمل
                string testData = "This is a test message for encryption.";
                Logger.Info($"Plain text: {testData}");

                byte[] payload = System.Text.Encoding.UTF8.GetBytes(testData);
                byte[] encrypted = engine.Encrypt(payload, derivedKey);
                Logger.Info($"Data encrypted ({encrypted.Length} bytes).");
                Logger.Info($"Cipher (Base64): {Convert.ToBase64String(encrypted)}");
                byte[] decrypted = engine.Decrypt(encrypted, derivedKey);
                string decryptedText = System.Text.Encoding.UTF8.GetString(decrypted);
                Logger.Info($"Decrypted text: {decryptedText}");

                Logger.Success("Encryption/Decryption completed successfully.");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error: {ex.Message}");
                Logger.Error($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}

