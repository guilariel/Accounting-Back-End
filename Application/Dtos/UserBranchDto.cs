using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.Dtos
{
    public class UserBranchDto
    {
        public string user_name { get; set; }
        public string branch_name { get; set; }
        public string role_name { get; set; }
    }
    public class GetUserBranchDto
    {
        public string user_name { get; set; }
        public string branch_name { get; set; }
    }
}
