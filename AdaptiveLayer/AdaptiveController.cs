using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using HybridCryptoSystem.Utils;

namespace HybridCryptoSystem.AdaptiveLayer
{
    public class AdaptiveController
    {
        private readonly InferenceSession? _session;

        public AdaptiveController(string onnxPath)
        {
            if (File.Exists(onnxPath))
            {
                // تحميل نموذج ONNX لمرة واحدة لاستخدامه في كل القرارات
                _session = new InferenceSession(onnxPath);
            }
            else
            {
                Logger.Info($"ONNX model not found at {onnxPath}, will use default decisions.");
            }
        }

        public AdaptiveDecision Decide(SecurityContext context)
        {
            if (_session == null)
            {
                // قرار افتراضي عند عدم وجود نموذج
                return new AdaptiveDecision
                {
                    EngineType = EngineType.AES,
                    KeyLength = 32,
                    ChaosLayers = 2,
                    UseKyber = context.Threat != ThreatLevel.Normal
                };
            }

            // تحويل سياق الأمان إلى متجه سمات بعد التطبيع
            float[] features = context.ToFeatureVector();
            var inputs = new List<NamedOnnxValue>
            {

                NamedOnnxValue.CreateFromTensor("input",
                    new DenseTensor<float>(features, new[] { 1, features.Length }))
            };
            // تنفيذ الاستدلال لمرة واحدة وإرجاع المخرجات
            using var results = _session.Run(inputs);

            // using IDisposableReadOnlyCollection<DisposableNamedOnnxValue> results = _session.Run(inputs);
            return ParseOutputs(results);
        }

        private AdaptiveDecision ParseOutputs(IDisposableReadOnlyCollection<DisposableNamedOnnxValue> results)
        {
            // محاكاة لنتائج النموذج (في التطبيق الحقيقي، استخدم المخرجات الفعلية)
            // هذا مثال مبسط
            int engineType = 0; // AES
            int keyChoice = 2; // 32 bytes
            int chaosChoice = 2;
            int kyberChoice = 1;

            try
            {
                var engineTensor = results.FirstOrDefault(r => r.Name == "engine_out");
                var keyTensor = results.FirstOrDefault(r => r.Name == "key_out");
                var chaosTensor = results.FirstOrDefault(r => r.Name == "chaos_out");
                var kyberTensor = results.FirstOrDefault(r => r.Name == "kyber_out");

                if (engineTensor?.Value is Tensor<float> e) engineType = ArgMax(e);
                if (keyTensor?.Value is Tensor<float> k) keyChoice = ArgMax(k);
                if (chaosTensor?.Value is Tensor<float> c) chaosChoice = ArgMax(c);
                if (kyberTensor?.Value is Tensor<float> ky) kyberChoice = ArgMax(ky);
            }
            catch
            {
                // في حالة الخطأ، استخدم القيم الافتراضية
            }

            return new AdaptiveDecision
            {
                EngineType = (EngineType)engineType,
                KeyLength = keyChoice switch { 0 => 32, 1 => 48, _ => 64 },
                ChaosLayers = chaosChoice,
                UseKyber = kyberChoice == 1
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

