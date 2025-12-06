public class Coffee : IBeverage
{
    public double GetCost()
    {
        return 50.0;
    }

    public string GetDescription()
    {
        return "Coffee";
    }
}
