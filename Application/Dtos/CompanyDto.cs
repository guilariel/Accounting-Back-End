namespace Accounting.Application.Dtos
{
    public class CompanyDto
    {
        public string name { get; set; }
        public string cuit { get; set; }
         public DateTimeOffset? start_date { get; set; }
    }
    public class AddCompanyDto
    {
        public string name { get; set; }
        public string cuit { get; set; }
    }
    public class UpdateCompanyDto
    {
        public string name { get; set; }
        public string newName { get; set; }
        public string cuit { get; set; }
    }
}
