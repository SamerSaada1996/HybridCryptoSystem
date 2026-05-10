namespace HybridCryptoSystem.Utils
{
    public static class Logger
    {
        public static void Info(string message) =>
            Console.WriteLine($"[INFO] {DateTime.Now:HH:mm:ss} - {message}");

        public static void Success(string message) =>
            Console.WriteLine($"[OK]   {DateTime.Now:HH:mm:ss} - {message}");

        public static void Warning(string message) =>
            Console.WriteLine($"[WARN] {DateTime.Now:HH:mm:ss} - {message}");

        public static void Error(string message) =>
            Console.WriteLine($"[ERR]  {DateTime.Now:HH:mm:ss} - {message}");
    }
}

