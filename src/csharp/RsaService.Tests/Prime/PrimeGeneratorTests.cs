using NUnit.Framework;
using RsaService.Arithmetic;
using RsaService.Prime;

namespace RsaService.Tests.Prime;

[TestFixture]
public class PrimeGeneratorTests
{
    [Test]
    public void GenerateFrom_NumberIsEven()
    {
        var generator = new PrimeGenerator(new RabinMillerTest(BigInt.FromBytes([2])));
        var number = BigInt.FromBytes([14]);
        var simple = generator.GenerateFrom(number);
        CheckNumber(simple, 17);
    }

    [Test]
    public void GenerateFrom_StartNumberIs15()
    {
        var generator = new PrimeGenerator(new RabinMillerTest(CreateWitnesses(2, 14)));
        var number = BigInt.FromBytes([15]);
        var simple = generator.GenerateFrom(number);
        CheckNumber(simple, 17);
    }

    [Test]
    public void GenerateFrom_StartNumberIs45()
    {
        var generator = new PrimeGenerator(new RabinMillerTest(CreateWitnesses(2, 44)));
        var number = BigInt.FromBytes([45]);
        var simple = generator.GenerateFrom(number);
        CheckNumber(simple, 47);
    }

    [Test]
    public void GenerateFrom_StartNumberIs133()
    {
        var generator = new PrimeGenerator(new RabinMillerTest(CreateWitnesses(2, 132)));
        var number = BigInt.FromBytes([133]);
        var simple = generator.GenerateFrom(number);
        CheckNumber(simple, 137);
    }

    private static void CheckNumber(BigInt number, params int[] expectedNumbers)
    {
        var numbers = number.Numbers;
        Assert.AreEqual(expectedNumbers.Length, numbers.Count, "The byte depth of the numbers does not match");
        for (var i = 0; i < expectedNumbers.Length; ++i)
        {
            Assert.AreEqual(expectedNumbers[i], numbers[i], "Error in digit position number :" + i);
        }
    }

    private static BigInt[] CreateWitnesses(int first, int last)
    {
        var witnesses = new BigInt[last - first];
        for (var i = 0; i < witnesses.Length; ++i)
        {
            witnesses[i] = BigInt.FromInt(i + first);
        }

        return witnesses;
    }
}