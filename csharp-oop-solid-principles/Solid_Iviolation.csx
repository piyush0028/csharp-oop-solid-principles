#load "src/SOLID/I/IShape.csx"
#load "src/SOLID/I/Circle.csx"
#load "src/SOLID/I/Sphere.csx"

var circle = new Circle();
circle.Radius = 5;

Console.WriteLine($"Circle Area: {circle.Area()}");  
Console.WriteLine($"Circle Volume: {circle.Volume()}");  

//  our program allow to call us the volume method but volume should not exist for 2D shapes like circle and this is a violation of the Interface Segregation Principle.
// Because this IShape interface is forcing all the shapes to implement both Area and Volume methods, even if they are not applicable to all shapes.

