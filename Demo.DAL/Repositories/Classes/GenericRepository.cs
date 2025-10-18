
using Demo.DAL.Models.Shared;
using Demo.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.DAL.Data.Contexts;
using System.Linq.Expressions;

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
            if (withTracking) 
                return _dbContext.Set<TEntity>().ToList();


             return _dbContext.Set<TEntity>().AsNoTracking().ToList();
        }

        public IEnumerable<TResult> GetAll<TResult>(System.Linq.Expressions.Expression<Func<TEntity, TResult>> selector)
        {
            //.where (entity => entity.IsDeleted == false)
            return _dbContext.Set<TEntity>()
                             .Where(entity => entity.IsDeleted == false)
                             .Select(selector).ToList();
        }

        public IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> predicate)
        {
            return _dbContext.Set<TEntity>()
                             .Where(predicate)
                             .ToList();
                            
        }

        //Add TEntity 

        public void Add(TEntity entity)
        {
            _dbContext.Set<TEntity>().Add(entity);
            


            //Add In Order Table
            //Add In Order Items Table
            //Update Stock In Stores



        }

        //Update TEntity 

        public void Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
            
        }

        //Delete TEntity 

        public void Remove(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
            
        }

      

        //public IEnumerable<TEntity> GetIEnumerable()
        //{
        //    return _dbContext.Set<TEntity>();
        //}

        //public IQueryable<TEntity> GetIQueryable()
        //{
        //    return _dbContext.Set<TEntity>();
        //}


    }
}
