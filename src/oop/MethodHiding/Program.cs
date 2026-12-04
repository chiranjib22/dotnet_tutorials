using MethodHiding;

Child obj = new Child();
obj.Show();
obj.Display();
Console.WriteLine("\n");
Parent obj1 = new Child();
obj1.Show();
obj1.Display();

// difference between overriding and hiding :
// overriding methods can be accessed using the Parent reference variable
// hidden methods can not be accessed using the Parent reference variable. Only the method of the Parent class will be called.

