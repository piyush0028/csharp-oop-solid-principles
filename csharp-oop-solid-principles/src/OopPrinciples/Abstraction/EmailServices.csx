// reduces complexity by hiding details

public class EmailService
{
    private void Authenticate()
    {   

        Console.WriteLine("Authenticating...");
    }

    public void SendMail()
    {   
        Connect();
        Authenticate();
        Console.WriteLine("Sending mail...");
        Disconnect();
    }

    private void Connect()
    {
        Console.WriteLine("Connecting to Email server...");
    }

    private void Disconnect()
    {
        Console.WriteLine("Disconnecting...");
    }
}