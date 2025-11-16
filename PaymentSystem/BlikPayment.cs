public class BlikPayment : IMobilePayment
{
    private int _amount;
    private string _phoneNumber;

    public BlikPayment(int amount, string phoneNumber)
    {
        _amount = amount;
        _phoneNumber = phoneNumber;
    }

    public int Amount()
    {
        return _amount;
    }

    public string PhoneNumber()
    {
        return _phoneNumber;
    }
}