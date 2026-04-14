using System;
using LegacyRenewalApp;

public class CustomerDecisionMaker : DecisionMaker
{
    IDiscountStrategy strat;
    public CustomerDecisionMaker(string customerType, bool eligible)
    {
        if (customerType == "Silver")
            {
                strat = new SilverDiscount();
            }
            else if (customerType == "Gold")
            {
                strat = new GoldDiscount();
            }
            else if (customerType == "Platinum")
            {
                strat = new PlatinumDiscount();
            }
            else if (customerType == "Education" && eligible)
            {
                strat = new EducationDiscount();
            }
        strat = new NoDiscount(); 
    }
    public IDiscountStrategy MakeDecision()
    {
        return strat;
    }
}