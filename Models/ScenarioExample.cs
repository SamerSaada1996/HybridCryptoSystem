using HybridCryptoSystem.AdaptiveLayer;

namespace HybridCryptoSystem.Models
{
    public record ScenarioExample
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public SecurityContext Context { get; init; } = null!;
    }

    public static class PredefinedScenarios
    {
        public static List<ScenarioExample> GetScenarios() => new List<ScenarioExample>
        {
            new ScenarioExample
            {
                Name = "High Security (Critical)",
                Description = "تهديد عالي وحساسية بيانات قصوى - يتطلب تشفير هجين و Kyber",
                // High threat and maximum data sensitivity - requires hybrid encryption and Kyber
                Context = SecurityContext.FromInputs(
                    throughputRequired: 200,
                    latencyTolerance: 100,
                    dataSensitivity: DataSensitivity.High,
                    deviceCapability: DeviceCapability.HighPerformance,
                    threatLevel: ThreatLevel.Critical,
                    channelNoise: 0.05f,
                    deviceCount: 5,
                    historicalAttacks: 10
                )
            },
            new ScenarioExample
            {
                Name = "IOT Device (Low Power)",
                Description = "جهاز موارد محدودة - يفضل استخدام ChaCha لتوفير الطاقة",
                // Resource-constrained device - prefers ChaCha to save power
                Context = SecurityContext.FromInputs(
                    throughputRequired: 50,
                    latencyTolerance: 200,
                    dataSensitivity: DataSensitivity.Medium,
                    deviceCapability: DeviceCapability.LowPower,
                    threatLevel: ThreatLevel.Normal,
                    channelNoise: 0.15f,
                    deviceCount: 100,
                    historicalAttacks: 0
                )
            },
            new ScenarioExample
            {
                Name = "Standard Business",
                Description = "ظروف عمل عادية - يستخدم AES بشكل افتراضي",
                // Normal business conditions - uses AES by default
                Context = SecurityContext.FromInputs(
                    throughputRequired: 500,
                    latencyTolerance: 50,
                    dataSensitivity: DataSensitivity.Low,
                    deviceCapability: DeviceCapability.Standard,
                    threatLevel: ThreatLevel.Warning,
                    channelNoise: 0.02f,
                    deviceCount: 20,
                    historicalAttacks: 1
                )
            }
        };
    }
}
