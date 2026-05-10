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
        public static SecurityContext GetCurrentContext()
        {
            // 1. قياس الشبكة الحقيقية (أو المحاكاة إذا لم تتوفر)
            var network = MeasureRealNetwork();
            var rand = new Random();

            // 2. محاكاة "حدث أمني" عشوائي (Security Event)
            bool isUnderAttack = rand.Next(0, 100) > 50; // احتمال 50% لوجود تهديد
            
            // 3. دمج البيانات الحقيقية مع العشوائية
            int finalLatency = network.Latency + rand.Next(-10, 10); // إضافة تذبذب بسيط
            int finalThroughput = network.Throughput + rand.Next(-50, 50);
            
            var threat = isUnderAttack ? ThreatLevel.Critical : (rand.Next(0, 10) > 7 ? ThreatLevel.Warning : ThreatLevel.Normal);
            var sensitivity = isUnderAttack ? DataSensitivity.High : DataSensitivity.Medium;

            if (isUnderAttack)
                Logger.Warning(">>> DYNAMIC MONITOR: SECURITY BREACH SUSPECTED!");
            else
                Logger.Success(">>> DYNAMIC MONITOR: NETWORK STABLE");

            Logger.Info($"Context: Latency={finalLatency}ms, Speed={finalThroughput}Mbps, Threat={threat}");

            return SecurityContext.FromInputs(
                throughputRequired: Math.Max(10, finalThroughput),
                latencyTolerance: Math.Max(5, finalLatency),
                dataSensitivity: sensitivity,
                deviceCapability: GetDeviceCapability(),
                threatLevel: threat,
                channelNoise: (float)rand.NextDouble() * 0.15f,
                deviceCount: network.IsSimulated ? rand.Next(1, 100) : GetDeviceCountOnNetwork(),
                historicalAttacks: isUnderAttack ? rand.Next(5, 20) : rand.Next(0, 3)
            );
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
