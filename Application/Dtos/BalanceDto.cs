namespace Accounting.Application.Dtos
{
    public class BalanceDto
    {
        public string account_name { get; set; } = null!;
        public decimal balance { get; set; }
        public DateTimeOffset date { get; set; }
    }
    public class GeneralBalanceDto
    {
        public string company_name { get; set; } = null!;
        public string branch_name { get; set; } = null!;
        public DateTimeOffset date { get; set; }
        public decimal total_assets { get; set; }
        public decimal total_liabilities { get; set; }
        public decimal net_worth { get; set; }
    }
    public class GetGeneralBalanceBranchDto
    {
        public string branch_name { get; set; } = null!;
        public DateTimeOffset date { get; set; }
    }
    public class GetGeneralBalanceCompanyDto
    {
        public string company_name { get; set; } = null!;
        public DateTimeOffset date { get; set; }
    }
}
