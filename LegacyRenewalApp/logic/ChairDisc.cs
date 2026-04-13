using System;

public class ChairDisc
{
    public IDiscountStrategy GetPaymentStrategy(int seatCount)
    {
        if (seatCount >= 50)
            {
                return new LargeSeatDiscount();
            }
            else if (seatCount >= 20)
            {
                return new MedSeatDiscount();
            }
            else if (seatCount >= 10)
            {
                return new SmallSeatDiscount();
            }
            return new NoDiscount();
    }
}