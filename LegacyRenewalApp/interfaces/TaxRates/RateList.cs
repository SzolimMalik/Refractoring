
public class Pol : TaxRates {
    public decimal getRate()
    {
        return 0.23m;
    }
}
public class Ger : TaxRates {
    public decimal getRate()
    {
        return 0.19m;
    }
}
public class Czeh : TaxRates {
    public decimal getRate()
    {
        return 0.21m;
    }
}
public class Nor : TaxRates {
    public decimal getRate()
    {
        return 0.25m;
    }
}
public class Unknown : TaxRates
{
    public decimal getRate()
    {
        return 0m;
    }
}