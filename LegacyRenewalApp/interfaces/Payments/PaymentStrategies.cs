
public interface PaymentStrategy {
    public decimal getPaymentFee(decimal subtotal, decimal supportFee);
    public string getName();
}
