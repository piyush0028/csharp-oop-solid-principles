#load "INotificationService.csx"
public class SmsSender : INotification
{
    public void SendNotification(string message)
    {
        Console.WriteLine("Sms Message: " + message);
    }
}