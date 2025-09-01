using AutoMapper;
using WebApiCodeFirst.Models;
using WebApiCodeFirst.Models.DTO;

namespace WebApiCodeFirst.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapea Categoria ↔ CategoriaDTO
            CreateMap<Categoria, CategoriaDTO>().ReverseMap();
        }
    }
}

