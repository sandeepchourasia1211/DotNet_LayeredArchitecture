using BOL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class DepartmentDb : IDepartmentDb
    {
        OrganizationDbContext db;
        public DepartmentDb()
        {
            db = new OrganizationDbContext();
        }
        public void Create(Department D)
        {
            db.Departments.Add(D);
            db.SaveChanges();
        }
        public void Delete(int did)
        {
            Department? D = db.Departments.Find(did);
            if (D != null)
            {
                db.Departments.Remove(D);
                db.SaveChanges();
            }
        }

        public IEnumerable<Department> GetAll()
        {
            var depts = db.Departments.ToList();
            return depts;
        }

        public void Update(Department D, int id)
        {
            throw new NotImplementedException();
        }

        public Department GetByDid(int did)
        {
            Department? D = db.Departments.Find(did);
            return D;
        }

    }
}
