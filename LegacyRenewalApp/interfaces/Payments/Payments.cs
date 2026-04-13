using System;

public class CardPay : PaymentStrategy
{
    string note = "";
    public decimal getPaymentFee(decimal subtotal, decimal supportFee)
    {
        note = "card payment fee; ";
        return (subtotal + supportFee)*0.02m;
    }
    public string getName()
    {
        return note;
    }
}
public class BankPay : PaymentStrategy
{
    string note = "";
    public decimal getPaymentFee(decimal subtotal, decimal supportFee)
    {
        note = "bank transfer fee; ";
        return (subtotal + supportFee)*0.01m;
    }
    public string getName()
    {
        return note;
    }
}
public class PalPay : PaymentStrategy
{
    string note = "";
    public decimal getPaymentFee(decimal subtotal, decimal supportFee)
    {
        note = "paypal fee; ";
        return (subtotal + supportFee)*0.035m;
    }
    public string getName()
    {
        return note;
    }
}

public class InvoicePay : PaymentStrategy
{
    string note = "";
    public decimal getPaymentFee(decimal subtotal, decimal supportFee)
    {
        note = "invoice payment; ";
        return 0;
    }
    public string getName()
    {
        return note;
    }
}