using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using lab05_DAL.data2;
using DataContext = lab05_DAL.data2.Model1;

namespace lab05_BUS
{
    public class FaculltyService
    {
        public List<Faculty> GetAll()
        {
            using (var db = new DataContext())
            {
                return db.Faculties.ToList();
            }
        }
    }
}
