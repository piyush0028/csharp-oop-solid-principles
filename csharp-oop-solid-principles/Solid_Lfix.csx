#load "src/SOLID/L/Shape.csx"
#load "src/SOLID/L/Rectangle.csx"   
#load "src/SOLID/L/Square_fix.csx"      

Shape rectangle = new Rectangle { Width = 5, Height = 10 };
Shape squ = new Square { SideLength = 5 };  

Console.WriteLine($"Area: {rectangle.Area()}");  // 50
Console.WriteLine($"Area: {squ.Area()}");        // 25
