using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace UserManagement.Data
{
    public static class MongoDbConfig
    {
        public static void Configure()
        {
            // Register serializers globally at startup
            // This is safer and more centralized than static constructors in repos
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        }
    }
}
