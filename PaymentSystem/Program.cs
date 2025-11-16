
var paymentService = new PaymentService();

Console.WriteLine("=== SWIFT Payment Tests ===");
var validPayment = new SwiftPayment(100, "PL12345678901234567890123456");
paymentService.ProcessPayment(validPayment);

var invalidAmountPayment = new SwiftPayment(0, "PL12345678901234567890123456");
paymentService.ProcessPayment(invalidAmountPayment);

var invalidAccountPayment = new SwiftPayment(100, "DE12345678901234567890123456");
paymentService.ProcessPayment(invalidAccountPayment);

Console.WriteLine("\n=== BLIK Payment Tests with Adapter ===");

var blikPayment = new BlikPayment(200, "+48-123-456-789");
var blikAdapter = new MobileToBankPaymentAdapter(blikPayment);
paymentService.ProcessPayment(blikAdapter);

var blikPayment2 = new BlikPayment(75, "601234567");
var blikAdapter2 = new MobileToBankPaymentAdapter(blikPayment2);
paymentService.ProcessPayment(blikAdapter2);

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();