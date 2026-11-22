// class : Contains only the non-abstract methods
// Abstract Class : Contains both abstract and non-abstract methods
// Interface : Contains only abstract methods

// Interface Rules :
// 1. Default scope is public
// 2. Default modifier is abstract
// 3. Can contain : Abstract Methods, Properties, Indexes, Events
// 4. Interfaces can be inherit from another interface.

using Interfaces;

ITestInterface1 obj = new ImplementationClass1();
obj.Add(10, 20);

ImplementionClass2 obj2 = new ImplementionClass2();
obj2.Add(20, 30);
((ITestInterface2)obj2).Sub(100, 20);

ITestInterface2 obj3 = new ImplementionClass2();
obj3.Sub(200, 20);

