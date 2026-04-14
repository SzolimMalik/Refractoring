using System;

public class GetSupFeee
{
    string notes = "";
    public SupportFeeType GetPaymentStrategy(bool includePremiumSupport, string code)
    {
        if (includePremiumSupport)
            {
                if (code == "START")
                {
                    return new START();
                }
                else if (code == "PRO")
                {
                    return new PRO();
                }
                else if (code == "ENTERPRISE")
                {
                    return new ENTERPRISE();
                }

                notes += "premium support included; ";
            }   
            return new DEFAULT();    
    }
    public string getNotes()
    {
        return notes;
    }
}