using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public IEmployeeRepository EmployeeRepository { get; } //ReadOlny
        public IDepartmentRepository DepartmentRepository { get;} //ReadOnly

        int SaveChanges();
    }
}
