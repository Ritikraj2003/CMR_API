using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CMR_API.Models
{
    public class Feature
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string ModuleId { get; set; }
    }
}
