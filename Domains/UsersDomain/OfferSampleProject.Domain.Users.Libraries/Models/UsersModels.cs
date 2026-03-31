using OfferSampleProject.Core.Security.Other;

using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Domain.Users.Libraries.Other;

namespace OfferSampleProject.Domain.Users.Libraries.Models;

public class UsersModel : ExtendBaseModel
{
    public string Title { get; set; }  // İş unvanı
    public string NameSurname { get; set; }
    public string GsmNo { get; set; }
    public string EMail { get; set; }
    public string OfficeLocation { get; set; }  // Ofis/Şube konumu
    public UserRoleEnum UserRole { get; set; }
    public ApprovalStatusEnum ApprovalStatus { get; set; }
}
public class UsersCreateModel
{
    public string Title { get; set; }  // İş unvanı
    public string NameSurname { get; set; }
    public string GsmNo { get; set; }
    public string EMail { get; set; }
    public string OfficeLocation { get; set; }  // Ofis/Şube konumu
    public UserRoleEnum UserRole { get; set; }
}
public class UsersFilterModel : BaseFilterModel
{
    public string? Title { get; set; } = null;
    public string? NameSurname { get; set; } = null;
    public string? GsmNo { get; set; } = null;
    public string? EMail { get; set; } = null;
    public string? OfficeLocation { get; set; } = null;// Ofis/Şube konumu
    public UserRoleEnum? UserRoleValue { get; set; } = null;
}