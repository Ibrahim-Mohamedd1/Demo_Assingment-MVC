using Demo.DAL.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Repositories
{
    //Primary Constructor .Net 8 Feature
    public class DepartmentRepository(ApplicationDbContext _context) : IDepartmentRepository
    //High Level Model
    {


        //CRUD
        //Get Department By Id
        //ApplicationDbContext context = new ApplicationDbContext();  //Low Level Model


        public Department? GetByID(int id)
        {
            var department = _context.Departments.Find(id);
            return department;
        }
        //Get All Department 

        public IEnumerable<Department> GetAll(bool withTracking = false)
        {
            if (withTracking) return _context.Departments.ToList();
            else return _context.Departments.AsNoTracking().ToList();
        }

        //Add Department 

        public int Add(Department department)
        {
            _context.Departments.Add(department);
            return _context.SaveChanges();
        }

        //Update Department 

        public int Update(Department department)
        {
            _context.Departments.Update(department);
            return _context.SaveChanges();
        }

        //Delete Department 

        public int Remove(Department department)
        {
            _context.Departments.Remove(department);
            return _context.SaveChanges();
        }

    }
}
