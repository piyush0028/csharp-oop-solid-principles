// Liskov Substitution Principle
// Objects of a superclass should be replaceable with objects of its subclasses without affecting the correctness of the program.

#load "src/SOLID/L/Shape.csx"
#load "src/SOLID/L/Rectangle.csx"   
#load "src/SOLID/L/Square.csx"      

var rect = new Rectangle();
rect.Width = 5;
rect.Height = 10;

Console.WriteLine($"Area of Rectangle: {rect.Area()}");  