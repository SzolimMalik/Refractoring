using System;

public class CustomerDecisionMaker
{
    public IDiscountStrategy GetCustomerStrategy(string customerType, bool eligible)
    {
        if (customerType == "Silver")
            {
                return new SilverDiscount();
            }
            else if (customerType == "Gold")
            {
                return new GoldDiscount();
            }
            else if (customerType == "Platinum")
            {
                return new PlatinumDiscount();
            }
            else if (customerType == "Education" && eligible)
            {
                return new EducationDiscount();
            }
        return new NoDiscount();        
    }
}