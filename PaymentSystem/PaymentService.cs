public class PaymentService
{
    public void ProcessPayment(IBankPayment payment)
    {
       
        if (payment.Amount() <= 0)
        {
            Console.WriteLine("Error: Amount must be greater than 0.");
            return;
        }

        if (!ValidateBankAccount(payment.BankAccount()))
        {
            Console.WriteLine("Error: Invalid bank account number.");
            return;
        }

        Console.WriteLine($"Payment processed: {payment.Amount()} EUR to account: {payment.BankAccount()}");

        LogTransaction(payment.Amount(), payment.BankAccount());
    }

    private bool ValidateBankAccount(string accountNumber)
    {
        return accountNumber.StartsWith("PL") && accountNumber.Length == 28 && accountNumber.Substring(2).All(char.IsDigit);
    }

    private void LogTransaction(int amount, string accountNumber)
    {
        string logEntry = $"{DateTime.Now}: Payment of {amount} EUR to {accountNumber}";
        File.AppendAllText("transactions.log", logEntry + Environment.NewLine);
        Console.WriteLine("Transaction logged to file.");
    }
}