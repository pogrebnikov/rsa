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
            "Разрядность чисел не совпадает\n" + GetMessage(expectedNumbers, actualNumbers));
        for (var i = 0; i < expectedNumbers.Count; ++i)
            if (!expectedNumbers[i].Equals(actualNumbers[i]))
                Assert.AreEqual(expectedNumbers[i], actualNumbers[i],
                    "Ошибка в разряде: " + i + "\n" + GetMessage(expectedNumbers, actualNumbers));
    }

    private static string GetMessage(IList<int> expectedNumber, IList<int> actualNumber)
    {
        var message = string.Format("\nExpectedNumber[{0}]: ", expectedNumber.Count);
        for (var i = 0; i < expectedNumber.Count; ++i) message += expectedNumber[i] + ", ";

        message += "\n";
        message += string.Format("ActualNumber[{0}]: ", actualNumber.Count);
        for (var i = 0; i < actualNumber.Count; ++i) message += actualNumber[i] + ", ";

        message += "\n";
        return message;
    }
}