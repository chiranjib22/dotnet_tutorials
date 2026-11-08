using InheritanceDemo;

// inheritance is a process of consuming the properties and methods of one class into another class.

//ClassB obj = new ClassB();
//ClassA obj1 = new ClassB();
//obj.Method1();
//obj.Method2();
//obj.Method3();
//obj1.Method1();
//obj1.Method2();

// 6 rules of inheritance
// 1. Parent class constructor is always called first before child class constructor.
// 2. Parent class never access the child class methods and properties.
// 3. We can create an child class intance and reference it with parent class reference variable.
//  We cannot call child class methods using parent class reference variable.

// 4. Every class in C# is inherited from Object class. So we can access 4 important methods of Object class in every class. They are :
// 1 - Equals() : It is used to compare the two objects.
// 2 - GetHashCode() : It is used to get the hash code of the object.
// 3 - GetType() : It is used to get the type of the object.
// 4 - ToString() : It is used to get the string representation of the object.

//object obj1 = new Object();
//Console.WriteLine($"obj1 type:{obj1.GetType()}");
//ClassA obj2 = new ClassA();
//Console.WriteLine($"obj2 type:{obj2.GetType()}");
//ClassB obj3 = new ClassB();
//Console.WriteLine($"obj3 type:{obj3.GetType()}");

// 5. C# supportes single, multilevel and hierarchical inheritance. It does not support multiple and hybrid inheritance.
// 6. If the parent class constructor is parameterized then we have to call the parent class constructor from child class constructor using base keyword.

ClassB obj = new ClassB(20);
