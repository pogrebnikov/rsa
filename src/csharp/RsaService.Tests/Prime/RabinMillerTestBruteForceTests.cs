using NUnit.Framework;
using RsaService.Arithmetic;
using RsaService.Prime;

namespace RsaService.Tests.Prime;

[TestFixture]
public class RabinMillerTestBruteForceTests
{
    [Test]
    public void CheckPrimality_from_5_to_500()
    {
        for (var i = 5; i < 500; ++i)
        {
            var test = new RabinMillerTest(i - 2);
            var result = test.CheckPrimality(BigInt.FromInt(i));
            if (result != CheckPrimality(i))
            {
                Assert.Fail("Error: " + i);
            }
        }
    }

    private static bool CheckPrimality(int number)
    {
        for (var i = 2; i <= number / 2; ++i)
        {
            if (number % i == 0)
            {
                return false;
            }
        }

        return true;
    }
}