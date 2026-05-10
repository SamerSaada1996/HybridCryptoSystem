using HybridCryptoSystem.AdaptiveLayer;
using HybridCryptoSystem.ChaosLayer;
using HybridCryptoSystem.Models;
using HybridCryptoSystem.PQCLayer;
using HybridCryptoSystem.QuantumLayer;
using HybridCryptoSystem.SymmetricEngines;
using HybridCryptoSystem.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text;

namespace HybridCryptoSystem.Controllers
{
    /// <summary>
    /// Controller لعمليات التشفير وفك التشفير
    /// Controller for encryption and decryption operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CryptoController : ControllerBase
    {
        private readonly ILogger<CryptoController> _logger;
        private readonly Config _config;
        private static IAdaptiveController? _adaptiveController;

        public CryptoController(ILogger<CryptoController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _config = Config.Load("appsettings.json");
            
            // تحميل النموذج لمرة واحدة فقط
            // Load the model only once
            if (_adaptiveController == null)
            {
                _adaptiveController = new AdaptiveController(_config.AdaptiveModelPath);
            }
        }

        /// <summary>
        /// تشفير نص باستخدام محرك محدد أو القرار التكيفي
        /// Encrypt text using a specific engine or adaptive decision
        /// </summary>
        [HttpPost("encrypt")]
        public IActionResult Encrypt([FromBody] EncryptionRequest request)
        {
            // ... (نفس الكود السابق)
            // ... (Same previous code)
            return EncryptAuto(request.Message);
        }

        /// <summary>
        /// تشفير تلقائي بالكامل: النظام يقرر كل شيء بناءً على فحص الشبكة والجهاز حالياً
        /// Fully automatic encryption: system decides everything based on current network and device check
        /// </summary>
        [HttpPost("encrypt-auto")]
        public IActionResult EncryptAuto([FromBody] string message)
        {
            try
            {
                // 1. جمع بيانات البيئة والشبكة تلقائياً
                // 1. Automatically collect environment and network data
                var context = EnvironmentMonitor.GetCurrentContext();
                _logger.LogInformation($"Automatic Context Collected: {context}");

                // 2. توليد المفاتيح
                // 2. Generate keys
                var qrng = new SimulatedQrngSource();
                var quantumGen = new QuantumKeyGenerator(qrng);
                byte[] initialKey = quantumGen.GenerateInitialKey(_config.KeySize);
                var chaos = new ChaoticMixer(_config.ChaosSeeds.LogisticSeed, _config.ChaosSeeds.HenonX, _config.ChaosSeeds.HenonY);
                byte[] hybridKey = chaos.GenerateHybridKey(initialKey);

                // 3. اتخاذ القرار عبر ONNX بناءً على البيانات المجموعة تلقائياً
                // 3. Make decision via ONNX based on automatically collected data
                var decision = _adaptiveController!.Decide(context);

                // 4. التنفيذ
                // 4. Execution
                var result = PerformEncryption(message, hybridKey, decision);

                return Ok(new 
                { 
                    mode = "Fully Automatic (Network & System Driven)",
                    environmentMetadata = context,
                    result 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// مقارنة جميع المحركات على نفس النص
        /// Compare all engines on the same text
        /// </summary>
        [HttpPost("compare")]
        public IActionResult Compare([FromBody] EncryptionRequest request)
        {
            try
            {
                // توليد المفتاح الكمّي
                // Generate quantum key
                var qrng = new SimulatedQrngSource();
                var quantumGen = new QuantumKeyGenerator(qrng);
                byte[] initialKey = quantumGen.GenerateInitialKey(_config.KeySize);

                // المزج الفوضوي
                // Chaotic mixing
                var chaos = new ChaoticMixer(_config.ChaosSeeds.LogisticSeed,
                                             _config.ChaosSeeds.HenonX,
                                             _config.ChaosSeeds.HenonY);
                byte[] hybridKey = chaos.GenerateHybridKey(initialKey);

                // بناء سياق الأمان
                // Build security context
                var context = BuildSecurityContext(request.SecurityContext);

                // اتخاذ القرار التكيفي
                // Make adaptive decision
                AdaptiveDecision decision = GetAdaptiveDecision(context);

                // تجربة كل محرك
                // Test every engine
                var results = new List<EncryptionResponse>();
                var enginesToTest = new[] { EngineType.AES, EngineType.ChaCha, EngineType.Hybrid };

                foreach (var engineType in enginesToTest)
                {
                    var engineDecision = decision with { EngineType = engineType };
                    var result = PerformEncryption(request.Message, hybridKey, engineDecision);
                    results.Add(result);
                }

                return Ok(new ComparisonResponse
                {
                    PlainText = request.Message,
                    Results = results
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during comparison");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على معلومات حول النظام
        /// Get information about the system
        /// </summary>
        [HttpGet("info")]
        public IActionResult GetInfo()
        {
            return Ok(new
            {
                supportedEngines = new[] { "AES", "ChaCha", "Hybrid" },
                keySize = _config.KeySize,
                hasAdaptiveModel = System.IO.File.Exists(_config.AdaptiveModelPath),
                adaptiveModelPath = _config.AdaptiveModelPath,
                status = "ONNX Model is Active and managing decisions."
            });
        }

        /// <summary>
        /// الحصول على سيناريوهات جاهزة للتجربة
        /// Get ready-made scenarios for testing
        /// </summary>
        [HttpGet("scenarios")]
        public IActionResult GetScenarios()
        {
            return Ok(PredefinedScenarios.GetScenarios());
        }

        /// <summary>
        /// تشفير باستخدام سيناريو محدد مسبقاً
        /// Encrypt using a predefined scenario
        /// </summary>
        [HttpPost("encrypt-by-scenario")]
        public IActionResult EncryptByScenario([FromQuery] string scenarioName, [FromBody] string message)
        {
            var scenario = PredefinedScenarios.GetScenarios()
                .FirstOrDefault(s => s.Name.Equals(scenarioName, StringComparison.OrdinalIgnoreCase));

            if (scenario == null) return NotFound("Scenario not found.");

            // توليد المفاتيح (نفس المنطق السابق)
            // Generate keys (same previous logic)
            var qrng = new SimulatedQrngSource();
            var quantumGen = new QuantumKeyGenerator(qrng);
            byte[] initialKey = quantumGen.GenerateInitialKey(_config.KeySize);
            var chaos = new ChaoticMixer(_config.ChaosSeeds.LogisticSeed, _config.ChaosSeeds.HenonX, _config.ChaosSeeds.HenonY);
            byte[] hybridKey = chaos.GenerateHybridKey(initialKey);

            // اتخاذ القرار باستخدام ONNX حصراً
            // Make decision using ONNX exclusively
            var decision = _adaptiveController!.Decide(scenario.Context);

            var result = PerformEncryption(message, hybridKey, decision);
            return Ok(new { scenario = scenario.Name, result });
        }

        private SecurityContext BuildSecurityContext(SecurityContextRequest? request)
        {
            if (request == null)
            {
                return SecurityContext.FromInputs(
                    throughputRequired: 750,
                    latencyTolerance: 60,
                    dataSensitivity: DataSensitivity.High,
                    deviceCapability: DeviceCapability.Standard,
                    threatLevel: ThreatLevel.Warning,
                    channelNoise: 0.08f,
                    deviceCount: 12,
                    historicalAttacks: 2);
            }

            return SecurityContext.FromInputs(
                throughputRequired: request.ThroughputRequired,
                latencyTolerance: request.LatencyTolerance,
                dataSensitivity: Enum.Parse<DataSensitivity>(request.DataSensitivity),
                deviceCapability: Enum.Parse<DeviceCapability>(request.DeviceCapability),
                threatLevel: Enum.Parse<ThreatLevel>(request.ThreatLevel),
                channelNoise: request.ChannelNoise,
                deviceCount: request.DeviceCount,
                historicalAttacks: request.HistoricalAttacks);
        }

        private AdaptiveDecision GetAdaptiveDecision(SecurityContext context)
        {
            return _adaptiveController!.Decide(context);
        }

        private EncryptionResponse PerformEncryption(string message, byte[] hybridKey, AdaptiveDecision decision)
        {
            // إنشاء المحرك
            ICryptoEngine engine = decision.EngineType switch
            {
                EngineType.AES => new AesEngine(),
                EngineType.ChaCha => new ChaChaEngine(),
                EngineType.Hybrid => new HybridEngine(),
                _ => throw new InvalidOperationException("Unsupported engine.")
            };

            // اشتقاق المفتاح
            byte[] derivedKey = engine.DeriveKey(hybridKey, decision);

            // تطبيق Kyber إذا لزم
            if (decision.UseKyber)
            {
                var kyber = new KyberWrapper();
                var (ciphertext, sharedSecret) = kyber.Encapsulate();
                derivedKey = KeyCombiner.Combine(derivedKey, sharedSecret);
            }

            // تحويل النص إلى بايتات
            byte[] payload = Encoding.UTF8.GetBytes(message);

            // التشفير
            var encryptWatch = Stopwatch.StartNew();
            byte[] encrypted = engine.Encrypt(payload, derivedKey);
            encryptWatch.Stop();

            // فك التشفير للتحقق
            var decryptWatch = Stopwatch.StartNew();
            byte[] decrypted = engine.Decrypt(encrypted, derivedKey);
            decryptWatch.Stop();

            string decryptedText = Encoding.UTF8.GetString(decrypted);
            bool matches = payload.SequenceEqual(decrypted);

            return new EncryptionResponse
            {
                PlainText = message,
                CipherText = Convert.ToBase64String(encrypted),
                DecryptedText = decryptedText,
                EngineType = decision.EngineType.ToString(),
                CipherLength = encrypted.Length,
                EncryptionTimeMs = encryptWatch.ElapsedMilliseconds,
                DecryptionTimeMs = decryptWatch.ElapsedMilliseconds,
                Match = matches,
                AdaptiveDecision = decision.ToString()
            };
        }
    }
}

