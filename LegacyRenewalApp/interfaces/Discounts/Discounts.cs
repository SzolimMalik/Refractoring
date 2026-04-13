public class SilverDiscount: IDiscountStrategy
{
    string notes = "";
    public decimal calcDisc(decimal amnt)
    {
        notes = "silver discount; ";
        return amnt + amnt * 0.05m;
    }
    public string getName()
    {
        return notes;
    }
}

public class GoldDiscount: IDiscountStrategy
{
    string notes = "";
    public decimal calcDisc(decimal amnt)
    {
        notes = "gold discount; ";
        return amnt + amnt * 0.10m;
    }
    public string getName()
    {
        return notes;
    }
}

public class PlatinumDiscount: IDiscountStrategy
{
    string notes = "";
    public decimal calcDisc(decimal amnt)
    {
        notes = "platinum discount; ";
        return amnt + amnt * 0.15m;
    }
    public string getName()
    {
        return notes;
    }
}

public class EducationDiscount: IDiscountStrategy
{
    string notes = "";
    public decimal calcDisc(decimal amnt)
    {
        notes = "education discount; ";
        return amnt + amnt * 0.20m;
    }
    public string getName()
    {
        return notes;
    }
}

public class LongLoyalDiscount: IDiscountStrategy
{
    string notes = "";
    public decimal calcDisc(decimal amnt)
    {
        notes = "long-term loyalty discount; ";
        return amnt + amnt * 0.07m;
    }
    public string getName()
    {
        return notes;
    }
}

public class BasicLoyalDiscount: IDiscountStrategy
{
    string notes = "";
    public decimal calcDisc(decimal amnt)
    {
        notes = "basic loyalty discount; ";
        return amnt + amnt * 0.03m;
    }
    public string getName()
    {
        return notes;
    }
}

public class LargeSeatDiscount: IDiscountStrategy
{
    string notes = "";
    public decimal calcDisc(decimal amnt)
    {
        notes = "large team discount; ";
        return amnt + amnt * 0.12m;
    }
    public string getName()
    {
        return notes;
    }
}

public class MedSeatDiscount: IDiscountStrategy
{
    string notes = "";
    public decimal calcDisc(decimal amnt)
    {
        notes = "medium team discount; ";
        return amnt + amnt * 0.08m;
    }
    public string getName()
    {
        return notes;
    }
}

public class SmallSeatDiscount: IDiscountStrategy
{
    string notes = "";
    public decimal calcDisc(decimal amnt)
    {
        notes = "small team discount; ";
        return amnt + amnt * 0.04m;
    }
    public string getName()
    {
        return notes;
    }
}
public class NoDiscount: IDiscountStrategy
{
    string notes = "";
    public decimal calcDisc(decimal amnt)
    {
        notes = "no discount; ";
        return amnt;
    }
    public string getName()
    {
        return notes;
    }
}