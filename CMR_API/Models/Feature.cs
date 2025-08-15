using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CMR_API.Models
{
    public class Feature
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string FeatureName { get; set; }
        public string FeatureCode { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string ModuleId { get; set; }
    }
}
