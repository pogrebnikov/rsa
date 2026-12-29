using System.Text;
using NUnit.Framework;
using RsaService.Arithmetic;

namespace RsaService.Tests;

internal static class TestHelper
{
    public static void CheckNumber(BigInt bigInt, params int[] expectedNumbers)
    {
        CheckNumber(bigInt.Numbers, expectedNumbers);
    }

    private static void CheckNumber(IList<int> actualNumbers, IList<int> expectedNumbers)
    {
        Assert.AreEqual(expectedNumbers.Count, actualNumbers.Count,
            "The byte depth of the numbers does not match" + Environment.NewLine + GetMessage(expectedNumbers, actualNumbers));
        for (var i = 0; i < expectedNumbers.Count; ++i)
        {
            if (!expectedNumbers[i].Equals(actualNumbers[i]))
            {
                Assert.AreEqual(expectedNumbers[i], actualNumbers[i],
                    "Error in digit position number: " + i + Environment.NewLine + GetMessage(expectedNumbers, actualNumbers));
            }
        }
    }

    private static string GetMessage(IList<int> expectedNumber, IList<int> actualNumber)
    {
        var message = new StringBuilder($"ExpectedNumber[{expectedNumber.Count}]: ");
        message.AppendLine(string.Join(", ", expectedNumber));

        message.AppendLine();

        message.AppendLine($"ActualNumber[{actualNumber.Count}]: ");
        message.AppendLine(string.Join(", ", actualNumber));

        message.AppendLine();
        return message.ToString();
    }
}