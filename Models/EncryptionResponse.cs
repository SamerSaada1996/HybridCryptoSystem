namespace HybridCryptoSystem.Models
{
    /// <summary>
    /// استجابة عملية التشفير
    /// </summary>
    public class EncryptionResponse
    {
        /// <summary>
        /// النص الأصلي
        /// </summary>
        public string PlainText { get; set; } = string.Empty;

        /// <summary>
        /// النص المشفر بصيغة Base64
        /// </summary>
        public string CipherText { get; set; } = string.Empty;

        /// <summary>
        /// النص المفكوك (للتحقق)
        /// </summary>
        public string DecryptedText { get; set; } = string.Empty;

        /// <summary>
        /// نوع المحرك المستخدم
        /// </summary>
        public string EngineType { get; set; } = string.Empty;

        /// <summary>
        /// طول البيانات المشفرة بالبايت
        /// </summary>
        public int CipherLength { get; set; }

        /// <summary>
        /// زمن التشفير بالميلي ثانية
        /// </summary>
        public long EncryptionTimeMs { get; set; }

        /// <summary>
        /// زمن فك التشفير بالميلي ثانية
        /// </summary>
        public long DecryptionTimeMs { get; set; }

        /// <summary>
        /// هل النص المفكوك يطابق النص الأصلي؟
        /// </summary>
        public bool Match { get; set; }

        /// <summary>
        /// القرار التكيفي المستخدم
        /// </summary>
        public string AdaptiveDecision { get; set; } = string.Empty;
    }

    /// <summary>
    /// استجابة مقارنة المحركات
    /// </summary>
    public class ComparisonResponse
    {
        /// <summary>
        /// النص الأصلي
        /// </summary>
        public string PlainText { get; set; } = string.Empty;

        /// <summary>
        /// نتائج كل محرك
        /// </summary>
        public List<EncryptionResponse> Results { get; set; } = new();
    }
}

