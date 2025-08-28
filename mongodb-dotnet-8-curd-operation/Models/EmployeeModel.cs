using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace mongodb_dotnet_8_curd_operation.Models
{
    [BsonIgnoreExtraElements]
    public class Employee
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = String.Empty;

        [BsonElement("name")]
        public string Name { get; set; } = String.Empty;
        [BsonElement("mobile")]
        public string Mobile { get; set; } = String.Empty;

        [BsonElement("department")]
        public string Department { get; set; } = String.Empty;

        [BsonElement("gender")]
        public string Gender { get; set; } = String.Empty;

        [BsonElement("age")]
        public int Age { get; set; }
        
        [BsonElement("address")]
        public AddressModel Address { get; set; }
    }

    public class AddressModel
    {
        [BsonElement("village")]
        public string Village { get; set; } = String.Empty;
        [BsonElement("city")]
        public string City { get; set; } = String.Empty;
    }
}
