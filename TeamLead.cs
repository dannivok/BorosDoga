using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PayrollManager
{
    internal class TeamLead : Employee,IBonusEligible
    {
        private int _teamSize;
        public int TeamSize
        {
            get { return _teamSize; }
            set { _teamSize = value; }
        }
        public TeamLead(string name, int baseSalary, int teamSize) : base(name, baseSalary)
        {
            _teamSize = teamSize;
        }
        public override int MonthlyCost()
        {
            return AddContribution(BaseSalary + 25000 * TeamSize);
        }

        public override string Describe()
        {
            return $"{Name},{MonthlyCost()} Ft/hó, {(Paid ? "Kifizetve" : "nincs kifizetve")}, {TeamSize} fős csapat";
        }

        public int Bonus()
        {
            return 30000;
        }
    }
}
