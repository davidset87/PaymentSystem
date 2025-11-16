public class SwiftPayment : IBankPayment
{
    private int _amount;
    private string _bankAccount;

    public SwiftPayment(int amount, string bankAccount)
    {
        _amount = amount;
        _bankAccount = bankAccount;
    }

    public int Amount()
    {
        return _amount;
    }

    public string BankAccount()
    {
        return _bankAccount;
    }
}