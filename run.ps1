# سكريبت لتشغيل المشروع مع التأكد من جاهزية نموذج ONNX
Write-Host "=== Hybrid Crypto System - Auto Starter ===" -ForegroundColor Cyan

# 1. فحص وجود ملف النموذج
$onnxPath = "./adaptive_model.onnx"
if (-not (Test-Path $onnxPath)) {
    Write-Host "[!] ONNX model not found. Attempting to generate it..." -ForegroundColor Yellow
    if (Test-Path "./Scripts/create_onnx_model.py") {
        python ./Scripts/create_onnx_model.py
    } else {
        Write-Host "[ERR] Generation script not found. Please ensure Scripts/create_onnx_model.py exists." -ForegroundColor Red
        exit
    }
} else {
    Write-Host "[OK] ONNX model found." -ForegroundColor Green
}

# 2. بناء وتشغيل المشروع
Write-Host "[*] Building and Starting .NET Web API..." -ForegroundColor Cyan
dotnet run --launch-profile http
