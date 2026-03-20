# HEX Battle UI Anchored Pack (v3)

هذه الحزمة مبنية **فوق المشروع الحالي** بشكل additive runtime، بدون تعديل مسار الأنظمة الأساسية:
- My Team / My Hero
- Hero deploy / charge / cast
- Hero command layer للاعب والـ AI

## ماذا تضيف
- MainBase HP bars دائمة
- Unit / Hero HP bars تظهر عند الضرر ثم تختفي
- Barracks HP bars تظهر عند الضرر ثم تختفي
- GoldMine HP bars تظهر عند الضرر ثم تختفي
- Damage popups
- Player info panels أعلى اليسار/اليمين
- تحسين HeroButton_Right الحالي وقت التشغيل
- نظام Anchors بصري قابل للتعديل لأي Prefab جديد

## التركيب
1. فك الضغط.
2. انسخ مجلد `Assets` إلى جذر مشروعك.
3. وافق على الاستبدال إذا كان عندك نسخة أقدم من نفس الحزمة.
4. افتح Unity وانتظر الـ compile.
5. افتح `BattleScene` واضغط Play.

## كيف تضبط مكان البارات بصريًا
### خيار سريع
إذا كان المكان الافتراضي مناسب، لا تحتاج تسوي شيء.

### خيار يدوي بصري
1. اختر المبنى أو الجندي أو الهيرو في الـ Scene أو Prefab Mode.
2. من القائمة العلوية:
   `Tools > HEX Battle UI > Add Or Refresh Anchors On Selection`
3. سيتولد Childين:
   - `HPAnchor`
   - `PopupAnchor`
4. حرّكهم بعينك بالمشهد.
5. شغّل اللعبة.

## دعم أي Prefab جديد مستقبلًا
أي Prefab جديد عليه:
- `CombatHealth`
- ويفضل `BattleUIAnchor` أو Child باسم `HPAnchor` و `PopupAnchor`

سيشتغل عليه النظام تلقائيًا.

## تعديل الأسماء واللفلات
حرر الملف:
`Assets/HEXBattleUIAnchored/Resources/BattleUI/player_profiles.json`

## ملاحظات مهمة
- GoldMine صار مدعوم فقط إذا عليه `CombatHealth` (وفي مرجعك الحالي هذا حاصل داخل `Tile.cs`).
- الحزمة لا تستبدل Hero system الحالي، فقط تجمّل الزر الموجود وتضيف UI فوقه.
