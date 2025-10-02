using ArchForge.Core.Application.Responses;
using ArchForge.Core.Persistence.Models.Dapper;

namespace Application.Features.UserLogins.Queries.GetUserInfo;
public class GetUserInfoResponse : IResponse
{
    public long Id { get; set; }
    public byte BranchId { get; set; }
    public byte StateId { get; set; }
    public string? StateName { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? GsmNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public byte? AccessFailedCount { get; set; }
    public DateTime? LockoutEndDate { get; set; }
    public decimal? DiscountRate { get; set; }
    public IEnumerable<AppPermissionDapperDto> Permissions { get; set; } = [];
    public IEnumerable<LoginGroupDapperDto> LoginGroups { get; set; } = [];
    public int BranchAccess { get; set; }
    public List<int> BranchAccessEnums { get; set; } = [];
    public List<byte> AuthorizedBranches { get; set; } = [];
}
