using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using lab05_DAL.data2;

namespace lab05_BUS
{
    public class StudentService
    {
        // Lấy tất cả sinh viên (bao gồm Khoa và Chuyên ngành)
        public List<Student> GetAll()
        {
            using (var db = new Model1())
            {
                return db.Students
                         .Include(s => s.Faculty)
                         .Include(s => s.Major)
                         .ToList();
            }
        }

        // Trả về danh sách sinh viên chưa đăng ký chuyên ngành theo khoa
        public List<Student> GetAllHasNoMajorByFaculty(int facultyId)
        {
            using (var db = new Model1())
            {
                var query = db.Students.Where(s => s.MajorID == null);
                if (facultyId > 0)
                {
                    query = query.Where(s => s.FacultyID == facultyId);
                }
                return query.Include(s => s.Faculty)
                            .Include(s => s.Major)
                            .ToList();
            }
        }

        // Tạo mới hoặc cập nhật sinh viên theo MSSV
        public void AddOrUpdate(Student input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.StudentID))
                throw new ArgumentException("Invalid student");

            using (var db = new Model1())
            {
                var existing = db.Students.SingleOrDefault(s => s.StudentID == input.StudentID);
                if (existing == null)
                {
                    db.Students.Add(new Student
                    {
                        StudentID = input.StudentID,
                        FullName = input.FullName,
                        AverageScore = input.AverageScore,
                        FacultyID = input.FacultyID,
                        MajorID = input.MajorID,
                        Avatar = input.Avatar
                    });
                }
                else
                {
                    existing.FullName = input.FullName;
                    existing.AverageScore = input.AverageScore;
                    existing.FacultyID = input.FacultyID;
                    existing.MajorID = input.MajorID;
                    existing.Avatar = input.Avatar;
                }
                db.SaveChanges();
            }
        }

        // Xóa sinh viên theo MSSV
        public void DeleteById(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId)) return;

            using (var db = new Model1())
            {
                var entity = db.Students.SingleOrDefault(s => s.StudentID == studentId);
                if (entity != null)
                {
                    db.Students.Remove(entity);
                    db.SaveChanges();
                }
            }
        }

        // Đăng ký chuyên ngành cho danh sách sinh viên - phiên bản có FacultyID để phù hợp khóa chính kép của Major
        public void RegisterMajor(List<string> studentIds, int facultyId, int majorId)
        {
            if (studentIds == null || studentIds.Count == 0)
                throw new ArgumentException("No students provided");

            using (var db = new Model1())
            {
                var major = db.Majors.SingleOrDefault(m => m.FacultyID == facultyId && m.MajorID == majorId);
                if (major == null)
                    throw new InvalidOperationException("Major not found");

                var students = db.Students.Where(s => studentIds.Contains(s.StudentID)).ToList();
                foreach (var s in students)
                {
                    // Chỉ gán nếu sinh viên cùng khoa với chuyên ngành được chọn
                    if (s.FacultyID == major.FacultyID)
                    {
                        s.MajorID = majorId;
                    }
                }
                db.SaveChanges();
            }
        }

        // Phiên bản cũ: tìm theo MajorID đơn, có thể mơ hồ nếu MajorID không duy nhất giữa các khoa
        public void RegisterMajor(List<string> studentIds, int majorId)
        {
            if (studentIds == null || studentIds.Count == 0)
                throw new ArgumentException("No students provided");

            using (var db = new Model1())
            {
                var major = db.Majors.SingleOrDefault(m => m.MajorID == majorId);
                if (major == null)
                    throw new InvalidOperationException("Major not found");

                var students = db.Students.Where(s => studentIds.Contains(s.StudentID)).ToList();
                foreach (var s in students)
                {
                    if (s.FacultyID == major.FacultyID)
                    {
                        s.MajorID = majorId;
                    }
                }
                db.SaveChanges();
            }
        }
    }
}
