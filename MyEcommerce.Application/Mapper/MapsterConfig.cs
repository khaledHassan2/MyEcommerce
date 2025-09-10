using Mapster;
using MyEcommerce.DTOs.CategoryDTOs;
using MyEcommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyEcommerce.Application.Mapper
{
    public static class MapsterConfig
    {
        public static void RegisterMapsterconfiguration()
        {
           TypeAdapterConfig<Category, CategoryDTO>.NewConfig()
                .Map(dest => dest.CatId, src => src.Id)
                .Map(dest => dest.CatName, src => src.Name)
                .Map(dest => dest.CatDesc, src => src.Descreption);

            TypeAdapterConfig<CreateCategoryDTO, Category>.NewConfig();
                //.Map(dest => dest.Name, src => src.Name)
                //.Map(dest => dest.Descreption, src => src.Descreption);
        }
    }
}
