using System.Text;
using NUnit.Framework;
using RsaService.Arithmetic;

namespace RsaService.Tests.Arithmetic;

[TestFixture]
public class BigIntBruteForceTests
{
    private static void CheckNumber(BigInt expectedBigInt, BigInt actualBigInt, int divisible, int divisor)
    {
        var expectedNumbers = expectedBigInt.Numbers;
        var actualNumbers = actualBigInt.Numbers;
        Assert.AreEqual(expectedBigInt.Digit, actualBigInt.Digit,
            "The byte depth of the numbers does not match" + Environment.NewLine + GetMessage(expectedNumbers, actualNumbers, divisible, divisor));
        for (var i = 0; i < expectedBigInt.Digit; ++i)
        {
            if (expectedNumbers[i] != actualNumbers[i])
            {
                Assert.AreEqual(expectedNumbers[i], actualNumbers[i],
                    "Error in digit position number: " + i + Environment.NewLine + GetMessage(expectedNumbers, actualNumbers, divisible, divisor));
            }
        }
    }

    private static string GetMessage(IList<int> expectedNumber, IList<int> actualNumber, int divisible, int divisor)
    {
        var message = new StringBuilder(divisible + " / " + divisor);
        message.AppendLine($"ExpectedNumber[{expectedNumber.Count}]: ");
        message.AppendLine(string.Join(", ", expectedNumber));

        message.AppendLine();

        message.AppendLine($"ActualNumber[{actualNumber.Count}]: ");
        message.AppendLine(string.Join(", ", actualNumber));

        message.AppendLine();
        return message.ToString();
    }

    [Test]
    public void Division()
    {
        for (var i = 1; i < 1000; ++i)
        {
            for (var j = 1; j < 1000; ++j)
            {
                var divisible = BigInt.FromInt(i);
                var divisor = BigInt.FromInt(j);
                var actual = divisible.Division(divisor);
                var expected = BigInt.FromInt(i / j);
                CheckNumber(expected, actual, i, j);
            }

            if (i % 100 == 0)
            {
                Console.Out.WriteLine(i.ToString());
            }
        }
    }
}