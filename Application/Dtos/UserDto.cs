using AccountingDLL.DbEntities;

namespace Accounting.Application.Dtos
{
    public class UserDto
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public List<BranchDto>? branches { get; set; }
    }
    public class AddUserDto
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
    public class UserRoleDto
    {
        public string role { get; set; }
        public string description { get; set; }
        public bool admin { get; set; }
    }

    public class OAuthResponseDto
    {
        public string token { get; set; }

        public string email { get; set; }
    } 
}



