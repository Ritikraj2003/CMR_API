using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CMR_API.Models
{
    public class Module
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string ModuleName { get; set; }
    }
}
