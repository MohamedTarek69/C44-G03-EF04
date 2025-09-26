using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_03.Models
{
    internal class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public DateOnly DateOfCreation { get; set; }
        public int Serial { get; set; }
        //[ForeignKey("Manager")]
        [ForeignKey(nameof(Manager))]
        public int? DeptManagerId { get; set; }
        //public int ManagerId { get; set; }
        //public int ManagerDeptId { get; set; }
        //public int EmployeeId { get; set; }
        //public int EmployeeDeptId { get; set; }

        // Navigational Property [one]
        // EF Core : Department Must Has one Employee To Manage it [Total Participation]
        [InverseProperty(nameof(Emploee.ManagedDepartment))]
        public virtual Emploee Manager { get; set; } = null!;
        // Navigational Property [many]
        [InverseProperty(nameof(Emploee.EmployeeDepartment))]
        public virtual ICollection<Emploee> Employees { get; set; } = new HashSet<Emploee>();

        [ForeignKey(nameof(Floor))]
        public int? FloorId { get; set; }
        public virtual Floor Floor { get; set; } = null!;

    }
}
