using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Employees.Api.Entity
{
    public class Employee
    {
        [Column("EmployeeId")]
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public long MobileNo { get; set; }
        public long AdharNo { get; set; }
        public string Address { get; set; }
        public bool IsDeleted { get; set; }
    }
}
