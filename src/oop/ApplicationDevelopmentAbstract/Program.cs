using ApplicationDevelopmentAbstract;

Rectangle rectangle = new Rectangle(10, 20);
Console.WriteLine($"Area of Rectangle : {rectangle.GetArea()}");

Triangle triangle = new Triangle(15, 25);
Console.WriteLine($"Area of Triangle: {triangle.GetArea()}");

Circle circle = new Circle(12);
Console.WriteLine($"Area of Circle: {circle.GetArea()}");

Cone cone = new Cone(5, 15);
Console.WriteLine($"Area of Cone: {cone.GetArea()}");

Plan p;
Console.WriteLine("Commercial Plan");
p = new CommercialPlan();
p.Calculation(250);

Console.WriteLine("Domestic Plan");
p = new DomesticPlan();
p.Calculation(150);

