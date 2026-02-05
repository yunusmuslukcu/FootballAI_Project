using FootballAI.Business.Abstract;
using FootballAI.DataAccess.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.Concrete
{
    public class GenericManager<T> : IGenericService<T> where T : class
    {
        private readonly IGenericRepository<T> _repository;

        public GenericManager(IGenericRepository<T> repository)
        {
            _repository = repository;
        }
        public void TAdd(T entity)
        {
            _repository.Add(entity);
        }

        public void TDelete(T entity)
        {
            _repository.Delete(entity);
        }

        public T TGetById(int id)
        {
            return _repository.GetById(id);
        }

        public List<T> TGetList(params Expression<Func<T, object>>[] includes)
        {
            return _repository.GetAll(includes);
        }

        public void TUpdate(T entity)
        {
            _repository.Update(entity);
        }
    }
}
