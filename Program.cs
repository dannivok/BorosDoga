namespace PayrollManager;

class Program
{
    static void Main(string[] args)
    {
        Payroll payroll = new Payroll();
        TeamLead teamLead = new TeamLead("Szabó Éva", 800000, 4);
        payroll.AddEmployee(teamLead);
        Intern intern= new Intern("Tóth Bence", 300000);
        payroll.AddEmployee(intern);
        FullTimeEmployee fullTimeEmployee = new FullTimeEmployee("Kiss Anna", 600000, false);
        payroll.AddEmployee(fullTimeEmployee);
        FullTimeEmployee fullTimeEmployee1 = new FullTimeEmployee("Nagy Péter", 600000, true);
        payroll.AddEmployee(fullTimeEmployee1);
        

        payroll.AddForBonus(fullTimeEmployee);
        payroll.AddForBonus(fullTimeEmployee1);
        payroll.AddForBonus(teamLead);

        Console.WriteLine(payroll.Pay("Tóth Bence"));
        Console.WriteLine(payroll.Pay("Szabó Éva"));

        Console.WriteLine(payroll.Pay("Tóth Bence"));
        Console.WriteLine(payroll.Pay("Kovács Ádám"));

        Console.WriteLine(intern.Describe());
        Console.WriteLine(fullTimeEmployee.Describe());
        Console.WriteLine(fullTimeEmployee1.Describe());
        Console.WriteLine(teamLead.Describe());

        Console.WriteLine(intern.MonthlyCost());
        Console.WriteLine(fullTimeEmployee.MonthlyCost());
        Console.WriteLine(fullTimeEmployee1.MonthlyCost());
        Console.WriteLine(teamLead.MonthlyCost());

        //Console.WriteLine(intern.Bonus());
        Console.WriteLine(fullTimeEmployee.Bonus());
        Console.WriteLine(fullTimeEmployee1.Bonus());
        Console.WriteLine(teamLead.Bonus());

        Console.WriteLine(payroll.TotalPaidOut());

    }
}
