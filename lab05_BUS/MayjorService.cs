using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab05_DAL.data2;

namespace lab05_BUS
{
    public class MayjorService
    {
        public List<Major> GetByFacultyId(int facultyId)
        {
            using (var db = new Model1())
            {
                return db.Majors.Where(m => m.FacultyID == facultyId).ToList();
            }
        }
    }
}
