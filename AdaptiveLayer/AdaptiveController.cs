using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using HybridCryptoSystem.Utils;

namespace HybridCryptoSystem.AdaptiveLayer
{
    public interface IAdaptiveController
    {
        AdaptiveDecision Decide(SecurityContext context);
    }

    public class AdaptiveController : IAdaptiveController
    {
        private static InferenceSession? _session;
        private static readonly object _lock = new object();

        public AdaptiveController(string onnxPath)
        {
            InitializeSession(onnxPath);
        }

        private void InitializeSession(string onnxPath)
        {
            if (_session != null) return;

            lock (_lock)
            {
                if (_session != null) return;

                if (File.Exists(onnxPath))
                {
                    try
                    {
                        _session = new InferenceSession(onnxPath);
                        Logger.Info($"ONNX model loaded successfully from {onnxPath}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Failed to load ONNX model: {ex.Message}");
                    }
                }
                else
                {
                    Logger.Warning($"ONNX model not found at {onnxPath}, system will use default logic.");
                }
            }
        }

        public AdaptiveDecision Decide(SecurityContext context)
        {
            if (_session == null)
            {
                return GetDefaultDecision(context);
            }

            try
            {
                // تحويل سياق الأمان إلى متجه سمات بعد التطبيع
                // Convert security context to feature vector after normalization
                float[] features = context.ToFeatureVector();
                var inputs = new List<NamedOnnxValue>
                {
                    NamedOnnxValue.CreateFromTensor("input",
                        new DenseTensor<float>(features, new[] { 1, features.Length }))
                };

                // تنفيذ الاستدلال لمرة واحدة وإرجاع المخرجات
                // Perform inference once and return outputs
                using var results = _session.Run(inputs);
                return ParseOutputs(results);
            }
            catch (Exception ex)
            {
                Logger.Error($"Inference error: {ex.Message}");
                return GetDefaultDecision(context);
            }
        }

        private AdaptiveDecision ParseOutputs(IDisposableReadOnlyCollection<DisposableNamedOnnxValue> results)
        {
            // استخراج القيم الفعلية من النموذج
            // Extract actual values from the model
            int engineType = 0; 
            int keyChoice = 0; 
            int chaosChoice = 1;
            bool useKyber = false;

            var engineTensor = results.FirstOrDefault(r => r.Name == "engine_out")?.Value as Tensor<float>;
            var keyTensor = results.FirstOrDefault(r => r.Name == "key_out")?.Value as Tensor<float>;
            var chaosTensor = results.FirstOrDefault(r => r.Name == "chaos_out")?.Value as Tensor<float>;
            var kyberTensor = results.FirstOrDefault(r => r.Name == "kyber_out")?.Value as Tensor<float>;

            if (engineTensor != null) engineType = ArgMax(engineTensor);
            if (keyTensor != null) keyChoice = ArgMax(keyTensor);
            if (chaosTensor != null) chaosChoice = ArgMax(chaosTensor) + 1; // 0,1,2,3 -> 1,2,3,4 layers
            // 0,1,2,3 -> 1,2,3,4 layers
            if (kyberTensor != null) useKyber = ArgMax(kyberTensor) == 1;

            return new AdaptiveDecision
            {
                EngineType = (EngineType)engineType,
                KeyLength = keyChoice switch { 0 => 16, 1 => 24, _ => 32 }, // أحجام صحيحة: 128, 192, 256 بت
                // Correct sizes: 128, 192, 256 bits
                ChaosLayers = chaosChoice,
                UseKyber = useKyber
            };
        }

        private AdaptiveDecision GetDefaultDecision(SecurityContext context)
        {
            return new AdaptiveDecision
            {
                EngineType = context.Threat == ThreatLevel.Critical ? EngineType.Hybrid : EngineType.AES,
                KeyLength = context.Sensitivity == DataSensitivity.High ? 32 : 16,
                ChaosLayers = (int)context.Threat + 1,
                UseKyber = context.Threat != ThreatLevel.Normal
            };
        }

        private static int ArgMax(Tensor<float> tensor)
        {
            var data = tensor.ToArray();
            float max = float.MinValue;
            int index = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] > max)
                {
                    max = data[i];
                    index = i;
                }
            }
            return index;
        }
    }
}

