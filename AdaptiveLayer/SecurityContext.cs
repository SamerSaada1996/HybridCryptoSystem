namespace HybridCryptoSystem.AdaptiveLayer
{
    public enum DataSensitivity { Low, Medium, High }
    public enum DeviceCapability { LowPower, Standard, HighPerformance }
    public enum ThreatLevel { Normal, Warning, Critical }

    public record SecurityContext
    (
        int ThroughputRequired,
        int LatencyTolerance,
        DataSensitivity Sensitivity,
        DeviceCapability Capability,
        ThreatLevel Threat,
        float ChannelNoise,
        int DeviceCount,
        int HistoricalAttacks
    )
    {
        // مُنشئ مساعد يسهل تعبئة الخصائص من قيم مجردة
        public static SecurityContext FromInputs(
            int throughputRequired, int latencyTolerance,
            DataSensitivity dataSensitivity,
            DeviceCapability deviceCapability,
            ThreatLevel threatLevel,
            float channelNoise,
            int deviceCount,
            int historicalAttacks)
        {
            return new SecurityContext(
                throughputRequired,
                latencyTolerance,
                dataSensitivity,
                deviceCapability,
                threatLevel,
                channelNoise,
                deviceCount,
                historicalAttacks);
        }

        // تحويل الخصائص إلى متجه سمات جاهز للنموذج (مع تطبيع الحدود)
        public float[] ToFeatureVector()
        {
            return new[]
            {
                Normalize(ThroughputRequired, 0, 1000),
                Normalize(LatencyTolerance, 0, 200),
                (float)Sensitivity / 2f,
                (float)Capability / 2f,
                (float)Threat / 2f,
                ChannelNoise,
                Normalize(DeviceCount, 1, 100),
                Normalize(HistoricalAttacks, 0, 5)
            };
        }

        private static float Normalize(int value, int min, int max) =>
            (value - min) / (float)(max - min);
    }
}

