using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollManager
{
    public class Payroll
    {
        private List<Employee> _employees;
        private List<IBonusEligible> _bonuslist;

        public Payroll()
        {
            _employees = new List<Employee>();
            _bonuslist = new List<IBonusEligible>();
        }

        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);

        }

        public void AddForBonus(IBonusEligible item)
        {

            _bonuslist.Add(item);
        }

        public int TotalPaidOut()
        {
            int totalPaidOut = 0;
            foreach (var employee in _employees)
            {
                totalPaidOut += employee.MonthlyCost();
            }
            return totalPaidOut;
        }

        //

        public int TotalBonus()
        {
            int totalBonus = 0;
            foreach (var item in _bonuslist)
            {
                totalBonus += item.Bonus();
            }
            return totalBonus;
        }

        public bool Pay(string name)
        {
            foreach (var employee in _employees)
            {
                if (employee.Name == name && employee.Paid == false)
                {
                    employee.Paid = true;
                    return true;
                }
            }
            return false;
        }
    }
}
