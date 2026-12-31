using NUnit.Framework;
using RsaService.Arithmetic;
using RsaService.Prime;

namespace RsaService.Tests.Prime;

[TestFixture]
public class RabinMillerTestTests
{
    [Test]
    public void CheckPrimality_witness_is_2_number_is_7()
    {
        var test = new RabinMillerTest(CreateNumber(2));
        var number = CreateNumber(7);
        Assert.IsTrue(test.CheckPrimality(number));
    }

    [Test]
    public void CheckPrimality_witness_is_3_number_is_7()
    {
        var test = new RabinMillerTest(CreateNumber(3));
        var number = CreateNumber(7);
        Assert.IsTrue(test.CheckPrimality(number));
    }

    [Test]
    public void CheckPrimality_witness_is_2_number_is_37()
    {
        var test = new RabinMillerTest(CreateNumber(2));
        var number = CreateNumber(37);
        Assert.IsTrue(test.CheckPrimality(number));
    }

    [Test]
    public void CheckPrimality_number_is_5()
    {
        var test = new RabinMillerTest(3);
        var number = CreateNumber(5);
        Assert.IsTrue(test.CheckPrimality(number));
    }

    [Test]
    public void CheckPrimality_number_is_5_with_witness_count_4()
    {
        var test = new RabinMillerTest(4);
        var number = CreateNumber(5);
        Assert.IsTrue(test.CheckPrimality(number));
    }

    [Test]
    public void CheckPrimality_number_is_6()
    {
        var test = new RabinMillerTest(4);
        var number = CreateNumber(6);
        Assert.IsFalse(test.CheckPrimality(number));
    }

    [Test]
    public void CheckPrimality_even_composite_with_valid_witness_is_false()
    {
        var test = new RabinMillerTest(CreateNumber(3));
        var number = CreateNumber(10);
        Assert.IsFalse(test.CheckPrimality(number));
    }

    [Test]
    public void CheckPrimality_number_is_257()
    {
        var test = new RabinMillerTest(255);
        var number = CreateNumber(1, 1);
        Assert.IsTrue(test.CheckPrimality(number));
    }

    [Test]
    public void CheckPrimality_number_is_449()
    {
        var test = new RabinMillerTest(447);
        var number = CreateNumber(193, 1);
        Assert.IsTrue(test.CheckPrimality(number));
    }

    private static BigInt CreateNumber(params int[] numbers)
    {
        return BigInt.FromBytes(numbers);
    }
}