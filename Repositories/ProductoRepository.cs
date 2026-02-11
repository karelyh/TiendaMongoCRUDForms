using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using TiendaMongoCRUD.Models; // Importar el modelo
using TiendaMongoCRUD.Data;   // Importar la conexión

namespace TiendaMongoCRUD.Repositories
{
    public class ProductoRepository
    {
        private readonly IMongoCollection<Producto> _collection;

        public ProductoRepository()
        {
            var db = DbContext.GetDatabase();
            _collection = db.GetCollection<Producto>("Productos");
        }
        // Verifica si un ID ya existe en la base de datos
        public bool ExisteId(int id)
        {
            return _collection.Find(x => x.Id == id).Any();
        }

        public void Crear(Producto p) => _collection.InsertOne(p);
        public List<Producto> LeerTodo() => _collection.Find(_ => true).ToList();
        public void Actualizar(int id, Producto p) => _collection.ReplaceOne(x => x.Id == id, p);
        public void Eliminar(int id) => _collection.DeleteOne(x => x.Id == id);
    }
}
