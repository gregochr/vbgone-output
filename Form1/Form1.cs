public class Form1 : IForm1
{
    public int Sum(int value1, int value2) => value1 + value2;

    public int Difference(int value1, int value2) => value1 - value2;

    public int Product(int value1, int value2) => value1 * value2;

    public double Quotient(int value1, int value2)
    {
        if (value2 == 0) throw new DivideByZeroException("Cannot divide by zero.");
        return (double)value1 / value2;
    }

    public void Clear() { }
}