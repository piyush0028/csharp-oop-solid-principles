// Single responsisbility principle (SRP) states that a class should have only one reason to change. This means that a class should have only one responsibility or job. By adhering to this principle, you can create classes that are easier to maintain, test, and understand.


#load "EmailSender.csx"

public class User
{
    public string Username
    {
        get;
        set;
    }
    public string Email
    {
        get;
        set;
    }

    // public void Register()
    // {
    //     // register user logic
    //     // send email (Email Sender class)
    //     EmailSender email = new EmailSender();
    //     email.SendEmail(Email, "Welcome to our platform!");
    // }
}

// now here in this example the user class is violating the Single class principle as it contains the data of the user and also contains the logic of registering the user
// this class is prone to change if any changes made to the Email sender class or if we decide to add more features/feild to the data of the user (like adding the age, firstname or more)

// needs refactoring to satisfy single responsibility principle