using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyEcommerce.DTOs.CategoryDTOs
{
    public class CategoryDTO
    {
        public int CatId { get; set; }
        public string CatName { get; set; }
        public string? CatDesc { get; set; }
    }
}
