using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace TiendaMongoCRUD.Data
{
    public class DbContext
    {
        private static IMongoDatabase _database;
        private static readonly object _lock = new object();

        public static IMongoDatabase GetDatabase()
        {
            if (_database == null)
            {
                lock (_lock)
                {
                    if (_database == null)
                    {
                        var client = new MongoClient("mongodb://localhost:27017"); // Tu cadena de conexión
                        _database = client.GetDatabase("TiendaDB");
                    }
                }
            }
            return _database;
        }
    }
}
