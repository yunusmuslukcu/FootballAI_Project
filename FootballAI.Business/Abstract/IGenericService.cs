using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.Abstract
{
    public interface IGenericService<T> where T : class
    {
        void TAdd(T entity);
        void TUpdate(T entity);
        void TDelete(T entity);
        T TGetById(int id);
        // İlişkili tabloları (Include) destekleyen merkezi listeleme metodu
        List<T> TGetList(params Expression<Func<T, object>>[] includes);
    }
}
