//public static return_type operator op_symbole (Type t)
//{
//    // statements
//}

// It should be static function
// Assignment operators cannot be overloaded

using OperatorOverloading;

Complex c1 = new Complex(3, 7);
c1.Display();
Complex c2 = new Complex(5, 2);
c2.Display();
Complex c3 = c1 + c2;
c3.Display();