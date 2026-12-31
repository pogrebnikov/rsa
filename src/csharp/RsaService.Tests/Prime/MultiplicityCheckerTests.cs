using NUnit.Framework;
using RsaService.Arithmetic;
using RsaService.Prime;

namespace RsaService.Tests.Prime;

[TestFixture]
public class MultiplicityCheckerTests
{
    [Test]
    public void Check_MaxFactorIs4_NumberIs49()
    {
        var checker = new MultiplicityChecker(4);
        var number = BigInt.FromInt(49);
        Assert.IsFalse(checker.Check(number));
    }

    [Test]
    public void Check_MaxFactorIs2_NumberIs4()
    {
        var checker = new MultiplicityChecker(2);
        var number = BigInt.FromInt(4);
        Assert.IsTrue(checker.Check(number));
    }

    [Test]
    public void Check_MaxFactorIs3_NumberIs9()
    {
        var checker = new MultiplicityChecker(3);
        var number = BigInt.FromInt(9);
        Assert.IsTrue(checker.Check(number));
    }

    [Test]
    public void Check_MaxFactorIs2_NumberIs2()
    {
        var checker = new MultiplicityChecker(2);
        var number = BigInt.FromInt(2);
        Assert.IsFalse(checker.Check(number));
    }
}