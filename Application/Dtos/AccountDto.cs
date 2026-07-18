namespace Accounting.Application.Dtos
{
    public class AccountDto
    {
        public string branch_name { get; set; }
        public string parent_account_name { get; set; }
        public string name { get; set; } = null!;
        public string type { get; set; } = null!;
        public string nature { get; set; } = null!;
        public bool isactive { get; set; }
    }
    public class GetAccountDto
    {
        public string branch_name { get; set; }
        public string name { get; set; } = null!;
    }
    public class AddAccountDto
    {
        public string branch_name { get; set; }
        public string parent_account_name { get; set; }
        public string name { get; set; } = null!;
        public string type { get; set; } = null!;
        public string nature { get; set; } = null!;
        public bool isactive { get; set; }
        public DateTimeOffset start_date { get; set; }
        public string role_name { get; set; } = null!;
        public string role_description { get; set;} = null!;
        public bool is_admin { get; set; }
    }
    public class UpdateAccountDto
    {

        public string branch_name { get; set; }
        public string name { get; set; } = null!;
        public string newName { get; set; }
        public string type { get; set; }
        public string nature { get; set; }
        public bool isactive { get; set; }
    }
    public class GetAllAccountsByUserAndBranchesDto
    {
        public string user_name { get; set; }
        public List<BranchDto> branches { get; set; }
    }
}
