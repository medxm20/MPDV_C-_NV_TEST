# MPDV - WinForms Prototype

A clean C# Windows Forms prototype using DevExpress 17.1. This is a separate experiment from the existing WPF project.

## Development target

- C# Windows Forms
- .NET Framework 4.6.2
- DevExpress 17.1
- Visual Studio 2015-compatible solution/project format

## Included in this first UI prototype

- Login form
- Main window with a fixed navigation sidebar and an embedded page host
- Point of Sale page
- Products catalogue page
- Groups and categories page

All page views are implemented as `UserControl` instances and are displayed inside the central panel of `MainForm`. The form layout is separated into `*.Designer.cs` files so controls can be edited through the Windows Forms Designer.

## Open the project

1. Install the .NET Framework 4.6.2 Developer Pack.
2. Install DevExpress 17.1 WinForms components.
3. Open `MPDV.sln` in Visual Studio.
4. Restore/resolve the DevExpress 17.1 references from your local DevExpress installation.
5. Build and run the solution.

The project references the DevExpress 17.1 assemblies by their assembly names. They are not included in this repository and must be installed on the development machine.

## Demo login

- User: `admin`
- Password: `admin123`

The login and page data are currently demonstration-only. Database authentication, persistent products/categories, barcode search, and payment processing will be implemented after the visual design is reviewed.

## Project structure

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
├── Properties/
└── Program.cs
```
