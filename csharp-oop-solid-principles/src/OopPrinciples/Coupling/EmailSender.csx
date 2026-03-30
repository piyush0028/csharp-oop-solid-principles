// The degree of dependency between classes is called coupling. 
//Coupling is a measure of how closely connected two classes are. 
// High coupling means that one class relies heavily on another class, 
// while low coupling means that the classes are independent of each other.

#load "INotificationService.csx"
public class EmailSender : INotification
{
    // public void SendMail(string message)
    // {
    //     Console.WriteLine($"Email sent: {message}");
    // } Not needed now

    public void SendNotification(string message)
    {
        Console.WriteLine($"Email sent: {message}");
    }
}