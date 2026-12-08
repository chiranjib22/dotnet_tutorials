// sealed class cannot be inherited. It is a class that cannot be extended or derived from.
// sealed class is opposite of an abstract class.
// sealed class cannot contain any abstract members.
// The most bottom class in the inheritance hierarchy can be declared as sealed class.
// sealed keyword can be used with class, instance methods and properties.

using Sealed_classed_and_sealed_methods;

//Manager m1 = new Manager();
//m1.GetEmployeeData();
//m1.DisplayEmployeeData();
//Console.ReadKey();

//Parent obj1 = new GrandChild();
//obj1.Show();

Printer printer = new Printer();
printer.Display();
printer.Print();

LaserJet laserJet = new LaserJet();
laserJet.Display();
laserJet.Print();

InkJet inkJet = new InkJet();
inkJet.Display();
inkJet.Print();

Class1 obj1 = new Class3();
obj1.Method1();
