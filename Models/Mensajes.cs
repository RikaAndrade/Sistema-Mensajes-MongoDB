using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Mensajes.Models
{
    public class Mensaje
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("idtelefono")]
        public int idtelefono { get; set; }

        [BsonElement("detalles")]
        public List<Detalle> detalles { get; set; }
    }

    public class Detalle
    {
        [BsonElement("numtelefono")]
        public string numtelefono { get; set; }

        [BsonElement("compañia")]
        public string compañia { get; set; }

        public override string ToString()
        {
            return $"{numtelefono} - {compañia}";
        }
    }

}