using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WorkZenApi.Models
{
    public class Employee
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string EmployeeId { get; set; } = null!;
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = null!; // reference to User._id
        public string Dob { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string MaritalStatus { get; set; } = null!;
        public string Designation { get; set; } = null!;
        public double Salary { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string Department { get; set; } = null!; // department id
    }
}
