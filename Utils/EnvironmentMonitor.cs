using HybridCryptoSystem.AdaptiveLayer;
using System.Runtime.InteropServices;

namespace HybridCryptoSystem.Utils
{
    /// <summary>
    /// يقوم بجمع بيانات البيئة والشبكة تلقائياً دون تدخل المستخدم
    /// </summary>
    public static class EnvironmentMonitor
    {
        public static SecurityContext GetCurrentContext()
        {
            // 1. محاكاة قياس سرعة الشبكة (Throughput & Latency)
            int measuredLatency = new Random().Next(20, 150); // بالملي ثانية
            int measuredThroughput = new Random().Next(100, 900); // ميجابت/ثانية

            // 2. تحديد قدرات الجهاز تلقائياً
            var capability = GetDeviceCapability();

            // 3. محاكاة مستوى التهديد (يمكن ربطه بـ Firewall أو IDS)
            var threat = GetCurrentThreatLevel();

            // 4. حساسية البيانات (يمكن تحديدها بناءً على نوع التطبيق أو المجلد)
            var sensitivity = DataSensitivity.High; 

            return SecurityContext.FromInputs(
                throughputRequired: measuredThroughput,
                latencyTolerance: measuredLatency,
                dataSensitivity: sensitivity,
                deviceCapability: capability,
                threatLevel: threat,
                channelNoise: (float)new Random().NextDouble() * 0.1f,
                deviceCount: new Random().Next(1, 50),
                historicalAttacks: new Random().Next(0, 5)
            );
        }

        private static DeviceCapability GetDeviceCapability()
        {
            // منطق بسيط: إذا كان يعمل على بطارية أو معالج ضعيف
            // هنا نستخدم محاكاة، لكن في الواقع نستخدم System.Management
            if (RuntimeInformation.OSDescription.Contains("Phone") || RuntimeInformation.ProcessArchitecture == Architecture.Arm64)
                return DeviceCapability.LowPower;
            
            return DeviceCapability.HighPerformance;
        }

        private static ThreatLevel GetCurrentThreatLevel()
        {
            // محاكاة: في ساعة معينة أو عند وجود محاولات اختراق يرتفع التهديد
            int hour = DateTime.Now.Hour;
            if (hour > 22 || hour < 4) return ThreatLevel.Warning; // وقت حساس
            return ThreatLevel.Normal;
        }
    }
}
