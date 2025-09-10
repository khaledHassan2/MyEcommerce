using MyEcommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyEcommerce.Application.Constracts
{
    public interface ICategoreRepository
    {
        public IQueryable<Category> GetAll();
        public void Create(Category cat);
        public int Save();
        public void Delete(Category cat);

    }
}
