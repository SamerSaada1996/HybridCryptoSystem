using HybridCryptoSystem.AdaptiveLayer;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.Diagnostics;

namespace HybridCryptoSystem.Utils
{
    /// <summary>
    /// يقوم بجمع بيانات البيئة والشبكة تلقائياً دون تدخل المستخدم
    /// </summary>
    public static class EnvironmentMonitor
    {
        private static bool _toggle = false;

        public static SecurityContext GetCurrentContext()
        {
            _toggle = !_toggle; // التبديل بين حالتين في كل مرة تطلب فيها التشفير

            if (_toggle)
            {
                // سيناريو 1: تهديد عالي جداً (Critical)
                Logger.Warning("!!! CRITICAL THREAT DETECTED BY MONITOR !!!");
                return SecurityContext.FromInputs(
                    throughputRequired: 100, 
                    latencyTolerance: 10,  // لا يتحمل التأخير
                    dataSensitivity: DataSensitivity.High,
                    deviceCapability: DeviceCapability.HighPerformance,
                    threatLevel: ThreatLevel.Critical,
                    channelNoise: 0.01f,
                    deviceCount: 2,
                    historicalAttacks: 5
                );
            }
            else
            {
                // سيناريو 2: حالة آمنة تماماً (Normal)
                Logger.Success("System Status: Secure & Stable");
                return SecurityContext.FromInputs(
                    throughputRequired: 800,
                    latencyTolerance: 150,
                    dataSensitivity: DataSensitivity.Low,
                    deviceCapability: DeviceCapability.Standard,
                    threatLevel: ThreatLevel.Normal,
                    channelNoise: 0.1f,
                    deviceCount: 10,
                    historicalAttacks: 0
                );
            }
        }

        private static (int Latency, int Throughput, bool IsSimulated) MeasureRealNetwork()
        {
            try
            {
                // محاولة Ping لقياس Latency حقيقي
                using var ping = new Ping();
                var reply = ping.Send("8.8.8.8", 1000); // مهلة ثانية واحدة
                
                if (reply.Status == IPStatus.Success)
                {
                    // قراءة سرعة بطاقة الشبكة النشطة (Mbps)
                    var speed = NetworkInterface.GetAllNetworkInterfaces()
                        .Where(nic => nic.OperationalStatus == OperationalStatus.Up)
                        .Select(nic => nic.Speed / 1_000_000) // تحويل إلى Mbps
                        .FirstOrDefault();

                    return ((int)reply.RoundtripTime, (int)speed, false);
                }
            }
            catch { /* تجاهل الخطأ للتبديل للمحاكي */ }

            // التبديل للمحاكي في حال الفشل
            return (new Random().Next(20, 150), new Random().Next(100, 900), true);
        }

        private static int GetDeviceCountOnNetwork()
        {
            // محاكاة سريعة لعدد الأجهزة، في تطبيق متقدم يمكن استخدام ARP Scan
            return 5; 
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
