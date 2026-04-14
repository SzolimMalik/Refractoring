using System.Collections.Generic;

public class CalcCustomerRenewal : InvoiceCalculator
{
    decimal discount;
    decimal subtotal;
    decimal final;
    decimal supportFe;
    decimal paymentFee;
    decimal taxAmount;
    string notes;
    //List: customerType, loyalProgram, cahirDisc
    public CalcCustomerRenewal(List<DecisionMaker> discountStrategies, PaymentStrategy payMethod, decimal salary, SupportFeeType supportFee, TaxesLogic taxLogic, int loyalPoints, bool usePoints)
    {
        decimal helpSalary = salary;
        foreach(DecisionMaker strat in discountStrategies)
        {
            discount += strat.MakeDecision().calcDisc(salary);
            notes += strat.MakeDecision().getName();
        }
        if(usePoints && loyalPoints > 0)
        {
            int pointsToUse = loyalPoints > 200 ? 200 : loyalPoints;
            discount += pointsToUse;
            notes += $"loyalty points used: {pointsToUse}; ";
        }
        subtotal = salary - discount;
        supportFe = supportFee.getSupportFee();
        paymentFee = payMethod.getPaymentFee(subtotal, supportFee.getSupportFee());
        notes += payMethod.getName();
        
        decimal finalAmount = taxLogic.calcTaxes(subtotal, paymentFee, supportFe);
        taxAmount = taxLogic.getTaxAmount(subtotal, paymentFee, supportFe);
        if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }
        final = finalAmount;
        //discount = payMethod.getPaymentFee(chairDisc.calcDisc(loyalProg.calcDisc(customerType.calcDisc(salary))), supportFee);
    }
    public decimal getResult()
    {
        return final;
    }
    public string getNotes()
    {
        return notes;
    }
    public decimal getSupportFee()
    {
        return supportFe;
    }
    public decimal getPaymentFee()
    {
        return paymentFee;
    }
    public decimal getDiscount()
    {
        return discount;
    }
    public decimal getTax()
    {
        return taxAmount;
    }
}