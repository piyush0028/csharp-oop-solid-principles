// Liskov Substitution Principle
// Objects of a superclass should be replaceable with objects of its subclasses without affecting the correctness of the program.

#load "src/SOLID/L/Shape.csx"
#load "src/SOLID/L/Rectangle.csx"   
#load "src/SOLID/L/Square.csx"      
#load "src/SOLID/L/Square_fix.csx" // This is the corrected version of Square that adheres to LSP
var rect = new Rectangle();
rect.Width = 5;
rect.Height = 10;

Console.WriteLine($"Area of Rectangle: {rect.Area()}");  

var square = new Square();
square.Width = 5;  // Setting width also sets height to maintain square properties
square.Height = 10; // Setting height also sets width to maintain square properties

Console.WriteLine($"Area of Square: {square.Area()}");  // This will not give the expected area of a square (25) due to the way properties are overridden, violating Liskov Substitution Principle.

// ANTIPATTERN: Square inheriting from Rectangle.
// Intuitive in math but violates LSP in OOP because Rectangle's contract allows
// independent Width/Height, which Square cannot honor.

// here we should be treating our rectangle as square and our program should work fine but it is not working because of the way we have designed our classes.




