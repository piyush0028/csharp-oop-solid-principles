#load "src/OopPrinciples/Coupling/Order.csx"
#load "src/OopPrinciples/Coupling/EmailSender.csx"  
#load "src/OopPrinciples/Coupling/SmsSender.csx"  

var order = new Order(new EmailSender());  // Pass dependency
order.PlaceOrder();
// here order class is tightly held to EmailSender class
// Order class is dependent on implementation of EmailSender class because it directly creates an instance of EmailSender class

// any changes in EmailSender will directly affect the Order class
// -------------- Solution -----------------
// can use abstract/interface 

var order2 = new Order(new SmsSender());
order2.PlaceOrder();