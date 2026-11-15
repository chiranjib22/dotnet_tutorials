using IsA_HasA_relationship;

Cuboid cuboid = new Cuboid(10, 11, 12);
Console.WriteLine($"Volume is : {cuboid.Volume()}");
Console.WriteLine($"Area is : {cuboid.Area()}");
Console.WriteLine($"Perimeter is : {cuboid.PeriMeter()}");

Address address = new Address("B1-3029", "BBSR", "Odisha");
Employee employee = new Employee(1001, "Ramesh", address);
employee.Display();