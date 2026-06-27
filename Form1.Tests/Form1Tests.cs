using NUnit.Framework;

[TestFixture]
public class Form1Tests
{
    private IForm1 _sut;

    [SetUp]
    public void SetUp()
    {
        _sut = new Form1();
    }

    // Sum Tests
    [Test]
    public void Sum_TwoPositiveIntegers_ReturnsCorrectSum()
    {
        int result = _sut.Sum(3, 5);
        Assert.That(result, Is.EqualTo(8));
    }

    [Test]
    public void Sum_TwoNegativeIntegers_ReturnsCorrectSum()
    {
        int result = _sut.Sum(-4, -6);
        Assert.That(result, Is.EqualTo(-10));
    }

    [Test]
    public void Sum_PositiveAndNegativeInteger_ReturnsCorrectSum()
    {
        int result = _sut.Sum(10, -3);
        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public void Sum_ZeroAndPositive_ReturnsPositive()
    {
        int result = _sut.Sum(0, 7);
        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public void Sum_ZeroAndZero_ReturnsZero()
    {
        int result = _sut.Sum(0, 0);
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Sum_ZeroAndNegative_ReturnsNegative()
    {
        int result = _sut.Sum(0, -5);
        Assert.That(result, Is.EqualTo(-5));
    }

    [Test]
    public void Sum_LargePositiveIntegers_ReturnsCorrectSum()
    {
        int result = _sut.Sum(1000000, 2000000);
        Assert.That(result, Is.EqualTo(3000000));
    }

    [Test]
    public void Sum_MaxAndMinInt_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => _sut.Sum(int.MaxValue, int.MinValue));
    }

    [Test]
    public void Sum_MaxAndMinInt_ReturnsMinusOne()
    {
        int result = _sut.Sum(int.MaxValue, int.MinValue);
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void Sum_NegativeAndZero_ReturnsNegative()
    {
        int result = _sut.Sum(-9, 0);
        Assert.That(result, Is.EqualTo(-9));
    }

    // Difference Tests
    [Test]
    public void Difference_TwoPositiveIntegers_ReturnsCorrectDifference()
    {
        int result = _sut.Difference(10, 4);
        Assert.That(result, Is.EqualTo(6));
    }

    [Test]
    public void Difference_TwoNegativeIntegers_ReturnsCorrectDifference()
    {
        int result = _sut.Difference(-3, -7);
        Assert.That(result, Is.EqualTo(4));
    }

    [Test]
    public void Difference_PositiveAndNegative_ReturnsCorrectDifference()
    {
        int result = _sut.Difference(5, -3);
        Assert.That(result, Is.EqualTo(8));
    }

    [Test]
    public void Difference_NegativeAndPositive_ReturnsCorrectDifference()
    {
        int result = _sut.Difference(-5, 3);
        Assert.That(result, Is.EqualTo(-8));
    }

    [Test]
    public void Difference_ZeroAndZero_ReturnsZero()
    {
        int result = _sut.Difference(0, 0);
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Difference_SameValue_ReturnsZero()
    {
        int result = _sut.Difference(7, 7);
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Difference_ZeroAndPositive_ReturnsNegative()
    {
        int result = _sut.Difference(0, 5);
        Assert.That(result, Is.EqualTo(-5));
    }

    [Test]
    public void Difference_PositiveAndZero_ReturnsPositive()
    {
        int result = _sut.Difference(5, 0);
        Assert.That(result, Is.EqualTo(5));
    }

    [Test]
    public void Difference_LargeIntegers_ReturnsCorrectDifference()
    {
        int result = _sut.Difference(1000000, 999999);
        Assert.That(result, Is.EqualTo(1));
    }

    [Test]
    public void Difference_SmallFromLarge_ReturnsNegativeDifference()
    {
        int result = _sut.Difference(3, 10);
        Assert.That(result, Is.EqualTo(-7));
    }

    // Product Tests
    [Test]
    public void Product_TwoPositiveIntegers_ReturnsCorrectProduct()
    {
        int result = _sut.Product(4, 5);
        Assert.That(result, Is.EqualTo(20));
    }

    [Test]
    public void Product_TwoNegativeIntegers_ReturnsPositiveProduct()
    {
        int result = _sut.Product(-3, -4);
        Assert.That(result, Is.EqualTo(12));
    }

    [Test]
    public void Product_PositiveAndNegative_ReturnsNegativeProduct()
    {
        int result = _sut.Product(6, -2);
        Assert.That(result, Is.EqualTo(-12));
    }

    [Test]
    public void Product_NegativeAndPositive_ReturnsNegativeProduct()
    {
        int result = _sut.Product(-5, 3);
        Assert.That(result, Is.EqualTo(-15));
    }

    [Test]
    public void Product_AnyNumberAndZero_ReturnsZero()
    {
        int result = _sut.Product(99, 0);
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Product_ZeroAndAnyNumber_ReturnsZero()
    {
        int result = _sut.Product(0, 42);
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Product_ZeroAndZero_ReturnsZero()
    {
        int result = _sut.Product(0, 0);
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Product_OneAndAnyNumber_ReturnsSameNumber()
    {
        int result = _sut.Product(1, 13);
        Assert.That(result, Is.EqualTo(13));
    }

    [Test]
    public void Product_NegativeOneAndPositive_ReturnsNegative()
    {
        int result = _sut.Product(-1, 8);
        Assert.That(result, Is.EqualTo(-8));
    }

    [Test]
    public void Product_LargeIntegers_ReturnsCorrectProduct()
    {
        int result = _sut.Product(1000, 2000);
        Assert.That(result, Is.EqualTo(2000000));
    }

    // Quotient Tests
    [Test]
    public void Quotient_TwoPositiveIntegers_ReturnsCorrectQuotient()
    {
        double result = _sut.Quotient(10, 2);
        Assert.That(result, Is.EqualTo(5.0));
    }

    [Test]
    public void Quotient_NonDivisibleIntegers_ReturnsDecimalResult()
    {
        double result = _sut.Quotient(7, 2);
        Assert.That(result, Is.EqualTo(3.5));
    }

    [Test]
    public void Quotient_TwoNegativeIntegers_ReturnsPositiveQuotient()
    {
        double result = _sut.Quotient(-8, -4);
        Assert.That(result, Is.EqualTo(2.0));
    }

    [Test]
    public void Quotient_PositiveAndNegative_ReturnsNegativeQuotient()
    {
        double result = _sut.Quotient(9, -3);
        Assert.That(result, Is.EqualTo(-3.0));
    }

    [Test]
    public void Quotient_NegativeAndPositive_ReturnsNegativeQuotient()
    {
        double result = _sut.Quotient(-9, 3);
        Assert.That(result, Is.EqualTo(-3.0));
    }

    [Test]
    public void Quotient_ZeroAsNumerator_ReturnsZero()
    {
        double result = _sut.Quotient(0, 5);
        Assert.That(result, Is.EqualTo(0.0));
    }

    [Test]
    public void Quotient_DivideByZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => _sut.Quotient(10, 0));
    }

    [Test]
    public void Quotient_ZeroDividedByZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => _sut.Quotient(0, 0));
    }

    [Test]
    public void Quotient_NegativeDividedByZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => _sut.Quotient(-5, 0));
    }

    [Test]
    public void Quotient_OneAndOne_ReturnsOne()
    {
        double result = _sut.Quotient(1, 1);
        Assert.That(result, Is.EqualTo(1.0));
    }

    [Test]
    public void Quotient_LargeNumberDividedByOne_ReturnsSameNumber()
    {
        double result = _sut.Quotient(100000, 1);
        Assert.That(result, Is.EqualTo(100000.0));
    }

    [Test]
    public void Quotient_SmallerByLarger_ReturnsFractionalResult()
    {
        double result = _sut.Quotient(1, 4);
        Assert.That(result, Is.EqualTo(0.25));
    }

    // Clear Tests
    [Test]
    public void Clear_WhenCalled_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => _sut.Clear());
    }

    [Test]
    public void Clear_CalledMultipleTimes_DoesNotThrow()
    {
        Assert.DoesNotThrow(() =>
        {
            _sut.Clear();
            _sut.Clear();
            _sut.Clear();
        });
    }

    [Test]
    public void Clear_CalledAfterOperations_DoesNotThrow()
    {
        _sut.Sum(5, 3);
        _sut.Difference(10, 4);
        _sut.Product(2, 6);
        _sut.Quotient(8, 2);
        Assert.DoesNotThrow(() => _sut.Clear());
    }

    [Test]
    public void Clear_CalledBeforeAnyOperation_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => _sut.Clear());
    }

    // Integration-style Tests
    [Test]
    public void Sum_ThenDifference_BothReturnCorrectResults()
    {
        int sumResult = _sut.Sum(10, 5);
        int diffResult = _sut.Difference(10, 5);
        Assert.That(sumResult, Is.EqualTo(15));
        Assert.That(diffResult, Is.EqualTo(5));
    }

    [Test]
    public void Product_ThenQuotient_BothReturnCorrectResults()
    {
        int productResult = _sut.Product(6, 4);
        double quotientResult = _sut.Quotient(6, 4);
        Assert.That(productResult, Is.EqualTo(24));
        Assert.That(quotientResult, Is.EqualTo(1.5));
    }

    [Test]
    public void AllOperations_WithSameInputs_ReturnIndependentResults()
    {
        int sumResult = _sut.Sum(8, 4);
        int diffResult = _sut.Difference(8, 4);
        int productResult = _sut.Product(8, 4);
        double quotientResult = _sut.Quotient(8, 4);

        Assert.That(sumResult, Is.EqualTo(12));
        Assert.That(diffResult, Is.EqualTo(4));
        Assert.That(productResult, Is.EqualTo(32));
        Assert.That(quotientResult, Is.EqualTo(2.0));
    }
}