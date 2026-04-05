using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WorkZenApi.Models
{
    public class Salary
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string EmployeeId { get; set; } = null!;
        public double BasicSalary { get; set; }
        public double Allowances { get; set; }
        public double Deductions { get; set; }
        public double NetSalary { get; set; }
        public DateTime PayDate { get; set; }
    }
}
