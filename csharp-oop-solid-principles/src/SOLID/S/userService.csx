#load "EmailSender.csx"
#load "user.csx"

public class UserService
{
    public void Register(User user)
    {
      EmailSender email = new EmailSender();
      Console.WriteLine(user.Email, "Welcome to out platform!");
    }
}

// after the commented part
// now the user is solely responsible for represting user data (Single responsibility)
// and the user service class only handles the user registeration 