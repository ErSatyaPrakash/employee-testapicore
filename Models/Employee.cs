using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace employee_testapicore.Models
{
    public class Employee
    {
        [BsonId]
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }
}
