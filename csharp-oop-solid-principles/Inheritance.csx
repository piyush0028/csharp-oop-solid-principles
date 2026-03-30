// creating new class based on existing class 
// Inheritance is often based on "is-a" relationship

#load "src/OopPrinciples/Inheritance/Vehicle.csx"
#load "src/OopPrinciples/Inheritance/Types.csx"


Car car = new Car();
car.Brand = "Toyota";
car.Model = "Camry";
car.Year = 2024;

Motorcycle bike = new Motorcycle();
bike.Brand = "Harley-Davidson";
bike.Model = "Street 750";
bike.Year = 2023;

Truck truck = new Truck();
truck.Brand = "Volvo";
truck.Model = "FH16";
truck.Year = 2022;

car.Start();     
car.Stop();      

bike.Start();    
bike.Stop();    

truck.Start();  
truck.Stop();    