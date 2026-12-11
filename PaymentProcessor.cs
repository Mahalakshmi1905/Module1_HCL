
using System;

namespace Module1_PaymentSystem
{
    public abstract class PaymentProcessor
    {
        protected decimal Amount;

        public PaymentProcessor(decimal amount)
        {
            Amount = amount;
        }

        public abstract void ProcessPayment();

        public void PrintReceipt()
        {
            Console.WriteLine($"Payment Amount: {Amount}");
        }
    }
}
