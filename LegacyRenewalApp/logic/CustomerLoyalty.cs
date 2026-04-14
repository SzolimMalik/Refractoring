using System;

public class CustomerLoyalDisc : DecisionMaker
{
    IDiscountStrategy strat;
    public CustomerLoyalDisc(int years)
    {
        if (years >= 5)
            {
                strat = new LongLoyalDiscount();
            }
            else if (years >= 2)
            {
                strat = new BasicLoyalDiscount();
            }
            strat = new NoDiscount();
    }
    public IDiscountStrategy MakeDecision()
    {
        return strat;
    }
}