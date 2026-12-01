// Method Overloading Possible : 
// Same name
// types of parameters
// number of parameters
// order of Parameters

// kind (Value, Ref or Out)

// method() , method(int i), method(string s), method(int i, string s), method(string s, int i)

using MethodOverloading;

Methods method = new Methods();
method.Method();
method.Method(10);
method.Method("Hello");
method.Method(10, "Hello");
method.Method("Hello", 10);

ChildMethods childMethod = new ChildMethods();
childMethod.Method("a", "b");

ConstructorOverloading obj1 = new ConstructorOverloading(10);
ConstructorOverloading obj2 = new ConstructorOverloading(10,20);
ConstructorOverloading obj3 = new ConstructorOverloading(10,20,30);