public class MobileToBankPaymentAdapter : IBankPayment
{
    private IMobilePayment _mobilePayment;

    public MobileToBankPaymentAdapter(IMobilePayment mobilePayment)
    {
        _mobilePayment = mobilePayment;
    }

    public int Amount()
    {
        return _mobilePayment.Amount();
    }

    public string BankAccount()
    {
       
        string phone = _mobilePayment.PhoneNumber();

        string numericPart = new string(phone.Where(char.IsDigit).ToArray());
        numericPart = numericPart.PadRight(24, '0').Substring(0, 24);

        return "PL" + numericPart;
    }
}