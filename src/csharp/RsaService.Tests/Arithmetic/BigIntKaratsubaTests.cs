using System.Numerics;
using NUnit.Framework;
using RsaService.Arithmetic;

namespace RsaService.Tests.Arithmetic;

[TestFixture]
public class BigIntKaratsubaTests
{
    [TestCase(32, 32)]
    [TestCase(33, 33)]
    [TestCase(32, 96)]
    [TestCase(96, 32)]
    [TestCase(33, 100)]
    [TestCase(64, 65)]
    [TestCase(127, 129)]
    [TestCase(256, 256)]
    [TestCase(257, 129)]
    public void Multiplication_LargeOperands_MatchesBigInteger(int leftLength, int rightLength)
    {
        var left = BigInt.FromBytes(CreateDigits(leftLength, 17));
        var right = BigInt.FromBytes(CreateDigits(rightLength, 91));
        var expected = ToBigInteger(left) * ToBigInteger(right);

        var actual = left.Multiplication(right);

        Assert.That(ToBigInteger(actual), Is.EqualTo(expected));
    }

    [Test]
    public void Multiplication_OperandsWithZeroHalves_MatchesBigInteger()
    {
        var leftDigits = CreateDigits(80, 17);
        var rightDigits = CreateDigits(97, 91);
        for (var i = 0; i < 40; ++i)
        {
            leftDigits[i] = 0;
        }

        for (var i = 0; i < 48; ++i)
        {
            rightDigits[i] = 0;
        }

        var left = BigInt.FromBytes(leftDigits);
        var right = BigInt.FromBytes(rightDigits);
        var expected = ToBigInteger(left) * ToBigInteger(right);

        var actual = left.Multiplication(right);

        Assert.That(ToBigInteger(actual), Is.EqualTo(expected));
    }

    [TestCase(33)]
    [TestCase(128)]
    [TestCase(257)]
    public void Square_LargeOperand_MatchesBigInteger(int length)
    {
        var value = BigInt.FromBytes(CreateDigits(length, 29));
        var expected = ToBigInteger(value);
        expected *= expected;

        var actual = value.Square();

        Assert.That(ToBigInteger(actual), Is.EqualTo(expected));
    }

    [Test]
    public void Square_LargeOperandWithZeroLowHalf_MatchesBigInteger()
    {
        var digits = CreateDigits(80, 29);
        for (var i = 0; i < 40; ++i)
        {
            digits[i] = 0;
        }

        var value = BigInt.FromBytes(digits);
        var expected = ToBigInteger(value);
        expected *= expected;

        var actual = value.Square();

        Assert.That(ToBigInteger(actual), Is.EqualTo(expected));
    }

    private static int[] CreateDigits(int length, int seed)
    {
        var digits = new int[length];
        for (var i = 0; i < length; ++i)
        {
            digits[i] = (seed + i * 53) % 256;
        }

        digits[^1] = 255;
        return digits;
    }

    private static BigInteger ToBigInteger(BigInt value)
    {
        var result = BigInteger.Zero;
        for (var i = value.Numbers.Count - 1; i >= 0; --i)
        {
            result = (result << 8) + value.Numbers[i];
        }

        return result;
    }
}