using System.Runtime.InteropServices;
using System.Security.Cryptography;
using AutoMapper;
using WebApiCodeFirst.Models;
using WebApiCodeFirst.Models.DTO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApiCodeFirst.Mappers
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<Categoria, CategoriaDTO>().ReverseMap();
        }


    }
}