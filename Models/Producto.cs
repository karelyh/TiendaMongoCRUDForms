using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TiendaMongoCRUD.Models
{
    public class Producto
    {
        [BsonId]
        public int Id { get; set; }
        public string Nombre { get; set; }        // TextBox
        public string Categoria { get; set; }     // ComboBox
        public int Stock { get; set; }            // NumericUpDown
        public double Precio { get; set; }        // TextBox/Masked
        public string Proveedor { get; set; }
        public bool Disponible { get; set; }      // CheckBox
    }
}
