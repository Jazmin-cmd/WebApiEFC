using Microsoft.EntityFrameworkCore;
using WebApiCodeFirst.Data;
using WebApiCodeFirst.Models;
using WebApiCodeFirst.Repositorios.IRepositorios;

namespace WebApiCodeFirst.Repositorios
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        //Declarar un objeto  de conexion a la base de datos
        private readonly ApplicationDbContext _db;

        //Constructor que recibe el contexto de la base de datos
        public CategoriaRepositorio(ApplicationDbContext db)
        {
            _db = db;
        }

        public ICollection<Categoria> GetCategorias()
        {
            return _db.categoria.OrderBy(c => c.Nombre).ToList();
        }

        public bool ActualizarCategoria(Categoria categoria)
        {
            throw new NotImplementedException();
        }

        public bool CrearCategoria(Categoria categoria)
        {
            _db.categoria.Add(categoria);  // asegurate que tu DbSet se llame categoria o Categorias
            return Guardar();
        }


        public bool EliminarCategoria(Categoria categoria)
        {
            throw new NotImplementedException();
        }

        public bool ExisteCategoria(int idCategoria)
        {
            throw new NotImplementedException();
        }

        public bool ExisteCategoria(string nombreCategoria)
        {
            throw new NotImplementedException();
        }

        public Categoria GetCategoria(int idCategoria)
        {
            //throw new NotImplementedException();
            return _db.categoria.FirstOrDefault(c => c.Id == idCategoria);
        }

        public bool Guardar()
        {
            //throw new NotImplementedException();
            return _db.SaveChanges() >= 0 ? true : false; //metodo para guardar los cambios
        }

        public void AddCategoria(Categoria categoria)
        {
            _db.categoria.Add(categoria);
            _db.SaveChanges();
        }


    }
}