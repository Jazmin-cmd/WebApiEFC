using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApiCodeFirst.Mappers;
using WebApiCodeFirst.Models;
using WebApiCodeFirst.Models.DTO;
using WebApiCodeFirst.Repositorios.IRepositorios;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApiCodeFirst.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepositorio _categoriaRepositorio;
        private readonly IMapper _mapper;
        public CategoriasController(ICategoriaRepositorio categoriaRepositorio, IMapper mapper)
        {
            _categoriaRepositorio = categoriaRepositorio;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetCategorias()
        {
            var categorias = _categoriaRepositorio.GetCategorias();
            List<CategoriaDTO> categoriasDto = new List<CategoriaDTO>();

            foreach (var item in categorias)
            {
                var categoriaDTO = _mapper.Map<CategoriaDTO>(item);
                categoriasDto.Add(categoriaDTO);
            }

            return Ok(categoriasDto);
        }

        // POST api/<CategoriasController>
        [HttpPost]
        public IActionResult Post([FromBody] CategoriaDTO categoriaDto)
        {
            if (categoriaDto == null)
                return BadRequest("Datos de categoría inválidos");

            // Mapear DTO a entidad
            var categoria = _mapper.Map<Categoria>(categoriaDto);

            // Guardar usando el repositorio
            if (!_categoriaRepositorio.CrearCategoria(categoria))
            {
                return StatusCode(500, "Error al guardar la categoría");
            }

            // Devolver la categoría creada
            var categoriaCreadaDTO = _mapper.Map<CategoriaDTO>(categoria);
            return CreatedAtAction(nameof(GetCategoria), new { idCategoria = categoria.Id }, categoriaCreadaDTO);
        }



        // PUT api/<CategoriasController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CategoriasController>/5
        [HttpDelete("{idCategoria}")]
        public void Delete(int idCategoria)
        {
        }
        // GET api/<CategoriasController>/5
        [HttpGet("{idCategoria}")]
        public IActionResult GetCategoria(int idCategoria)
        {
            var itemCategoria = _categoriaRepositorio.GetCategoria(idCategoria);
            if (itemCategoria == null)
            {
                return NotFound();
            }
            var categoriaDTO = _mapper.Map<CategoriaDTO>(itemCategoria);
            return Ok(categoriaDTO);
        }
    }
}