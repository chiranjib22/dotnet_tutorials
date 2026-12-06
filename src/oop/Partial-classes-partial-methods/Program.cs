using Partial_classes_partial_methods;

PartialEmployee emp = new PartialEmployee()
{
    FirstName = "Chiranjib",
    LastName = "Chakraborty",
    Gender = "Male",
    Salary = 50000
};
emp.DisplayFullName();
emp.DisplayEmployeeDetails();

// When to use partial class :
// for large classes, we can split the class into multiple files
// for large teams, we can split the class into multiple files
// for auto-generated code, we can split the class into multiple files

// Rules for partial classes :
// 1. all parts of the partial class must be defined using partial keyword
// 2. all parts of the partial class must have the same access modifier
// 3. If any part of the partial class is abstract, then the whole class is considered abstract
// 4. Partial class must be inherited from the same base class
// 5. Partial class can implement the different interfaces in different parts of the class.

PartialClass pc = new PartialClass();
pc.PublicMethod();

// Partial methods are private by default. No access modifiers are allowed.
// Declaration and implementation of partial methods must be at difference places.
// Retuen type of partial methods must be void. No return type is allowed.
// Partial method must be defined within a partial class or a partial struct.
// Partial method declaration signature must be the same as the implementation signature. No parameters are allowed in the implementation if no parameters are defined in the declaration.
// Partial methods must be implemented at onece.


