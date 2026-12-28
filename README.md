# MPDV - DevExpress WinForms

A C# desktop point-of-sale application built with DevExpress WinForms 17.1. This repository is a separate experiment and does not modify the existing WPF project.

## Development target

- Visual Studio 2015-compatible project format
- .NET Framework 4.6.2
- DevExpress WinForms 17.1
- C#

## Current interface

- DevExpress XtraForm login and main window.
- DevExpress AccordionControl navigation.
- DevExpress PanelControl page host; pages remain inside the main window.
- DevExpress GridControl / GridView for tabular data.
- DevExpress editors and buttons.
- Central ThemeService and a theme selector in the main window.
- Each form/page has a separate Designer file.

The application does not mix standard Windows Forms visual controls into its user interface. The base UserControl type is used only as a host for embedded pages.

## Open the project

1. Install the .NET Framework 4.6.2 Developer Pack.
2. Install DevExpress 17.1 WinForms components, including XtraBars.
3. Open MPDV.sln in Visual Studio 2015 or a compatible newer version.
4. Resolve the DevExpress assembly references from the local DevExpress installation.
5. Build and run.

DevExpress assemblies are not included in this repository. The project has not been compiled in this environment because the licensed/local DevExpress 17.1 assemblies are unavailable here.

## Demo login

- User: `admin`
- Password: `admin123`

This is temporary demonstration authentication. Database authentication and real user permissions are not implemented yet. Product, category, and sales rows are also demonstration data.

## Structure

```text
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

## Next implementation stages

1. Refine page layouts against the supplied UI reference.
2. Add product/category forms and barcode search.
3. Connect the legacy business workflow to a clean service/data layer.
4. Add database persistence, stock movements, customers, suppliers, purchases, and payments.
