using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollManager
{
    internal class FullTimeEmployee : Employee, IBonusEligible
    {
        private bool _hasNightShift;
        public bool HasNightShift
        {
            get { return _hasNightShift; }
            set { _hasNightShift = value; }
        }   
        public FullTimeEmployee(string name, int baseSalary, bool hasNightShift) : base(name, baseSalary)
        {
            _hasNightShift = hasNightShift;
        }
        public override int MonthlyCost()
        {
            if (_hasNightShift == true)
            {
                return AddContribution(BaseSalary+40000);
            }
            else
            {
                return AddContribution(BaseSalary);
            }
        }
        
        public int Bonus() 
        {
            if (_hasNightShift == true)
            {
                return 70000;
            }
            else
            {
                return 50000;
            }
        }

    }
}
