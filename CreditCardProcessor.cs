
using System;

namespace Module1_PaymentSystem
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount)
            : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Credit Card Authorization Successful!");
            Console.WriteLine("Credit Card Payment Processed.");
        }
    }
}
