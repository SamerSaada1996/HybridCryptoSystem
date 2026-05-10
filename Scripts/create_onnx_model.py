"""
سكريبت لإنشاء نموذج ONNX بسيط للقرار التكيفي
يتطلب: pip install onnx sklearn numpy
"""
import numpy as np
import onnx
from onnx import helper, TensorProto
from sklearn.ensemble import RandomForestClassifier
from sklearn.preprocessing import StandardScaler
import pickle

# إنشاء بيانات تدريب وهمية (محاكاة)
# في التطبيق الحقيقي، ستحتاج بيانات تدريب فعلية
np.random.seed(42)
n_samples = 1000

# 8 ميزات: throughput, latency, sensitivity, capability, threat, noise, devices, attacks
X_train = np.random.rand(n_samples, 8).astype(np.float32)

# إنشاء قرارات وهمية بناءً على قواعد بسيطة
y_engine = np.zeros(n_samples, dtype=np.int64)  # 0=AES, 1=ChaCha, 2=Hybrid
y_key = np.zeros(n_samples, dtype=np.int64)     # 0=32, 1=48, 2=64
y_chaos = np.ones(n_samples, dtype=np.int64)     # عدد طبقات الفوضى
y_kyber = np.zeros(n_samples, dtype=np.int64)    # 0=No, 1=Yes

for i in range(n_samples):
    throughput = X_train[i][0]
    threat = X_train[i][4]
    sensitivity = X_train[i][2]
    
    # منطق بسيط لاختيار المحرك
    if threat > 0.6:  # تهديد عالي
        y_engine[i] = 2  # Hybrid
        y_key[i] = 2     # 64 bytes
        y_chaos[i] = 3
        y_kyber[i] = 1   # نعم
    elif sensitivity > 0.5:  # حساسية عالية
        y_engine[i] = 1  # ChaCha
        y_key[i] = 1     # 48 bytes
        y_chaos[i] = 2
        y_kyber[i] = 1 if threat > 0.3 else 0
    else:  # عادي
        y_engine[i] = 0  # AES
        y_key[i] = 0     # 32 bytes
        y_chaos[i] = 1
        y_kyber[i] = 0

# تدريب نماذج Random Forest
scaler = StandardScaler()
X_scaled = scaler.fit_transform(X_train)

model_engine = RandomForestClassifier(n_estimators=10, max_depth=5, random_state=42)
model_engine.fit(X_scaled, y_engine)

model_key = RandomForestClassifier(n_estimators=10, max_depth=5, random_state=42)
model_key.fit(X_scaled, y_key)

model_chaos = RandomForestClassifier(n_estimators=10, max_depth=5, random_state=42)
model_chaos.fit(X_scaled, y_chaos)

model_kyber = RandomForestClassifier(n_estimators=10, max_depth=5, random_state=42)
model_kyber.fit(X_scaled, y_kyber)

# تحويل إلى ONNX (نحتاج sklearn-onnx)
try:
    from skl2onnx import convert_sklearn
    from skl2onnx.common.data_types import FloatTensorType
    
    # تعريف نوع المدخلات
    initial_type = [('float_input', FloatTensorType([None, 8]))]
    
    # تحويل نماذج المحرك
    onnx_engine = convert_sklearn(model_engine, initial_types=initial_type, target_opset=11)
    onnx_key = convert_sklearn(model_key, initial_types=initial_type, target_opset=11)
    onnx_chaos = convert_sklearn(model_chaos, initial_types=initial_type, target_opset=11)
    onnx_kyber = convert_sklearn(model_kyber, initial_types=initial_type, target_opset=11)
    
    # دمج النماذج في نموذج واحد (مبسط - سنستخدم نموذج واحد لكل قرار)
    # للبساطة، سنستخدم نموذج بسيط مبني يدوياً
    
    print("تم إنشاء النماذج بنجاح!")
    print("ملاحظة: هذا يتطلب skl2onnx. بدلاً من ذلك، سننشئ نموذج ONNX بسيط يدوياً.")
    
except ImportError:
    print("skl2onnx غير مثبت. سننشئ نموذج ONNX بسيط يدوياً...")

