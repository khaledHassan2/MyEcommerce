using MyEcommerce.DTOs.CategoryDTOs;
using MyEcommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyEcommerce.Application.Services.CategoryServices
{
    public interface ICategoryService
    {
        public List<CategoryDTO> GetAllCategories();
        public void CreateCategory(CreateCategoryDTO category);
        public int SaveCategory();
        public void DeleteCategory(Category cat);
    }
}
