using Mapster;
using MyEcommerce.Application.Constracts;
using MyEcommerce.DTOs.CategoryDTOs;
using MyEcommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyEcommerce.Application.Services.CategoryServices
{
    public class CategoryService : ICategoryService
    {
        ICategoreRepository _categoryRepository;

        public CategoryService(ICategoreRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public List<CategoryDTO> GetAllCategories()
        {
            IQueryable<Category> AllcategoriesQuary= _categoryRepository.GetAll();
            //var allCategories = AllcategoriesQuary.Where(c=>c.Products.Count>0).Select(c=> 
            //new CategoryDTO
            //{
            //    CatId=c.Id,
            //    CatName=c.Name,
            //    CatDesc=c.Descreption,
            //}
            //).ToList();
            var allCategories = AllcategoriesQuary.Where(c => c.Products.Count > 0).ToList().Adapt<List<CategoryDTO>>();
            return allCategories;
        }
        public void CreateCategory(CreateCategoryDTO newCategory)
        {
            //Category _category = new Category()
            //{
            //    Name = newCategory.Name,
            //    Descreption = newCategory.Descreption,
            //};
            Category _category = newCategory.Adapt<Category>();
            _categoryRepository.Create(_category);
        }
        public int SaveCategory()
        {
          return  _categoryRepository.Save();
        }

        public void DeleteCategory(Category cat)
        {
            _categoryRepository.Delete(cat);
        }
    }
}
