namespace HybridCryptoSystem.Models
{
    /// <summary>
    /// طلب تشفير نص معين
    /// </summary>
    public class EncryptionRequest
    {
        /// <summary>
        /// النص المراد تشفيره
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// نوع محرك التشفير (AES, ChaCha, Hybrid). إذا لم يُحدد، سيتم استخدام القرار التكيفي
        /// </summary>
        public string? EngineType { get; set; }

        /// <summary>
        /// سياق الأمان (اختياري). إذا لم يُحدد، سيتم استخدام قيم افتراضية
        /// </summary>
        public SecurityContextRequest? SecurityContext { get; set; }
    }

    /// <summary>
    /// طلب سياق الأمان
    /// </summary>
    public class SecurityContextRequest
    {
        public int ThroughputRequired { get; set; } = 750;
        public int LatencyTolerance { get; set; } = 60;
        public string DataSensitivity { get; set; } = "High";
        public string DeviceCapability { get; set; } = "Standard";
        public string ThreatLevel { get; set; } = "Warning";
        public float ChannelNoise { get; set; } = 0.08f;
        public int DeviceCount { get; set; } = 12;
        public int HistoricalAttacks { get; set; } = 2;
    }
}

