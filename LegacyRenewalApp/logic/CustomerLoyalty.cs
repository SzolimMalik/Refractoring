using System;

public class CustomerLoyalDisc
{
    public IDiscountStrategy GetCustomerStrategy(int years)
    {

            if (years >= 5)
            {
                return new LongLoyalDiscount();
            }
            else if (years >= 2)
            {
                return new BasicLoyalDiscount();
            }
            return new NoDiscount();
    }
}