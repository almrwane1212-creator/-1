# بناء مشروع صقور الميدان من GitHub عبر الهاتف

هذا المشروع يحتوي على Workflow في `.github/workflows/build.yml`. عند تشغيله، يستخدم GitHub Actions وUnity 2022.3.40f1، ينفذ `BuildAutomation.BuildAndroid`، ينشئ المشاهد والـPrefabs تلقائيًا، ثم يبني APK ويرفعه كـArtifact.
قبل تشغيل Unity، ينفذ Workflow مرحلة `Validate project sources` عبر `Tools/validate_project.py` لفحص الأقواس، الأصناف المكررة، وملفات البناء المطلوبة. إذا فشل هذا الفحص فلن يبدأ بناء Android.

## 1. رفع المشروع

من تطبيق GitHub أو موقع GitHub على الهاتف، أنشئ مستودعًا جديدًا، ثم ارفع محتويات مجلد `SuqoorAlMaidanUnity` إلى الفرع `main`. يجب أن يكون ملف `Packages/manifest.json` في جذر المشروع، وأن يكون مجلد `Assets` في الجذر نفسه.

## 2. ترخيص Unity

في إعدادات المستودع افتح `Settings > Secrets and variables > Actions > New repository secret` وأضف أسرار Unity التي يوفرها ترخيصك:

- `UNITY_LICENSE`: محتوى ملف ترخيص Unity بصيغة ULF.
- `UNITY_EMAIL`: البريد المرتبط بترخيص Unity.
- `UNITY_PASSWORD`: كلمة مرور حساب Unity.

لا تضع هذه القيم داخل ملفات المشروع أو داخل workflow. يحتاج GitHub Actions إلى ترخيص Unity صالح، وقد يتطلب Unity Personal تفعيلًا مناسبًا لحسابك.

## 3. التوقيع الاختياري

للتجربة السريعة يمكن تشغيل البناء بدون Keystore مخصص، وسيستخدم Unity إعداد debug. لنسخة توزيع موقعة، أضف أسرار Keystore التالية:

- `ANDROID_KEYSTORE_NAME`
- `ANDROID_KEYSTORE_BASE64`
- `ANDROID_KEYSTORE_PASS`
- `ANDROID_KEYALIAS_NAME`
- `ANDROID_KEYALIAS_PASS`

يجب أن يكون `ANDROID_KEYSTORE_BASE64` ناتج تحويل ملف keystore إلى Base64، وليس مسارًا محليًا.

## 4. تشغيل البناء

من GitHub على الهاتف افتح تبويب `Actions`، اختر `Build Unity Android APK`، اضغط `Run workflow` واختر الفرع `main`. بعد انتهاء المهمة افتح آخر تشغيل ناجح، ثم قسم `Artifacts` ونزّل `suqoor-al-maidan-android-apk`.

## 5. ملاحظات مهمة

هذا المسار يبني APK داخل GitHub Actions فقط. لا يمكن تأكيد نجاح البناء قبل تشغيل Workflow فعليًا في مستودع يملك أسرار Unity الصحيحة. إذا ظهر خطأ، افتح سجل خطوة `Build Unity project` وانسخ أول رسالة خطأ كاملة.

لا ترفع ملف APK أو keystore إلى GitHub. استخدم Artifacts وSecrets فقط.
