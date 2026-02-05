using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.DataAccess.Abstract
{
    public interface IGenericRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        List<T> GetAll(params Expression<Func<T, object>>[] includes);
        T GetById(int id);
     
        List<T> GetByFilter(Expression<Func<T, bool>> filter);
    }
}
