using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeesSalary.Domains
{
    public class Employee
    {
        public string Name { get; set; }
        public string Job { get; set; }
        public decimal? BasicSalary { get; set; }
        public int DaysLate { get; set; }
        public int DaysAbsence { get; set; }
        public decimal? TotalPenalties { get; set; }
        public decimal? Bonus { get; set; }
        public decimal? CommissionPercent { get; set; }
        public decimal? TotalSales { get; set; } = 0;
        public decimal? TotalSalary { get; set; }
    }
}
