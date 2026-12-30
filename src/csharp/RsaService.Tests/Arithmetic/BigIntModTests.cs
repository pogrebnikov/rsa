using NUnit.Framework;
using RsaService.Arithmetic;

namespace RsaService.Tests.Arithmetic;

[TestFixture]
public class BigIntModTests
{
    [Test]
    public void Power_ModulusIsZero_ThrowsDivideByZeroException()
    {
        var foundation = BigInt.FromBytes([0]);
        var bigInt = BigInt.FromBytes([5]);
        var degree = BigInt.FromBytes([3]);
        Assert.Throws(typeof(DivideByZeroException), () => bigInt.Power(degree, foundation));
    }

    [Test]
    public void Power_ZeroBase_ReturnsZero()
    {
        var foundation = BigInt.FromBytes([25]);
        var bigInt = BigInt.FromBytes([0]);
        var degree = BigInt.FromBytes([3]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 0);
    }

    [Test]
    public void Power_Base5Exponent3Modulo10_Returns5()
    {
        var foundation = BigInt.FromBytes([10]);
        var bigInt = BigInt.FromBytes([5]);
        var degree = BigInt.FromBytes([3]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 5);
    }

    [Test]
    public void Power_Base5Exponent3Modulo25_Returns0()
    {
        var foundation = BigInt.FromBytes([25]);
        var bigInt = BigInt.FromBytes([5]);
        var degree = BigInt.FromBytes([3]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 0);
    }

    [Test]
    public void Power_Base256Exponent2Modulo403_Returns250()
    {
        var foundation = BigInt.FromBytes([147, 1]);
        var bigInt = BigInt.FromBytes([0, 1]);
        var degree = BigInt.FromBytes([2]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 250);
    }

    [Test]
    public void Power_Base256Exponent1Modulo403_Returns256()
    {
        var foundation = BigInt.FromBytes([147, 1]);
        var bigInt = BigInt.FromBytes([0, 1]);
        var degree = BigInt.FromBytes([1]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 0, 1);
    }

    [Test]
    public void Power_Base692Exponent1Modulo403_Returns289()
    {
        var foundation = BigInt.FromBytes([147, 1]); // 403
        var bigInt = BigInt.FromBytes([180, 2]);
        var degree = BigInt.FromBytes([1]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 33, 1);
    }

    [Test]
    public void PowerWithBitExponent_ModulusIsZero_ThrowsDivideByZeroException()
    {
        var bigInt = BigInt.FromBytes([5]);
        var degree = new[] { true, true };
        var foundation = BigInt.FromBytes([0]);
        Assert.Throws(typeof(DivideByZeroException), () => bigInt.Power(degree, foundation));
    }

    [Test]
    public void PowerWithBitExponent_ZeroBase_ReturnsZero()
    {
        var bigInt = BigInt.FromBytes([0]);
        var degree = new[] { true, true };
        var foundation = BigInt.FromBytes([25]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 0);
    }

    [Test]
    public void PowerWithBitExponent_Base5Exponent3Modulo10_Returns5()
    {
        var bigInt = BigInt.FromBytes([5]);
        var degree = new[] { true, true };
        var foundation = BigInt.FromBytes([10]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 5);
    }

    [Test]
    public void PowerWithBitExponent_Base5Exponent3Modulo25_Returns0()
    {
        var bigInt = BigInt.FromBytes([5]);
        var degree = new[] { true, true };
        var foundation = BigInt.FromBytes([25]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 0);
    }

    [Test]
    public void PowerWithBitExponent_Base256Exponent2Modulo403_Returns250()
    {
        var bigInt = BigInt.FromBytes([0, 1]);
        var degree = new[] { false, true };
        var foundation = BigInt.FromBytes([147, 1]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 250);
    }

    [Test]
    public void PowerWithBitExponent_Base256Exponent1Modulo403_Returns256()
    {
        var bigInt = BigInt.FromBytes([0, 1]);
        var degree = new[] { true };
        var foundation = BigInt.FromBytes([147, 1]);
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 0, 1);
    }

    [Test]
    public void PowerWithBitExponent_Base692Exponent1Modulo403_Returns289()
    {
        var bigInt = BigInt.FromBytes([180, 2]);
        var degree = new[] { true };
        var foundation = BigInt.FromBytes([147, 1]); // 403 in the decimal numeral system
        var result = bigInt.Power(degree, foundation);
        CheckNumber(result, 33, 1);
    }

    private static void CheckNumber(BigInt bigInt, params int[] expectedNumbers)
    {
        var numbers = bigInt.Numbers;
        Assert.AreEqual(expectedNumbers.Length, numbers.Count, "The byte depth of the numbers does not match");
        for (var i = 0; i < expectedNumbers.Length; ++i)
        {
            Assert.AreEqual(expectedNumbers[i], numbers[i], "Error in digit position number: " + i);
        }
    }
}