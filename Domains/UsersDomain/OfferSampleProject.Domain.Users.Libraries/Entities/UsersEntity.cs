using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

using OfferSampleProject.Domain.Users.Libraries.Other;

using OfferSampleProject.Core.Infrastructure.Mongo.Attributes;
using OfferSampleProject.Core.Infrastructure.Mongo.Configuration;
using OfferSampleProject.Core.Infrastructure.Mongo.Entities;
using OfferSampleProject.Core.Security.Other;

namespace OfferSampleProject.Domain.Users.Libraries.Entities;

[MongoConnection(MongoDbKey.Core)]
[Collection("Users")]
public class UsersEntity : ExtendMongoBaseEntity
{
    public string Title { get; set; }  // İş unvanı
    public string NameSurname { get; set; }
    public string GsmNo { get; set; }
    public string EMail { get; set; }
    public string PasswordHash { get; set; }
    public string OfficeLocation { get; set; }  // Ofis/Şube konumu

    [BsonRepresentation(BsonType.String)]
    public UserRoleEnum UserRole { get; set; }

    [BsonRepresentation(BsonType.String)]
    public ApprovalStatusEnum ApprovalStatus { get; set; }
}