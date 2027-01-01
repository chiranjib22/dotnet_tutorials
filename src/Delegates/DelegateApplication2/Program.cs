using DelegateApplication2;

Employee emp1 = new Employee()
{
    ID = 101,
    Name = "Pranaya",
    Gender = "Male",
    Experience = 5,
    Salary = 10000
};
Employee emp2 = new Employee()
{
    ID = 102,
    Name = "Priyanka",
    Gender = "Female",
    Experience = 10,
    Salary = 20000
};
Employee emp3 = new Employee()
{
    ID = 103,
    Name = "Anurag",
    Experience = 15,
    Salary = 30000
};

List<Employee> employees = new List<Employee> { emp1, emp2, emp3 };
EligibleToPromoted eligibleToPromoted = new EligibleToPromoted(Employee.Promote);

// using Promote method as delegate to check the eligibility of employee for promotion
Employee.PromotedEmployee(employees,eligibleToPromoted);

// using lambda expression to check the eligibility of employee for promotion
Employee.PromotedEmployee(employees, x => x.Experience > 5);





