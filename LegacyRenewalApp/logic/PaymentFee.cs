using System;

public class PFeeCalc
{
    public PaymentStrategy GetPaymentStrategy(string normalizedPaymentMethod)
    {
        if (normalizedPaymentMethod == "CARD")
            {
                return new CardPay();
            }
            else if (normalizedPaymentMethod == "BANK_TRANSFER")
            {
                return new BankPay();
            }
            else if (normalizedPaymentMethod == "PAYPAL")
            {
                return new PalPay();
            }
            else if (normalizedPaymentMethod == "INVOICE")
            {
                return new InvoicePay();
            }
            else
            {
                throw new ArgumentException("Unsupported payment method");
            }
        //return 0;        
    }
}