public interface InvoiceCalculator
{
     public decimal getResult();
    public string getNotes();
    public decimal getSupportFee();
    public decimal getPaymentFee();
    public decimal getDiscount();
    public decimal getTax();
}