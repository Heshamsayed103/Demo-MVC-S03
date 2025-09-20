using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.G01.BLL.Interfaces
{
    public interface IDepartmentRepository
    {
        IEnumerable<IDepartmentRepository> GetAll();

        Department? Get(int id);

        int Add(Department model);
        int Update(Department model);
        int Delete(Department model); 
    }
}
