using System.Security.Cryptography.X509Certificates;

namespace Accounting.Application.Dtos
{
    public class LedgerEntryDto
    {
        public string account_name { get; set; }
        public DateTime entry_date { get; set; }
        public string branch_name { get; set; }
        public string created_by { get; set; } = null!;
        public string description { get; set; } = null!;
        public decimal running_balance { get; set; }
    }
    public class GetLedgerDto
    {
        public string account_name { get; set; }
        public string branch_name { get; set; }
        public string created_by { get; set; } = null!;
    }
    public class GetLedgerByTime
    {
        public string account_name { get; set; }
        public DateTime entry_date { get; set; }
    }
}