# إنشاء نموذج ONNX بسيط يدوياً
def create_simple_onnx_model():
    # المدخلات: 8 ميزات
    input_tensor = helper.make_tensor_value_info(
        'input', TensorProto.FLOAT, [1, 8]
    )
    
    # المخرجات: 4 قرارات
    # engine_out: [3] (AES, ChaCha, Hybrid)
    engine_out = helper.make_tensor_value_info(
        'engine_out', TensorProto.FLOAT, [1, 3]
    )
    
    # key_out: [3] (32, 48, 64 bytes)
    key_out = helper.make_tensor_value_info(
        'key_out', TensorProto.FLOAT, [1, 3]
    )
    
    # chaos_out: [4] (1, 2, 3, 4 layers)
    chaos_out = helper.make_tensor_value_info(
        'chaos_out', TensorProto.FLOAT, [1, 4]
    )
    
    # kyber_out: [2] (No, Yes)
    kyber_out = helper.make_tensor_value_info(
        'kyber_out', TensorProto.FLOAT, [1, 2]
    )
    
    # إنشاء عقد بسيطة (محاكاة منطق القرار)
    # سنستخدم Gemm (General Matrix Multiplication) لمحاكاة طبقة خطية بسيطة
    
    # أوزان وهمية (8 ميزات -> 3 قرارات للمحرك)
    weights_engine = np.random.randn(8, 3).astype(np.float32)
    bias_engine = np.random.randn(3).astype(np.float32)
    
    weights_key = np.random.randn(8, 3).astype(np.float32)
    bias_key = np.random.randn(3).astype(np.float32)
    
    weights_chaos = np.random.randn(8, 4).astype(np.float32)
    bias_chaos = np.random.randn(4).astype(np.float32)
    
    weights_kyber = np.random.randn(8, 2).astype(np.float32)
    bias_kyber = np.random.randn(2).astype(np.float32)
    
    # إنشاء عقد Gemm
    # للمحرك
    engine_gemm = helper.make_node(
        'Gemm',
        inputs=['input', 'W_engine', 'B_engine'],
        outputs=['engine_raw'],
        alpha=1.0,
        beta=1.0,
        transA=0,
        transB=0
    )
    
    engine_softmax = helper.make_node(
        'Softmax',
        inputs=['engine_raw'],
        outputs=['engine_out'],
        axis=1
    )
    
    # للمفتاح
    key_gemm = helper.make_node(
        'Gemm',
        inputs=['input', 'W_key', 'B_key'],
        outputs=['key_raw'],
        alpha=1.0,
        beta=1.0
    )
    
    key_softmax = helper.make_node(
        'Softmax',
        inputs=['key_raw'],
        outputs=['key_out'],
        axis=1
    )
    
    # للفوضى
    chaos_gemm = helper.make_node(
        'Gemm',
        inputs=['input', 'W_chaos', 'B_chaos'],
        outputs=['chaos_raw'],
        alpha=1.0,
        beta=1.0
    )
    
    chaos_softmax = helper.make_node(
        'Softmax',
        inputs=['chaos_raw'],
        outputs=['chaos_out'],
        axis=1
    )
    
    # لـ Kyber
    kyber_gemm = helper.make_node(
        'Gemm',
        inputs=['input', 'W_kyber', 'B_kyber'],
        outputs=['kyber_raw'],
        alpha=1.0,
        beta=1.0
    )
    
    kyber_softmax = helper.make_node(
        'Softmax',
        inputs=['kyber_raw'],
        outputs=['kyber_out'],
        axis=1
    )
    
    # إنشاء الأوزان كـ initializers
    W_engine = helper.make_tensor('W_engine', TensorProto.FLOAT, [8, 3], weights_engine.flatten())
    B_engine = helper.make_tensor('B_engine', TensorProto.FLOAT, [3], bias_engine.flatten())
    
    W_key = helper.make_tensor('W_key', TensorProto.FLOAT, [8, 3], weights_key.flatten())
    B_key = helper.make_tensor('B_key', TensorProto.FLOAT, [3], bias_key.flatten())
    
    W_chaos = helper.make_tensor('W_chaos', TensorProto.FLOAT, [8, 4], weights_chaos.flatten())
    B_chaos = helper.make_tensor('B_chaos', TensorProto.FLOAT, [4], bias_chaos.flatten())
    
    W_kyber = helper.make_tensor('W_kyber', TensorProto.FLOAT, [8, 2], weights_kyber.flatten())
    B_kyber = helper.make_tensor('B_kyber', TensorProto.FLOAT, [2], bias_kyber.flatten())
    
    # إنشاء الرسم البياني
    graph = helper.make_graph(
        nodes=[
            engine_gemm, engine_softmax,
            key_gemm, key_softmax,
            chaos_gemm, chaos_softmax,
            kyber_gemm, kyber_softmax
        ],
        name='AdaptiveDecisionModel',
        inputs=[input_tensor],
        outputs=[engine_out, key_out, chaos_out, kyber_out],
        initializer=[W_engine, B_engine, W_key, B_key, W_chaos, B_chaos, W_kyber, B_kyber]
    )
    
    # إنشاء النموذج
    model = helper.make_model(graph, producer_name='HybridCryptoSystem')
    model.opset_import[0].version = 11
    
    # التحقق من النموذج
    onnx.checker.check_model(model)
    
    return model

# إنشاء النموذج
model = create_simple_onnx_model()

# حفظ النموذج
output_path = '../adaptive_model.onnx'
onnx.save(model, output_path)
print(f"تم حفظ النموذج في: {output_path}")
print("النموذج جاهز للاستخدام!")

