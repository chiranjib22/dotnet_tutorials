using Abstract;

// AbstractClass a = new AbstractClass(); // abstract class can not be instantiated
ConcreteClass child = new ConcreteClass();
child.Add(10, 5);
child.Sub(10, 5);
child.Mul(10, 5);
child.Div(10, 5);
child.LCM();
child.GCD();
