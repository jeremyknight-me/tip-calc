using JK.TipCalc.Calculator;

namespace JK.TipCalc.Tests.Calculator;

public class TipTests
{
    public static TheoryData<decimal, int, decimal, decimal> MealValues => new()
    {
        { 2.0m, 20, 10.0m, 0m },
        { 20.0m, 20, 100m, 0m },
        { 20.0m, 20, 50.0m, 50.0m }
    };

    public static TheoryData<decimal, decimal, decimal> RoundDownValues => new()
    {
        { 0.3m, 6.0m, 5.70m },
        { 2.79m, 18.0m, 15.21m }
    };

    public static TheoryData<decimal, decimal, decimal> RoundUpValues => new()
    {
        { 1.3m, 7.0m, 5.70m },
        { 3.79m, 19.0m, 15.21m }
    };

    [Theory]
    [MemberData(nameof(MealValues))]
    public void SetMealValues_Theories(decimal expected, int percent, decimal amount, decimal discount)
    {
        var sut = Tip.Create(percent);
        sut.SetMealValues(amount, discount);
        Assert.Equal(expected, sut.TipAmount);
    }

    [Theory]
    [MemberData(nameof(RoundDownValues))]
    public void RoundDown_Theories(decimal expectedTip, decimal expectedTotal, decimal amount)
    {
        var sut = Tip.Create(20);
        sut.SetMealValues(amount, 0);
        sut.RoundDown();
        Assert.Equal(expectedTip, sut.TipAmount);
        Assert.Equal(expectedTotal, sut.Total);
    }

    [Theory]
    [MemberData(nameof(RoundUpValues))]
    public void RoundUp_Theories(decimal expectedTip, decimal expectedTotal, decimal amount)
    {
        var sut = Tip.Create(20);
        sut.SetMealValues(amount, 0);
        sut.RoundUp();
        Assert.Equal(expectedTip, sut.TipAmount);
        Assert.Equal(expectedTotal, sut.Total);
    }
}
