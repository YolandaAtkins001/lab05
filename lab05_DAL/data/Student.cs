namespace lab05_DAL.data
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity;
    using System.Data.Entity.Spatial;
    using System.Linq;

    [Table("Student")]
    public partial class Student
    {
        [StringLength(10)]
        public string StudentID { get; set; }

        [Required]
        [StringLength(255)]
        public string FullName { get; set; }

        public double AverageScore { get; set; }

        public int? FacultyID { get; set; }

        public int? MajorID { get; set; }

        [StringLength(255)]
        public string Avatar { get; set; }

        public virtual Faculty Faculty { get; set; }

        public virtual Major Major { get; set; }

        public static List<Student> GetAllHasNoMajorByFaculty(int facultyId)
        {
            using (var db = new Model1())
            {
                var query = db.Students.Where(s => s.MajorID == null);
                if (facultyId > 0)
                {
                    query = query.Where(s => s.FacultyID == facultyId);
                }
                return query.Include(s => s.Faculty).Include(s => s.Major).ToList();
            }
        }
    }
}
