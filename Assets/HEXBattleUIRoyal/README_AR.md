# HEX Battle UI Royal

هذه الحزمة تجمع في **مجلد واحد فقط**:
- نظام الـ battle UI anchored الحالي
- الـ royal top HUD الجديد
- Tool واحدة للتحكم

المسار:
- `Tools > HEX Battle UI > Battle HUD Manager`

## ماذا بقي كما هو
- My Team / My Hero
- Hero deploy / charge / cast
- Hero command layer
- GameManager
- GameOverManager
- منطق القتال الحالي

## ماذا أضفت
- Timer royal في أعلى المنتصف
- Gold chip مربوط بذهب اللاعب الحقيقي من `GameManager`
- Power chips يمين ويسار مربوطة بحساب واقعي من الوحدات/الهيرو/المباني حسب الإعدادات
- Tool واحدة للتعديل على:
  - مدة المباراة
  - إظهار/إخفاء Timer / Gold / Power
  - offsets / sizes / fonts / colors
  - Replace PNG للـ royal HUD
  - Replace PNG لصور البانرات والهيرو الأساسية
  - Apply To Current Scene
  - Save Defaults

## طريقة التركيب
1. احذف كل المجلدات القديمة المذكورة في `CLEAN_OLD_FILES_FIRST.txt`
2. احذف أي scene objects قديمة مذكورة في نفس الملف إن وجدت
3. انسخ `Assets/HEXBattleUIRoyal` فقط داخل مشروعك
4. افتح Unity وانتظر الـ compile
5. افتح `BattleScene`
6. افتح tool من:
   - `Tools > HEX Battle UI > Battle HUD Manager`
7. اضغط:
   - `Use Exact Royal Layout`
   - ثم `Apply To Current Scene`
8. احفظ المشهد
9. اختبر على Device Simulator

## ملاحظات مهمة
- هذه الحزمة تتوقع أنك **حذفت النسخ القديمة** قبل التركيب
- أبقيت أسماء الكلاسات الأساسية القديمة عمدًا حتى لا تنكسر المراجع الموجودة عندك داخل المشهد بعد حذف المجلدات القديمة
- إذا عدلت القيم والنتيجة أعجبتك، اضغط `Save Defaults`
