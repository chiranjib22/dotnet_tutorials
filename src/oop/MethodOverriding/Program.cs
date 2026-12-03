
using MethodOverriding;


Parent parentObj = new Parent();
parentObj.Drive(); // Parent drived
// at the compile time compiler will search the method from the reference type and reference type already contains the function definition.
// at the runtime CLR will search the method from the object type and not from the reference type. Parent implementation can be replaceable.
// method overriding is used to achieve runtime polymorphism.
// here at runtime object behavior will be decided.
Parent child1Obj = new Child1();
child1Obj.Drive(); 

Child1 child1Obj2 = new Child1();
child1Obj2.Drive(); 

Parent child2Obj = new Child2();
child2Obj.Drive(); 

Child2 child2Obj2 = new Child2();
child2Obj2.Drive();

Employee emp1 = new Developer
{
    Id = 1001,
    Name = "Jitu",
    Designation = "Software Engineer",
    Salary = 900000
};
double bonusOfemp1 = emp1.CalculateBonus(emp1.Salary);
Console.WriteLine(bonusOfemp1);

Employee emp2 = new Manager
{
    Id = 1002,
    Name = "S.Alam",
    Designation = "Manager",
    Salary = 200000
};
double bonusOfemp2 = emp2.CalculateBonus(emp2.Salary);
Console.WriteLine(bonusOfemp2);

Employee emp3 = new Admin
{
    Id = 1003,
    Name = "Amit",
    Designation = "Admin",
    Salary = 300000
};
double bonusOfemp3 = emp3.CalculateBonus(emp3.Salary);
Console.WriteLine(bonusOfemp3);



