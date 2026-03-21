# HEX Home Menu Tool v5

هذه النسخة تضيف شيئين في نفس الوقت:

1. **Art Tool** لتبديل صور المنيو بسرعة من الـ Profile.
2. **Layout Tool** لتحريك العناصر وتغيير حجمها من نفس النافذة بدون اللعب كل مرة في الـ Hierarchy.

## قبل التركيب
- افتح فقط: `Assets/Scenes/HomeScene.unity`
- أوقف **Play Mode** قبل أي تعديل أو حفظ.
- لا تحذف المنيو القديم. هذه الأداة تشتغل فوق نفس العناصر الموجودة أصلًا.

## التركيب
1. خذ Backup للمشروع.
2. احذف المجلد القديم فقط:
   `Assets/HEXHomeMenuTool`
3. فك هذا الـ zip داخل جذر المشروع.
4. افتح Unity وخله يكمّل Compile.
5. افتح المشهد الصحيح:
   `Assets/Scenes/HomeScene.unity`
6. من الأعلى افتح:
   `Tools > HEX Home Menu > Menu Tool`
7. اضغط:
   `Install / Refresh On Current Scene`
8. إذا كان عندك مكوّن قديم متكرر على عنصر غير الـ Canvas الرئيسي، اضغط:
   `Reattach Tool To Canvas`

## كيف تستخدم تبديل الصور
- من نافذة التول، انزل لقسم **Art Profile**.
- بدّل الـ sprites المطلوبة.
- اضغط **Apply Profile Now**.

## كيف تستخدم تحريك العناصر
- من نافذة التول، انزل لقسم **Layout Tool**.
- اضغط أول مرة:
  `Capture Current Scene Layout`
  حتى يحفظ أماكن العناصر الحالية داخل الـ Profile.
- اختر العنصر من **Selected Element**.
- عندك 3 طرق للتعديل:
  - الأسهم السريعة لتحريك العنصر خطوة بخطوة
  - تعديل القيم يدويًا داخل `anchoredPosition`, `sizeDelta`, `localScale`
  - `Capture Selected From Scene` إذا عدلت يدويًا في الـ Inspector وتبي تحفظ نفس المكان
- بعد أي تعديل، اضغط:
  `Apply Selected To Scene`
  أو:
  `Apply All Layout Now`

## العناصر المدعومة في Layout Tool
- أعلى المنيو:
  - Settings
  - Mail
  - Gems
  - Coins
- وسط الصفحة:
  - Free Coins
  - Gifts
  - Main Button 1
  - Main Button 2
  - Main Button 3
- أسفل المنيو:
  - Market
  - My Team
  - Home
  - Friends
  - Ranking
- Panel_Customs:
  - My Team tab
  - My Hero tab

## ملاحظات
- إذا عنصر معيّن ما ظهر في `Scene Target` فاضغط أولًا `Auto Find References`.
- إذا الصورة الجديدة مختلفة جدًا بالمقاس، قد تحتاج تعديل بسيط في `sizeDelta`.
- تحذير الخط الأصفر الخاص بـ `Bangers SDF` ليس من الأداة؛ هو من الخط نفسه إذا كان النص يحتوي أحرف غير مدعومة.
