// Composition

// Composition is a design principle that allows you to build complex objects by combining simpler ones. It promotes code reuse and flexibility by enabling you to create new functionality by composing existing components rather than inheriting from them.
// Composition is often described as a "has-a" relationship, where one object contains or is composed of other objects. This is in contrast to inheritance, which is an "is-a" relationship, where one class inherits from another.

#load "src/OopPrinciples/Composition/Car.csx"

var car = new Car();
car.StartCar();
