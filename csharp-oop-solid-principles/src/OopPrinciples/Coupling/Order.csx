#load "EmailSender.csx"
#load "INotificationService.csx"
public class Order 
{
    // ------------- solution -----------------
    private readonly INotification _inotification;

    public Order(INotification inotification)
    {
        _inotification = inotification;
    }
    // public void PlaceOrder()
    // {
    //     EmailSender emailsender = new EmailSender();  // but this thing is hard coded (coupled) ----- problem
    //     emailsender.SendNotification("Order placed successfully!");
    // }

    public void PlaceOrder()
    {
        _inotification.SendNotification("Order placed successfully!");
    }
} 