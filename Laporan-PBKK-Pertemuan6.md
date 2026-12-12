# Pertemuan 6: Menghubungkan Aplikasi WPF ke SQL Server dengan ADO.NET dan Repository Pattern

| Keterangan | Isi |
|---|---|
| Nama | Malvin Jonathan |
| NRP | 5025241238 |
| Mata Kuliah | Pemrograman Berbasis Kerangka Kerja |
| Topik | SQL Server dan .NET Desktop Application |
| Teknologi | C#, .NET 10, WPF, ADO.NET, Microsoft.Data.SqlClient, SQL Server Express |

## Tujuan Praktikum

Mengubah aplikasi Student Registration agar menyimpan data secara permanen pada SQL Server, bukan lagi pada koleksi di memori. Akses basis data dilakukan menggunakan ADO.NET dengan kueri berparameter dan dibungkus dalam Repository Pattern sehingga perintah SQL tidak tersebar di lapisan antarmuka.

## Dasar Teori

### ADO.NET

ADO.NET menyediakan akses basis data tingkat rendah melalui tiga objek utama. `SqlConnection` mengelola sambungan, `SqlCommand` membawa perintah SQL beserta parameternya, dan `SqlDataReader` membaca hasil kueri secara maju satu arah. Ketiganya mengimplementasikan `IDisposable`, sehingga penulisan dengan `using` memastikan sambungan dikembalikan ke connection pool meskipun terjadi kesalahan.

### Kueri Berparameter

Penggabungan nilai masukan langsung ke dalam untaian SQL membuka celah SQL injection. Kueri berparameter mengirim perintah dan nilai sebagai dua bagian terpisah, sehingga nilai masukan tidak pernah ditafsirkan sebagai perintah.

```csharp
perintah.Parameters.AddWithValue("@NIM", mahasiswa.Nim);
```

### Repository Pattern

Repository menempatkan seluruh akses basis data untuk satu entitas pada satu kelas. Lapisan antarmuka memanggil metode seperti `GetAll` atau `Add` tanpa mengetahui bentuk perintah SQL di baliknya. Keuntungannya terlihat ketika skema berubah, karena perubahan cukup dilakukan di satu berkas.

## Langkah Pengerjaan

1. Memasang SQL Server Express beserta SQL Server Management Studio.
2. Menjalankan berkas `script.sql` untuk membuat basis data `StudentRegistrationDB` beserta tabel `Programs` dan `Students`.
3. Menambahkan paket `Microsoft.Data.SqlClient` melalui perintah `dotnet add package Microsoft.Data.SqlClient`.
4. Menuliskan untaian sambungan pada kelas `Data/Database.cs`.
5. Membuat kelas model `Program` dan `Student` yang mencerminkan kolom tabel.
6. Menyusun `StudentRepository` berisi metode `GetPrograms`, `GetAll`, `NimSudahAda`, `Add`, dan `Delete`.
7. Mengubah `MainWindow` agar memuat program studi dan data mahasiswa pada event `Loaded`.
8. Menguji operasi simpan, muat ulang, dan hapus.

## Struktur Proyek

```
StudentRegistration/
├── Data/
│   └── Database.cs
├── Models/
│   ├── Program.cs
│   └── Student.cs
├── Repositories/
│   └── StudentRepository.cs
├── App.xaml
├── App.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── script.sql
└── StudentRegistration.csproj
```

## Rancangan Basis Data

Tabel `Programs` menyimpan daftar program studi dan tabel `Students` menyimpan data mahasiswa. Keduanya dihubungkan melalui kunci asing `FK_Students_Programs` sehingga program studi tidak lagi ditulis sebagai teks bebas pada baris mahasiswa.

```sql
CREATE TABLE dbo.Programs
(
    ProgramId   INT IDENTITY(1,1) NOT NULL,
    ProgramCode VARCHAR(10)       NOT NULL,
    ProgramName NVARCHAR(100)     NOT NULL,
    IsActive    BIT               NOT NULL CONSTRAINT DF_Programs_IsActive DEFAULT (1),
    CONSTRAINT PK_Programs PRIMARY KEY (ProgramId),
    CONSTRAINT UQ_Programs_Code UNIQUE (ProgramCode)
);

CREATE TABLE dbo.Students
(
    StudentId INT IDENTITY(1,1) NOT NULL,
    NIM       VARCHAR(12)       NOT NULL,
    Name      NVARCHAR(100)     NOT NULL,
    ProgramId INT               NOT NULL,
    Gender    NVARCHAR(10)      NOT NULL,
    CreatedAt DATETIME2         NOT NULL CONSTRAINT DF_Students_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt DATETIME2         NULL,
    CONSTRAINT PK_Students PRIMARY KEY (StudentId),
    CONSTRAINT UQ_Students_NIM UNIQUE (NIM),
    CONSTRAINT CK_Students_Gender CHECK (Gender IN (N'Laki-laki', N'Perempuan')),
    CONSTRAINT FK_Students_Programs FOREIGN KEY (ProgramId)
        REFERENCES dbo.Programs (ProgramId)
);
```

Terdapat tiga lapis perlindungan data pada skema di atas.

| Batasan | Tujuan |
|---|---|
| `UQ_Students_NIM` | Mencegah satu NIM tersimpan dua kali meskipun pemeriksaan di aplikasi terlewat |
| `CK_Students_Gender` | Membatasi nilai jenis kelamin hanya pada dua pilihan yang sah |
| `FK_Students_Programs` | Memastikan setiap mahasiswa menunjuk program studi yang benar-benar ada |

## Penjelasan Kode

### Membaca Daftar Program Studi

