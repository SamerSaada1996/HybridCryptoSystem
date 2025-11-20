using System;
using System.Diagnostics;
using System.Linq;
using HybridCryptoSystem.AdaptiveLayer;
using HybridCryptoSystem.ChaosLayer;
using HybridCryptoSystem.PQCLayer;
using HybridCryptoSystem.QuantumLayer;
using HybridCryptoSystem.SymmetricEngines;
using HybridCryptoSystem.Utils;

namespace HybridCryptoSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ضمان دعم UTF-8 لتمثيل النصوص العربية عند الإدخال والإخراج
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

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

                // السماح للمستخدم بإدخال الرسالة المراد تشفيرها
                Console.Write("Enter message to encrypt (leave blank for default): ");
                string? userInput = Console.ReadLine();
                string testData = string.IsNullOrWhiteSpace(userInput)
                    ? "This is a test message for encryption."
                    : userInput;

                // تجربة مقارنة ديناميكية لكل محرك تشفير متاح
                byte[] payload = System.Text.Encoding.UTF8.GetBytes(testData);
                var enginesToTest = new[] { EngineType.AES, EngineType.ChaCha, EngineType.Hybrid };

                foreach (var engineType in enginesToTest)
                {
                    // نستخدم القرار التكيفي كأساس مع تبديل نوع المحرك
                    var engineDecision = decision with { EngineType = engineType };
                    ICryptoEngine engine = engineType switch
                    {
                        EngineType.AES => new AesEngine(),
                        EngineType.ChaCha => new ChaChaEngine(),
                        EngineType.Hybrid => new HybridEngine(),
                        _ => throw new InvalidOperationException("Unsupported engine.")
                    };

                    // اشتقاق مفتاح نهائي بناءً على القرار (مثلاً طول المفتاح)
                    byte[] derivedKey = engine.DeriveKey(hybridKey, engineDecision);

                    // في حال تفعيل Kyber، نقوم بتوليد سر مشترك وإضافته للمفتاح
                    if (engineDecision.UseKyber)
                    {
                        var kyber = new KyberWrapper();
                        var (ciphertext, sharedSecret) = kyber.Encapsulate();
                        Logger.Info("Kyber encapsulation done.");
                        byte[] sessionKey = KeyCombiner.Combine(derivedKey, sharedSecret);
                        derivedKey = sessionKey;
                    }

                    Logger.Info($"[{engineType}] Plain text: {testData}");

                    var encryptWatch = Stopwatch.StartNew();
                    byte[] encrypted = engine.Encrypt(payload, derivedKey);
                    encryptWatch.Stop();
                    Logger.Info($"[{engineType}] Cipher (Base64): {Convert.ToBase64String(encrypted)}");

                    var decryptWatch = Stopwatch.StartNew();
                    byte[] decrypted = engine.Decrypt(encrypted, derivedKey);
                    decryptWatch.Stop();
                    string decryptedText = System.Text.Encoding.UTF8.GetString(decrypted);
                    bool matches = payload.SequenceEqual(decrypted);

                    Logger.Info($"[{engineType}] Decrypted text: {decryptedText}");
                    Logger.Info($"[{engineType}] Encrypt={encryptWatch.ElapsedMilliseconds}ms | Decrypt={decryptWatch.ElapsedMilliseconds}ms | Match={matches}");
                    Logger.Info($"[{engineType}] Cipher length={encrypted.Length} bytes");
                }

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

