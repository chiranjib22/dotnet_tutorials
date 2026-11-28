
using Enums;

List<Employee> emplist = new List<Employee>
{
    new Employee(){Name = "Sohan" , Gender = 0},
    new Employee(){Name = "Subrato", Gender = 0},
    new Employee(){Name = "Bika", Gender = 2},
    new Employee(){Name = "Cacchu", Gender = 3}
};

foreach(var emp in emplist)
{
    Console.WriteLine($"Name = {emp.Name} && Gender = {Employee.GetGender(emp.Gender)}");
}

Genders genders = (Genders)Season.winter;
Console.WriteLine(genders);

int[] EnumValues = (int[])Enum.GetValues(typeof(Genders));
Console.WriteLine("Gender Enum Values");
foreach (int value in EnumValues) Console.WriteLine(value);

string[] EnumNames = Enum.GetNames(typeof(Genders));
Console.WriteLine("Gender Enum Names");
foreach (string name in EnumNames) Console.WriteLine(name);