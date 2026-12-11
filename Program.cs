
using System;
using System.Collections.Generic;

namespace Module1_PaymentSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            List<PaymentProcessor> payments = new List<PaymentProcessor>
            {
                new CreditCardProcessor(5000),
                new PayPalProcessor(3000)
            };

            foreach (PaymentProcessor payment in payments)
            {
                payment.ProcessPayment();
                payment.PrintReceipt();

                Console.WriteLine("--------------------");
            }

            Console.ReadLine();
        }
    }
}
