using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;
using StudentRegistration.Models;
using StudentRegistration.Repositories;

namespace StudentRegistration
{
    public partial class MainWindow : Window
    {
        private readonly StudentRepository _repository = new();
        private readonly ObservableCollection<Student> _daftar = new();

        public MainWindow()
        {
            InitializeComponent();
            LstMahasiswa.ItemsSource = _daftar;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MuatProgramStudi();
            MuatMahasiswa();
            TxtNim.Focus();
        }

        private void MuatProgramStudi()
        {
            try
            {
                CmbProdi.ItemsSource = _repository.GetPrograms();
            }
            catch (SqlException ex)
            {
                LaporGagal("Gagal memuat program studi", ex);
            }
        }

        private void MuatMahasiswa()
        {
            try
            {
                _daftar.Clear();

                foreach (var mahasiswa in _repository.GetAll())
                {
                    _daftar.Add(mahasiswa);
                }

                TxtJumlah.Text = $"{_daftar.Count} data pada tabel Students";
                TxtStatus.Text = "Data berhasil dimuat dari SQL Server.";
            }
            catch (SqlException ex)
            {
                LaporGagal("Gagal memuat data mahasiswa", ex);
            }
        }

        private void BtnSimpan_Click(object sender, RoutedEventArgs e)
        {
            BersihkanPesan();

            var nim = TxtNim.Text.Trim();
            var nama = TxtNama.Text.Trim();
            var programId = CmbProdi.SelectedValue as int?;
            var gender = RbLaki.IsChecked == true ? "Laki-laki"
                       : RbPerempuan.IsChecked == true ? "Perempuan"
                       : string.Empty;

            if (nim.Length == 0)
            {
                Tolak(ErrNim, "NIM wajib diisi.", TxtNim);
                return;
            }

            foreach (var karakter in nim)
            {
                if (!char.IsDigit(karakter))
                {
                    Tolak(ErrNim, "NIM hanya boleh berisi angka.", TxtNim);
                    return;
                }
            }

            if (nama.Length < 3)
            {
                Tolak(ErrNama, "Nama minimal 3 karakter.", TxtNama);
                return;
            }

            if (programId is null)
            {
                Tolak(ErrProdi, "Program studi belum dipilih.", CmbProdi);
                return;
            }

            if (gender.Length == 0)
            {
                Tolak(ErrGender, "Jenis kelamin belum dipilih.", RbLaki);
                return;
            }

            try
            {
                if (_repository.NimSudahAda(nim))
                {
                    Tolak(ErrNim, $"NIM {nim} sudah terdaftar pada database.", TxtNim);
                    return;
                }

                var id = _repository.Add(new Student
                {
                    Nim = nim,
                    Name = nama,
                    ProgramId = programId.Value,
                    Gender = gender
                });

                ResetForm();
                MuatMahasiswa();

                TxtStatus.Text = $"Data {nama} tersimpan dengan StudentId {id}.";
            }
            catch (SqlException ex)
            {
                LaporGagal("Gagal menyimpan data", ex);
            }
        }

        private void BtnHapus_Click(object sender, RoutedEventArgs e)
        {
            if (LstMahasiswa.SelectedItem is not Student terpilih)
            {
                return;
            }

            var jawaban = MessageBox.Show(
                $"Hapus data {terpilih.Name} ({terpilih.Nim}) dari database?",
                "Konfirmasi Hapus",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (jawaban != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                if (_repository.Delete(terpilih.StudentId))
                {
                    MuatMahasiswa();
                    TxtStatus.Text = $"Data {terpilih.Name} telah dihapus.";
                }
                else
                {
                    TxtStatus.Text = "Data tidak ditemukan, kemungkinan sudah dihapus.";
                }
            }
            catch (SqlException ex)
            {
                LaporGagal("Gagal menghapus data", ex);
            }
        }

        private void BtnMuat_Click(object sender, RoutedEventArgs e)
        {
            MuatMahasiswa();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            BersihkanPesan();
            ResetForm();
        }

        private void LstMahasiswa_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BtnHapus.IsEnabled = LstMahasiswa.SelectedItem is Student;
        }

        private void Tolak(TextBlock target, string pesan, Control fokus)
        {
            target.Text = pesan;
            target.Visibility = Visibility.Visible;
            fokus.Focus();
        }

        private void BersihkanPesan()
        {
            ErrNim.Visibility = Visibility.Collapsed;
            ErrNama.Visibility = Visibility.Collapsed;
            ErrProdi.Visibility = Visibility.Collapsed;
            ErrGender.Visibility = Visibility.Collapsed;
        }

        private void ResetForm()
        {
            TxtNim.Clear();
            TxtNama.Clear();
            CmbProdi.SelectedIndex = -1;
            RbLaki.IsChecked = false;
            RbPerempuan.IsChecked = false;
            TxtNim.Focus();
        }

        private void LaporGagal(string konteks, Exception ex)
        {
            TxtStatus.Text = $"{konteks}. {ex.Message}";
            TxtJumlah.Text = "Data tidak tersedia";
        }
    }
}