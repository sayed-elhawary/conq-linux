إصلاحات Linux / MySQL التي تم تطبيقها على نسخة السورس المرفقة

1) توحيد أسماء الجداول في استدعاءات MySQL إلى lowercase طبقاً لأسماء CREATE TABLE الموجودة في cq.sql: auction, unions, vip, way2heroes, warprizes, activeness, inner, jianghu, furniture, clans, arena.
2) تعديل استعلامات VIP لتستخدم PlayerID وPlayerName، وهما العمودان الموجودان فعلياً في جدول vip داخل cq.sql، بدلاً من EntityID وEntityName.
3) تعديل مسارات ScriptEngine لاستخدام Path.Combine وإنشاء مجلدات scripts/cmpl وscripts/references عند غيابها، وتجاوز التجميع إذا لم توجد ملفات NPC scripts.
4) حماية Console.Title وConsole.Clear من IOException وInvalidOperationException في بيئة Wine/headless.
5) إصلاح 46 مسار Compile في ملف csproj كانت مكتوبة بترميز %28 و%29 بدل الأقواس الحقيقية، وضبط مرجع protobuf-net ليشير إلى DLL داخل bin/Debug وإزالة مراجع Content/None لملفات Mr.khled.exe غير الموجودة.

مهم جداً:
- لم يتم تعديل أو استبدال cq.sql ولم يتم إنشاء أو حذف أي جدول أو بيانات.
- ملف cq.sql الموجود في الأرشيف هو مصدر schema فقط؛ لم يتم اختباره على قاعدة البيانات الحية sayed.
- الجداول التي ظهرت في بعض ملفات السورس ولا تظهر في cq.sql تشمل flags وbanned؛ لم أنشئها تلقائياً لأن تعريفها الكامل وبياناتها غير موجودة في هذا الـ dump. جدول storage يظهر في ملف قديم غير مدرج ضمن Compile في csproj. لم أضف أي جدول بالتخمين.
- سجل الاستثناءات داخل bin/Debug/database/exceptions يحتوي أخطاء تاريخية من نسخ/تواريخ مختلفة، وليس دليلاً أن كل تلك الأخطاء موجودة في النسخة الحالية.
- لا أستطيع تأكيد نجاح البناء أو تشغيل اللعبة من هنا: بيئة الفحص لا تحتوي MSBuild/xbuild/Mono، كما لا توجد قاعدة MySQL الحية ولا عميل اللعبة لاختبار الاتصال. تم استبعاد KhaledMohamed.exe وملفات PDB القديمة وobj من الحزمة حتى لا تستخدم نسخة تنفيذية قديمة؛ يجب إعادة بناء المشروع لإنتاج EXE جديد.

قبل النشر: خذ backup من قاعدة sayed، ثم ابنِ المشروع على بيئة Windows/Mono المطابقة لمكتباته، وبعدها اختبر التشغيل على نسخة من قاعدة البيانات. لا تستورد cq.sql مباشرة فوق قاعدة sayed.
