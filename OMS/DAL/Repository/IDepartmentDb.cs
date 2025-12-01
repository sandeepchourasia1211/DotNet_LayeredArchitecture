using BOL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public interface IDepartmentDb
    {
        void Create(Department D);
        void Update(Department D, int id);
        void Delete(int did);
        IEnumerable<Department> GetAll();
        Department GetByDid(int did);
    }
}
