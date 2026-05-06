namespace Accounting.Application.Dtos
{
    public class AccountDto
    {
        public string branch_name { get; set; }
        public string parent_account_name { get; set; }
        public decimal balance { get; set; }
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
        public DateTimeOffset start_date { get; set; }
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
}
