# Pertemuan 6: Student Registration App

Malvin Jonathan, 5025241238, Pemrograman Berbasis Kerangka Kerja.

## Teknologi

- C# dengan .NET 10
- Windows Presentation Foundation (XAML dan code behind)
- ADO.NET melalui Microsoft.Data.SqlClient
- SQL Server Express

## Cara Menjalankan

```bash
cd StudentRegistration
dotnet restore
dotnet run
```

## Persiapan Basis Data

1. Jalankan `script.sql` pada SQL Server Management Studio untuk membuat basis data
   `StudentRegistrationDB` beserta tabel `Programs` dan `Students`.
2. Sesuaikan untaian sambungan pada `Data/Database.cs` dengan nama instansi SQL Server
   yang terpasang pada komputer.

```csharp
public const string ConnectionString =
    @"Server=.\SQLEXPRESS;Database=StudentRegistrationDB;Trusted_Connection=True;TrustServerCertificate=True;";
```

## Catatan

`UseAppHost` disetel `false` pada berkas proyek agar berkas keluaran tidak diblokir oleh
Smart App Control pada Windows 11. Aplikasi dijalankan melalui `dotnet run`.
