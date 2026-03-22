# HEX Home Menu Tool v9

- هذه النسخة تنظف عناصر الـ overlay القديمة `HEX_Tool_TopSettings` و `HEX_Tool_TopMail` تلقائيًا.
- لم يعد التول يفرض `Preserve Aspect = true` على كل الصور، لذلك لن تنكمش الخلفيات بعد الآن.
- إذا كنت مركب نسخة أقدم، يكفي أن تستبدل مجلد `Assets/HEXHomeMenuTool` ثم تضغط `Install / Refresh On Current Scene`.

# HEX Home Menu Tool v6

هذه النسخة تصلّح نقطتين مهمات:

1. **Mail / Settings** في الأعلى صارت قابلة للتحريك حتى لو المشهد الأصلي ما فيه GameObjects منفصلة لها.
2. خطأ **Parameter 'close' does not exist** تم ترقيعه بطريقتين:
   - `ResetStats.cs` صار آمن وما يحاول يعمل Reset لباراميتر غير موجود.
   - `Button.controller` صار فيه Trigger باسم `close` أيضًا، حتى ما ترجع نفس المشكلة.

## قبل التركيب
- افتح فقط: `Assets/Scenes/HomeScene.unity`
- أوقف **Play Mode** قبل أي تعديل أو حفظ.
- لا تحذف المنيو القديم. هذه الأداة تشتغل فوق نفس العناصر الموجودة أصلًا.

## التركيب
1. خذ Backup للمشروع.
2. احذف المجلد القديم فقط:
   `Assets/HEXHomeMenuTool`
3. فك هذا الـ zip داخل جذر المشروع.
4. وافق على الاستبدال إذا طلب منك لهذه الملفات:
   - `Assets/UI Mobile Menu Game/Scripts/ResetStats.cs`
   - `Assets/UI Mobile Menu Game/Animation/UI/Button.controller`
5. افتح Unity وخله يكمّل Compile.
6. افتح المشهد الصحيح:
   `Assets/Scenes/HomeScene.unity`
7. من الأعلى افتح:
   `Tools > HEX Home Menu > Menu Tool`
8. اضغط:
   `Install / Refresh On Current Scene`

## ملاحظة مهمة عن Mail / Settings
في مشروعك الحالي، أعلى المنيو ما فيه عناصر منفصلة حقيقية للميل والإعدادات داخل `TopMenu` مثل باقي العناصر.
عشان كذا التول صار **ينشئ Overlay Icons تلقائيًا** إذا ما لقاها، وبكذا تقدر:
- تغيّر صورتها
- تغيّر مكانها
- وتتعامل معها من Layout Tool مثل أي عنصر ثاني

## كيف تستخدم التحريك
- من نافذة التول، انزل لقسم **Layout Tool**.
- اضغط أول مرة:
  `Capture Current Scene Layout`
- اختر العنصر من **Selected Element**.
- إذا اخترت:
  - `TopSettings`
  - `TopMail`
  فالمفروض الحين تلقى `Scene Target` موجود، مو `None`.
- عدل مكانه بالأسهم أو بالقيم.
- اضغط:
  `Apply Selected To Scene`

## كيف تستخدم تبديل الصور
- من قسم **Art Profile** بدّل الـ sprites.
- النسخة هذه أيضًا تعبّي الأصول الناقصة الافتراضية من مجلد `Assets/HEXHomeMenuTool/Art` إذا كانت الخانات فاضية.

## ملاحظات
- إذا كانت خلفية الـ Top Bar عندك مرسوم فيها Mail / Settings داخل نفس الصورة، وبعدها استخدمت Overlay Icons الجديدة، قد تحتاج تبدل الخلفية بصورة أنظف بدون هذه الأيقونات حتى ما يصير تكرار.
- تحذير `Bangers SDF` الأصفر ليس من الأداة؛ هو من الخط نفسه إذا كان النص يحتوي أحرف غير مدعومة.
