namespace HybridCryptoSystem.AdaptiveLayer
{
    public enum EngineType { AES, ChaCha, Hybrid }

    public record AdaptiveDecision
    {
        public EngineType EngineType { get; init; }
        public int KeyLength { get; init; }
        public int ChaosLayers { get; init; }
        public bool UseKyber { get; init; }

        public override string ToString() =>
            $"Engine={EngineType}, KeyLength={KeyLength}, ChaosLayers={ChaosLayers}, Kyber={UseKyber}";
    }
}

