using System;

public class ChairDisc : DecisionMaker
{
    IDiscountStrategy strat;
    public ChairDisc(int seatCount)
    {
        if (seatCount >= 50)
            {
                strat = new LargeSeatDiscount();
            }
            else if (seatCount >= 20)
            {
                strat = new MedSeatDiscount();
            }
            else if (seatCount >= 10)
            {
                strat = new SmallSeatDiscount();
            }
            strat = new NoDiscount();
    }
    public IDiscountStrategy MakeDecision()
    {
        return strat;
    }
}