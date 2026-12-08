// inheritance -> both old and inherited methods can be called by new class object
// Extension -> both old and extened methods can be called by old class object

using ExtensionMethod;

OldClass obj1 = new OldClass();
obj1.Test1();
obj1.Test2();
obj1.Test3();
obj1.Test4(10);
obj1.Test5();

// Extension method must be defined only under the static class
// Extension methods are static class, but binded to another class using binding parameter makes this non-static
// binding parameter -> this OldClassName, must be defined at the first place

string str = " ";
Console.WriteLine(str.GetWordCount());

List<int> list = new List<int> { 1, 2, 3, 4 };
var filteredList = list.Where(x => x > 2).ToList();



