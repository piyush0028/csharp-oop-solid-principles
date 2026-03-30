#load "src/OopPrinciples/Encapsulation/BadBankAccount.csx"
#load "src/OopPrinciples/Encapsulation/GoodBankAccount.csx"

var badAccount = new BadBankAccount();
badAccount.balance = -50;
Console.WriteLine(badAccount.balance);

var goodAccound = new GoodBankAccount(500);
Console.WriteLine(goodAccound.GetBalance());
goodAccound.Withdraw(250);
Console.WriteLine(goodAccound.GetBalance());
