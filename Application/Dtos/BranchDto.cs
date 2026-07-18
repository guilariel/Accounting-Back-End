namespace Accounting.Application.Dtos
{
    public class BranchDto
    {
        public string name { get; set; }
        public string companyName { get; set; }
        public bool main_branch { get; set; }
    }
    public class UpdateBranchDto    
    {
        public string user_name { get; set; }
        public string name { get; set; }
        public string newName { get; set; }
        public bool main_branch { get; set; }
    }
    public class BranchDtoWithoutCompany
    {
        public string name { get; set; }
        public bool main_branch { get; set; }
    }
}