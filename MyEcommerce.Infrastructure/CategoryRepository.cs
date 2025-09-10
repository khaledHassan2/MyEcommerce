using MyEcommerce.Application.Constracts;
using MyEcommerce.Context;
using MyEcommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyEcommerce.Infrastructure
{
    public class CategoryRepository:ICategoreRepository
    {
        MyEcommerceContext _context;

        public CategoryRepository(MyEcommerceContext context)
        {
            _context = context;
        }

        public IQueryable<Category> GetAll()
        {
            return _context.Categories;
        }
        public void Create(Category cat)
        {
           _context.Add(cat);
        }
        public int Save()
        {
            return _context.SaveChanges();
        }

        public void Delete(Category cat)
        {
           _context.Remove(cat);
        }
    }
}
