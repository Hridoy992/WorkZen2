using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WorkZenApi.Models
{
    public class Department
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string Dep_name { get; set; } = null!;
        public string? Description { get; set; }
    }
}
