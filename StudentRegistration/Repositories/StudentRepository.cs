using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using StudentRegistration.Data;
using StudentRegistration.Models;

namespace StudentRegistration.Repositories
{
    public class StudentRepository
    {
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

        public List<Student> GetAll()
        {
            var hasil = new List<Student>();

            const string sql = @"SELECT s.StudentId, s.NIM, s.Name, s.ProgramId, p.ProgramName, s.Gender
                                 FROM dbo.Students AS s
                                 INNER JOIN dbo.Programs AS p ON p.ProgramId = s.ProgramId
                                 ORDER BY s.StudentId DESC";

            using var koneksi = new SqlConnection(Database.ConnectionString);
            using var perintah = new SqlCommand(sql, koneksi);

            koneksi.Open();
            using var pembaca = perintah.ExecuteReader();

            while (pembaca.Read())
            {
                hasil.Add(new Student
                {
                    StudentId = pembaca.GetInt32(0),
                    Nim = pembaca.GetString(1),
                    Name = pembaca.GetString(2),
                    ProgramId = pembaca.GetInt32(3),
                    ProgramName = pembaca.GetString(4),
                    Gender = pembaca.GetString(5)
                });
            }

            return hasil;
        }

        public bool NimSudahAda(string nim)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.Students WHERE NIM = @NIM";

            using var koneksi = new SqlConnection(Database.ConnectionString);
            using var perintah = new SqlCommand(sql, koneksi);
            perintah.Parameters.AddWithValue("@NIM", nim);

            koneksi.Open();

            return (int)perintah.ExecuteScalar() > 0;
        }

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

        public bool Delete(int studentId)
        {
            const string sql = "DELETE FROM dbo.Students WHERE StudentId = @StudentId";

            using var koneksi = new SqlConnection(Database.ConnectionString);
            using var perintah = new SqlCommand(sql, koneksi);
            perintah.Parameters.AddWithValue("@StudentId", studentId);

            koneksi.Open();

            return perintah.ExecuteNonQuery() == 1;
        }
    }
}
