
using System;

namespace Module1_PaymentSystem
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount)
            : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal Login Verification Successful!");
            Console.WriteLine("PayPal Payment Processed.");
        }
    }
}
