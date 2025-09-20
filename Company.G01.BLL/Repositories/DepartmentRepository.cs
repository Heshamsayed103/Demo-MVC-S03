using Company.G01.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.G01.BLL.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        public IEnumerable<Department> GetAll()
        {
            using CompanyDbContext context = new CompanyDbContext();
            return context.Departments.ToList();
        }
}

        public int Delete(Department model)
        {
            throw new NotImplementedException();
        }

        public Department? Get(int id)
        {
            using CompanyDbContext context = new CompanyDbContext();
            return context.Departments.ToList();
        }

        public IEnumerable<IDepartmentRepository> GetAll()
        {
            throw new NotImplementedException();
        }

        public int Update(Department model)
        {
            throw new NotImplementedException();
        }

        public int Add(Department model)
        {
            throw new NotImplementedException();
        }
    }
}
