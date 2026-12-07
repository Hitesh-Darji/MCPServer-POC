namespace Employees.Api.ViewModels
{
    public class EmployeeModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public long MobileNo { get; set; }
        public long AdharNo { get; set; }
        public string Address { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string FullName => $"{FirstName} {LastName}";
    }
}
