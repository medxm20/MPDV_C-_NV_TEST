# MPDV — DevExpress WinForms

إعادة تأسيس واجهة نظام إدارة المتجر ونقاط البيع باستخدام DevExpress WinForms 17.1.

## بيئة التطوير المستهدفة

- Visual Studio 2015.
- .NET Framework 4.6.2.
- C# 6.
- DevExpress WinForms 17.1.

## قاعدة بناء الواجهة

- النوافذ الرئيسية ترث من `XtraForm`.
- الصفحات المضمنة ترث من `XtraUserControl`.
- عناصر التحرير والأزرار والحاويات من `DevExpress.XtraEditors`.
- التنقل من `DevExpress.XtraBars.Navigation.AccordionControl`.
- الجداول من `DevExpress.XtraGrid.GridControl` و`GridView`.
- لا تُستخدم عناصر العرض القياسية مثل Button أو TextBox أو Panel أو DataGridView في تصميم الواجهة.
- استخدام أنواع .NET Framework مثل `DockStyle` و`RightToLeft` و`Application` يقتصر على خصائص الاستضافة والتشغيل، وليس كعناصر واجهة مرئية.
- كل صفحة لها ملف Designer مستقل وملف Code-behind منفصل.
- الصفحات تعرض داخل الحاوية المركزية في MainForm ولا تفتح نوافذ مستقلة عند التنقل.
- المظهر مركزي من خلال ThemeService ويجب عدم تثبيت ألوان الخلفية والنص داخل الصفحات.

## الصفحات الموجودة في إعادة التأسيس الحالية

1. تسجيل الدخول.
2. النافذة الرئيسية والتنقل والثيمات.
3. نقطة البيع.
4. المنتجات.
5. المجموعات والتصنيفات.

البيانات الموجودة حالياً تجريبية فقط. لم يتم ربط قاعدة البيانات أو تفعيل عمليات الحفظ الفعلية بعد.

## فتح المشروع

1. تثبيت .NET Framework 4.6.2 Developer Pack.
2. تثبيت DevExpress WinForms 17.1 مع XtraEditors وXtraBars وXtraGrid.
3. فتح `MPDV.sln` في Visual Studio 2015.
4. التأكد من حل مراجع DevExpress من التثبيت المحلي.
5. بناء المشروع وتشغيله.

لا تتوفر ملفات DevExpress المرخصة في بيئة التحرير الحالية؛ لذلك لم أتمكن من إجراء Build فعلي هنا. يجب التحقق من البناء على جهازك بعد حل المراجع.

## بيانات الدخول التجريبية

- المستخدم: `admin`
- كلمة المرور: `admin123`

هذه بيانات اختبار مؤقتة وليست نظام مصادقة إنتاجياً.

## تنظيم المشروع

```
MPDV/
├── Forms/
│   ├── LoginForm.cs
│   ├── LoginForm.Designer.cs
│   ├── MainForm.cs
│   └── MainForm.Designer.cs
├── Pages/
│   ├── Sales/
│   ├── Products/
│   └── Categories/
├── Services/
│   └── ThemeService.cs
├── Properties/
└── Program.cs
```

## المرحلة التالية

استكمال بقية صفحات البرنامج بنفس قاعدة DevExpress، ثم إنشاء طبقة الخدمات والبيانات وربط المبيعات والمشتريات والمخزون والعملاء والموردين وقاعدة البيانات.