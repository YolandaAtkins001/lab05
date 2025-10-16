using System.ComponentModel.DataAnnotations.Schema;

namespace lab05_DAL.data2
{
    // UI-friendly aliases for EF Student entity to avoid a separate view model class.
    public partial class Student
    {
        [NotMapped]
        public string MSSV
        {
            get => StudentID;
            set => StudentID = value;
        }

        [NotMapped]
        public string HoTen
        {
            get => FullName;
            set => FullName = value;
        }

        // Read-only text for displaying Faculty name in UI
        [NotMapped]
        public string Khoa => Faculty != null ? Faculty.FacultyName : null;

        [NotMapped]
        public double DiemTrungBinh
        {
            get => AverageScore;
            set => AverageScore = value;
        }

        // Empty string means not registered yet
        [NotMapped]
        public string ChuyenNganh => Major != null ? Major.Name : string.Empty;

        [NotMapped]
        public string AvatarPath
        {
            get => Avatar;
            set => Avatar = value;
        }
    }
}
