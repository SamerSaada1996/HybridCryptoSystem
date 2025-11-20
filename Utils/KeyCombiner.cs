namespace HybridCryptoSystem.Utils
{
    public static class KeyCombiner
    {
        public static byte[] Combine(byte[] key1, byte[] key2)
        {
            byte[] combined = new byte[Math.Max(key1.Length, key2.Length)];
            for (int i = 0; i < combined.Length; i++)
            {
                byte a = i < key1.Length ? key1[i] : (byte)0;
                byte b = i < key2.Length ? key2[i] : (byte)0;
                // XOR بسيط لتجميع مفتاحين بطولين مختلفين دون فقدان البيانات
                combined[i] = (byte)(a ^ b);
            }
            return combined;
        }
    }
}

