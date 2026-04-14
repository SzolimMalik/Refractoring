using System;

public class TaxesLogic
{
    TaxRates count;
    public TaxesLogic(string country)
    {
       if (country == "Poland")
            {
                count = new Pol();
            }
            else if (country == "Germany")
            {
                count = new Ger();
            }
            else if (country == "Czech Republic")
            {
                count = new Czeh();
            }
            else if (country == "Norway")
            {
                count = new Nor();
            } 
            count = new Unknown();
    }
    public TaxRates GetTaxRates()
    {
        return count;
    }
    public decimal getTaxAmount(decimal subtotal, decimal paymentFee, decimal supportFe)
    {
        decimal taxBase = subtotal + paymentFee + supportFe;
        return taxBase*count.getRate();
    }
    public decimal calcTaxes(decimal subtotal, decimal paymentFee, decimal supportFe)
    {
        decimal taxBase = subtotal + paymentFee + supportFe;
        return taxBase + taxBase*count.getRate();
    }
}