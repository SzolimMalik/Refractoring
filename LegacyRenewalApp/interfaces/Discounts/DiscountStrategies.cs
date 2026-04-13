using System.Diagnostics.Contracts;

public interface IDiscountStrategy
{
    decimal calcDisc(decimal amnt);
    string getName();
}