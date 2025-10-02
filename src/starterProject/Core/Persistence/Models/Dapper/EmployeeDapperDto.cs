using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class EmployeeDapperDto : IDto
{
    public long Id { get; set; }
    public byte? BranchId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? GsmNumber { get; set; }
    public string? IdentityNo { get; set; }
    public byte? EmployeeTypeId { get; set; }
    public string? EmployeeTypeName { get; set; }
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int? PositionId { get; set; }
    public string? PositionName { get; set; }
    public string? DrivingLicenceNo { get; set; }
    public string? SocialSecurityNo { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string? BirthPlace { get; set; }
    public byte? BloodTypeId { get; set; }
    public string? BloodTypeName { get; set; }
    public decimal? Weight { get; set; }
    public decimal? Height { get; set; }
    public string? OtherPhoneNumber { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? QuitDate { get; set; }
    public bool CanLimousineDrive { get; set; }
    public bool? IsActive { get; set; }

    public long? EmployeePictureEmployeeId { get; set; } // Resim ID'si
    public byte[]? Photo { get; set; } // Resim datasi
    public string? FileName { get; set; } // Resim dosya adi
    public string? ContentType { get; set; } // Resim içerik tipi

    public virtual List<EmployeeLanguageDapperDto> EmployeeLanguages { get; set; } = [];
    public virtual List<EmployeeDrivingLicenceDapperDto> EmployeeDrivingLicences { get; set; } = [];
    public virtual List<EmployeeServiceDapperDto> EmployeeServices { get; set; } = [];
}
