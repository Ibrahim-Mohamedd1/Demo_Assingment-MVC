
using Demo.DAL.Models.Shared;
using Demo.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.DAL.Data.Contexts;

namespace Demo.DAL.Repositories.Classes
{
    public class GenericRepository<TEntity>  (ApplicationDbContext _dbContext): IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        //Get TEntity By Id

        public TEntity? GetByID(int id)
        {
            var entity = _dbContext.Set<TEntity>().Find(id);
            return entity;
        }
        //Get All TEntity 

        public IEnumerable<TEntity> GetAll(bool withTracking = false)
        {
            if (withTracking) return _dbContext.Set<TEntity>().Where(entity=>entity.IsDeleted==false).ToList();
            else return _dbContext.Set<TEntity>().Where(entity => entity.IsDeleted == false).AsNoTracking().ToList();
        }

        //Add TEntity 

        public int Add(TEntity entity)
        {
            _dbContext.Set<TEntity>().Add(entity);
            return _dbContext.SaveChanges();
        }

        //Update TEntity 

        public int Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
            return _dbContext.SaveChanges();
        }

        //Delete TEntity 

        public int Remove(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
            return _dbContext.SaveChanges();
        }

    }
}
