
public class START : SupportFeeType {
    public decimal getSupportFee()
    {
        return 250m;
    }
}
public class PRO : SupportFeeType {
    public decimal getSupportFee()
    {
        return 400m;
    }
}
public class ENTERPRISE : SupportFeeType {
    public decimal getSupportFee()
    {
        return 700m;
    }
}
public class DEFAULT : SupportFeeType
{
    public decimal getSupportFee()
    {
        return 0m;
    }
}