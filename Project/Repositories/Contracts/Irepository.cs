using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.DataAccessLayer.Repositories.Contracts
{
   public interface Irepository<T>

    {
        List <T> GetAll ();
        T? GetByID(int id);
        void Add(T entity);
        void Update(int id, T entity);

        void Delete(int id); 

    }
}
