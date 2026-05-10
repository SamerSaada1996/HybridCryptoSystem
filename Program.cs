using HybridCryptoSystem.Utils;

namespace HybridCryptoSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // إضافة خدمات API
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Hybrid Crypto System API",
                    Version = "v1",
                    Description = "نظام تشفير هجين يستخدم الكم، الفوضى، والتشفير ما بعد الكم",
                    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                    {
                        Name = "Hybrid Crypto System"
                    }
                });
            });

            // إضافة CORS للسماح بالوصول من أي مصدر (يمكن تقييده لاحقاً)
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            // تفعيل Swagger في جميع البيئات
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hybrid Crypto System API v1");
                c.RoutePrefix = string.Empty; // جعل Swagger في الصفحة الرئيسية
            });

            app.UseCors("AllowAll");
            app.UseRouting();
            app.UseAuthorization();
            app.MapControllers();

            Logger.Info("=== Hybrid Crypto System API Started ===");
            Logger.Info("Swagger UI available at: http://localhost:5000 or https://localhost:5001");
            Logger.Info("Press Ctrl+C to stop the server");

            app.Run();
        }
    }
}

