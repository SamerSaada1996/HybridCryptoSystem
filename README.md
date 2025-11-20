# Hybrid Crypto System - نظام التشفير الهجين

## نظرة عامة
نظام تشفير متعدد الطبقات يجمع بين:
- التوزيع الكمومي للمفاتيح (QKD/QRNG)
- التشفير الفوضوي (Chaotic Maps)
- التعلم الآلي التكيفي (ML)
- خوارزميات ما بعد الكم (PQC - Kyber)

## المتطلبات
- .NET 8.0 SDK
- Visual Studio 2022 أو أي محرر يدعم C#

## التثبيت
1. استنسخ المشروع
2. افتح Terminal في مجلد المشروع
3. قم بتشغيل: `dotnet restore`
4. قم بتشغيل: `dotnet build`
5. قم بتشغيل: `dotnet run`

## ملاحظات
- حالياً يستخدم `SimulatedQrngSource` كمحاكاة لجهاز QRNG
- نموذج ML (ONNX) اختياري - إذا لم يكن موجوداً، سيستخدم قرارات افتراضية
- Kyber محاكى حالياً - في التطبيق الحقيقي، استخدم مكتبة BouncyCastle أو التنفيذ الرسمي

## البنية
- `QuantumLayer/`: توليد المفاتيح الكمومية
- `ChaosLayer/`: المزج الفوضوي
- `AdaptiveLayer/`: نموذج ML التكيفي
- `SymmetricEngines/`: محركات التشفير (AES, ChaCha, Hybrid)
- `PQCLayer/`: تغليف Kyber
- `Utils/`: أدوات مساعدة

## الاستخدام
قم بتعديل `appsettings.json` حسب احتياجاتك، ثم شغّل البرنامج.

