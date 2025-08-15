using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace CMR_API.Models
{
    public class MasterLead: GeneralData
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string Name { get; set; }
        public int age { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string Area { get; set; }
        public  string status { get; set; }
        public bool IsDelted { get; set; } = false;


    }
}
