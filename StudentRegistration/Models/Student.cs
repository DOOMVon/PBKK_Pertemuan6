namespace StudentRegistration.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        public string Nim { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public int ProgramId { get; set; }

        public string ProgramName { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public string DisplayText => $"{Nim} - {Name}";

        public string DisplayDetail => $"{ProgramName} ({Gender})";
    }
}