```csharp
public List<Program> GetPrograms()
{
    var hasil = new List<Program>();

    const string sql = @"SELECT ProgramId, ProgramCode, ProgramName
                         FROM dbo.Programs
                         WHERE IsActive = 1
                         ORDER BY ProgramName";

    using var koneksi = new SqlConnection(Database.ConnectionString);
    using var perintah = new SqlCommand(sql, koneksi);

    koneksi.Open();
    using var pembaca = perintah.ExecuteReader();

    while (pembaca.Read())
    {
        hasil.Add(new Program
        {
            ProgramId = pembaca.GetInt32(0),
            ProgramCode = pembaca.GetString(1),
            ProgramName = pembaca.GetString(2)
        });
    }

    return hasil;
}
```

### Menyimpan Data dan Mengambil Kunci Primer

Klausa `OUTPUT INSERTED.StudentId` mengembalikan nilai identitas yang baru dibuat dalam satu perjalanan ke server. Pendekatan ini lebih aman dibandingkan memanggil `SCOPE_IDENTITY()` pada perintah terpisah.

```csharp
public int Add(Student mahasiswa)
{
    const string sql = @"INSERT INTO dbo.Students (NIM, Name, ProgramId, Gender)
                         OUTPUT INSERTED.StudentId
                         VALUES (@NIM, @Name, @ProgramId, @Gender)";

    using var koneksi = new SqlConnection(Database.ConnectionString);
    using var perintah = new SqlCommand(sql, koneksi);

    perintah.Parameters.AddWithValue("@NIM", mahasiswa.Nim);
    perintah.Parameters.AddWithValue("@Name", mahasiswa.Name);
    perintah.Parameters.AddWithValue("@ProgramId", mahasiswa.ProgramId);
    perintah.Parameters.AddWithValue("@Gender", mahasiswa.Gender);

    koneksi.Open();

    return (int)perintah.ExecuteScalar();
}
```

### Menggabungkan Dua Tabel

```csharp
const string sql = @"SELECT s.StudentId, s.NIM, s.Name, s.ProgramId, p.ProgramName, s.Gender
                     FROM dbo.Students AS s
                     INNER JOIN dbo.Programs AS p ON p.ProgramId = s.ProgramId
                     ORDER BY s.StudentId DESC";
```

Nama program studi diambil melalui `INNER JOIN` sehingga tabel mahasiswa cukup menyimpan kunci asing.

### Menghubungkan ComboBox ke Objek

```xml
<ComboBox x:Name="CmbProdi" Style="{StaticResource SelectStyle}"
          DisplayMemberPath="ProgramName" SelectedValuePath="ProgramId"/>
```

`DisplayMemberPath` menentukan properti yang ditampilkan kepada pengguna, sedangkan `SelectedValuePath` menentukan properti yang dibaca program. Dengan demikian pengguna melihat nama program studi sementara aplikasi memperoleh nilai `ProgramId` yang siap dikirim sebagai parameter.

### Penanganan Kesalahan Basis Data

```csharp
catch (SqlException ex)
{
    LaporGagal("Gagal menyimpan data", ex);
}
```

Kesalahan sambungan ditampilkan pada panel status di bagian bawah jendela, sehingga aplikasi tidak tertutup paksa ketika layanan SQL Server sedang tidak berjalan.

## Skenario Pengujian

| No | Skenario | Hasil yang Diharapkan |
|---|---|---|
| 1 | Membuka aplikasi | ComboBox terisi empat program studi dan daftar menampilkan data hasil seed |
| 2 | Menyimpan data baru | Panel status menampilkan StudentId yang baru dibuat dan daftar diperbarui |
| 3 | Menyimpan NIM yang sudah ada | Pesan NIM sudah terdaftar muncul tanpa mengirim perintah INSERT |
| 4 | Menutup lalu membuka kembali aplikasi | Data tetap tersedia karena tersimpan pada basis data |
| 5 | Menghapus data terpilih | Baris hilang dari tabel dan dari daftar |
| 6 | Menjalankan aplikasi ketika layanan SQL Server mati | Panel status menampilkan pesan kesalahan dan aplikasi tetap berjalan |

## Dokumentasi Hasil

1. Hasil eksekusi `script.sql` pada SQL Server Management Studio.
2. Tampilan aplikasi setelah memuat data dari basis data.
3. Proses penyimpanan data baru beserta pesan status.
4. Pesan penolakan ketika NIM ganda dimasukkan.
5. Isi tabel `Students` pada SSMS setelah penyimpanan.
6. Dialog konfirmasi dan hasil setelah penghapusan.

## Kendala dan Penyelesaian

| Kendala | Penyelesaian |
|---|---|
| Sambungan gagal dengan pesan sertifikat tidak dipercaya | Menambahkan `TrustServerCertificate=True` pada untaian sambungan karena instansi lokal memakai sertifikat yang diterbitkan sendiri |
| Nama instansi tidak ditemukan | Menyesuaikan `Server=.\SQLEXPRESS` dengan nama instansi yang terpasang dan memastikan layanan SQL Server Browser berjalan |
| Nilai `ProgramId` terbaca kosong | Menambahkan `SelectedValuePath` pada ComboBox karena tanpa properti tersebut `SelectedValue` mengembalikan objek, bukan kunci primer |

## Kesimpulan

Pemindahan penyimpanan dari memori ke SQL Server mengubah sifat aplikasi dari alat bantu sementara menjadi sistem yang datanya bertahan antarsesi. Repository Pattern menjaga seluruh perintah SQL pada satu berkas sehingga lapisan antarmuka tetap bersih. Penerapan batasan unik, batasan periksa, dan kunci asing pada tingkat basis data memberi lapisan perlindungan terakhir yang tetap bekerja walaupun validasi pada aplikasi terlewat.
