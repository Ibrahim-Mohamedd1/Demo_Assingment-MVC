using Demo.DAL.Data.Contexts;
using Demo.DAL.Models.DepartmentModel;
using Demo.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Repositories.Classes
{
    //Primary Constructor .Net 8 Feature
    public class DepartmentRepository(ApplicationDbContext _dbContext) 
        :GenericRepository<Department>(_dbContext) , IDepartmentRepository
    //High Level Model
    {


        

    }
}
