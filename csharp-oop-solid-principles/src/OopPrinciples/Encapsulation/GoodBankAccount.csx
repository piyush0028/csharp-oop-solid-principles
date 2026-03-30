public class GoodBankAccount
{
    private decimal balance;
    public GoodBankAccount(decimal balance)
    {
        Deposite(balance);
    }

    public decimal GetBalance()
    {
        return balance;
    }

    public void Deposite(decimal amount)
    {
        if(amount <= 0)
        {
            throw new ArgumentException("Deposite amount must be positive");
        }

        this.balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if(amount <= 0)
        {
            throw new ArgumentException("Withdraw amount must be positive");
        }

        if(amount > balance)
        {
            throw new InvalidOperationException("Insufficient funds!");
        }

        this.balance -= amount;
    }
}