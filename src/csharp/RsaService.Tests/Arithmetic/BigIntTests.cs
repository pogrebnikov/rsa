using NUnit.Framework;
using RsaService.Arithmetic;

namespace RsaService.Tests.Arithmetic;

[TestFixture]
public class BigIntTests
{
    [Test]
    public void FromBytes_SourceArrayMutated_NumberIsUnchanged()
    {
        var numbers = new[] { 1, 2, 3 };
        var bigInt = BigInt.FromBytes(numbers);
        numbers[0] = 4;
        CheckNumber(bigInt, 1, 2, 3);
    }

    [Test]
    public void FromBytes_EmptyInput_ThrowsArgumentException()
    {
        Assert.Throws(typeof(ArgumentException), () => BigInt.FromBytes(Array.Empty<int>()));
    }

    [Test]
    public void FromBytes_TwoZeroDigits_ThrowsArgumentException()
    {
        Assert.Throws(typeof(ArgumentException), () => CreateNumber(0, 0));
    }

    [Test]
    public void Addition_1Plus10_Returns11()
    {
        var first = CreateNumber(1);
        var second = CreateNumber(10);
        var result = first.Addition(second);
        CheckNumber(result, 11);
    }

    [Test]
    public void Addition_255Plus1_Returns256()
    {
        var first = CreateNumber(255);
        var second = CreateNumber(1);
        var result = first.Addition(second);
        CheckNumber(result, 0, 1);
    }

    [Test]
    public void Addition_12810Plus60_Returns12870()
    {
        var first = CreateNumber(10, 50); // 12810
        var second = CreateNumber(60);
        var result = first.Addition(second);
        CheckNumber(result, 70, 50);
    }

    [Test]
    public void Addition_65535Plus257_Returns65792()
    {
        var first = CreateNumber(255, 255); // 65535
        var second = CreateNumber(1, 1); // 257
        var result = first.Addition(second);
        CheckNumber(result, 0, 1, 1);
    }

    [Test]
    public void Addition_255Plus655617_Returns655872()
    {
        var first = CreateNumber(255);
        var second = CreateNumber(1, 1, 10); // 655617
        var result = first.Addition(second);
        CheckNumber(result, 0, 2, 10);
    }

    [Test]
    public void Addition_12445656Plus14472691_Returns26918347()
    {
        var first = CreateNumber(216, 231, 189); // 12445656
        var second = CreateNumber(243, 213, 220); // 14472691
        var result = first.Addition(second);
        CheckNumber(result, 203, 189, 154, 1);
    }

    [Test]
    public void Subtraction_2Minus1_Returns1()
    {
        var first = CreateNumber(2);
        var second = CreateNumber(1);
        var result = first.Subtraction(second);
        CheckNumber(result, 1);
    }

    [Test]
    public void Subtraction_ResultWouldBeNegative_ReturnsZero()
    {
        var first = CreateNumber(2);
        var second = CreateNumber(10);
        var result = first.Subtraction(second);
        CheckNumber(result, 0);
    }

    [Test]
    public void Subtraction_EqualNumbers_ReturnsZero()
    {
        var first = CreateNumber(10, 45);
        var second = CreateNumber(10, 45);
        var result = first.Subtraction(second);
        CheckNumber(result, 0);
    }

    [Test]
    public void Subtraction_256Minus50_Returns206()
    {
        var first = CreateNumber(0, 1);
        var second = CreateNumber(50);
        var result = first.Subtraction(second);
        CheckNumber(result, 206);
    }

    [Test]
    public void Subtraction_460804Minus1025_Returns459779()
    {
        var first = CreateNumber(4, 8, 7);
        var second = CreateNumber(1, 4);
        var result = first.Subtraction(second);
        CheckNumber(result, 3, 4, 7);
    }

    [Test]
    public void Subtraction_460804Minus2310_Returns458494()
    {
        var first = CreateNumber(4, 8, 7);
        var second = CreateNumber(6, 9);
        var result = first.Subtraction(second);
        CheckNumber(result, 254, 254, 6);
    }

    [Test]
    public void Subtraction_117835025Minus117835014_Returns11()
    {
        var first = CreateNumber(17, 5, 6, 7);
        var second = CreateNumber(6, 5, 6, 7);
        var result = first.Subtraction(second);
        CheckNumber(result, 11);
    }

    [Test]
    public void Subtraction_65536Minus2_Returns65534()
    {
        var first = CreateNumber(0, 0, 1);
        var second = CreateNumber(2);
        var result = first.Subtraction(second);
        CheckNumber(result, 254, 255);
    }

    [Test]
    public void Increment_1_Becomes2()
    {
        var bigInt = CreateNumber(1);
        bigInt.Increment();
        CheckNumber(bigInt, 2);
    }

    [Test]
    public void Increment_255_Becomes256()
    {
        var bigInt = CreateNumber(255);
        bigInt.Increment();
        CheckNumber(bigInt, 0, 1);
    }

    [Test]
    public void Increment_65535_Becomes65536()
    {
        var bigInt = CreateNumber(255, 255);
        bigInt.Increment();
        CheckNumber(bigInt, 0, 0, 1);
    }

    [Test]
    public void Increment_16777215_Becomes16777216()
    {
        var bigInt = CreateNumber(255, 255, 255);
        bigInt.Increment();
        CheckNumber(bigInt, 0, 0, 0, 1);
    }

    [Test]
    public void Increment_2815_Becomes2816()
    {
        var bigInt = CreateNumber(255, 10);
        bigInt.Increment();
        CheckNumber(bigInt, 0, 11);
    }

    [Test]
    public void Decrement_2_Becomes1()
    {
        var bigInt = CreateNumber(2);
        bigInt.Decrement();
        CheckNumber(bigInt, 1);
    }

    [Test]
    public void Decrement_256_Becomes255()
    {
        var bigInt = CreateNumber(0, 1);
        bigInt.Decrement();
        CheckNumber(bigInt, 255);
    }

    [Test]
    public void Decrement_1815_Becomes1814()
    {
        var bigInt = CreateNumber(23, 7);
        bigInt.Decrement();
        CheckNumber(bigInt, 22, 7);
    }

    [Test]
    public void Decrement_65536_Becomes65535()
    {
        var bigInt = CreateNumber(0, 0, 1);
        bigInt.Decrement();
        CheckNumber(bigInt, 255, 255);
    }

    [Test]
    public void Decrement_66560_Becomes66559()
    {
        var bigInt = CreateNumber(0, 4, 1);
        bigInt.Decrement();
        CheckNumber(bigInt, 255, 3, 1);
    }

    [Test]
    public void Multiplication_1802Times773_Returns1392946()
    {
        var first = CreateNumber(10, 7);
        var second = CreateNumber(5, 3);
        var result = first.Multiplication(second);
        CheckNumber(result, 50, 65, 21);
    }

    [Test]
    public void Multiplication_1802Times255_Returns459510()
    {
        var first = CreateNumber(10, 7);
        var second = CreateNumber(255);
        var result = first.Multiplication(second);
        CheckNumber(result, 246, 2, 7);
    }

    [Test]
    public void Multiplication_65535Times65535_Returns4294836225()
    {
        var first = CreateNumber(255, 255);
        var second = CreateNumber(255, 255);
        var result = first.Multiplication(second);
        CheckNumber(result, 1, 0, 254, 255);
    }

    [Test]
    public void Multiplication_ZeroTimes1544_ReturnsZero()
    {
        var first = CreateNumber(0);
        var second = CreateNumber(8, 6);
        var result = first.Multiplication(second);
        CheckNumber(result, 0);
    }

    [Test]
    public void Multiplication_14350TimesZero_ReturnsZero()
    {
        var first = CreateNumber(14, 56);
        var second = CreateNumber(0);
        var result = first.Multiplication(second);
        CheckNumber(result, 0);
    }

    [Test]
    public void Multiplication_MultiDigitNumberTimesOne_ReturnsNumber()
    {
        var first = CreateNumber(12, 6, 9, 4);
        var second = CreateNumber(1);
        var result = first.Multiplication(second);
        CheckNumber(result, 12, 6, 9, 4);
    }

    [Test]
    public void Multiplication_OneTimesMultiDigitNumber_ReturnsNumber()
    {
        var first = CreateNumber(1);
        var second = CreateNumber(12, 6, 9, 4);
        var result = first.Multiplication(second);
        CheckNumber(result, 12, 6, 9, 4);
    }

    [Test]
    public void Multiplication_572Times778_Returns445016()
    {
        var first = CreateNumber(60, 2);
        var second = CreateNumber(10, 3);
        var result = first.Multiplication(second);
        CheckNumber(result, 88, 202, 6);
    }

    [Test]
    public void Multiplication_ZeroTimesZero_ReturnsZero()
    {
        var first = CreateNumber(0);
        var second = CreateNumber(0);
        var result = first.Multiplication(second);
        CheckNumber(result, 0);
    }

    [Test]
    public void Division_ByZero_ThrowsDivideByZeroException()
    {
        var bigInt = CreateNumber(10);
        var divisor = CreateNumber(0);
        Assert.Throws(typeof(DivideByZeroException), () => bigInt.Division(divisor));
    }

    [Test]
    public void Division_10By2_Returns5AndLeavesOperandsUnchanged()
    {
        var divisible = CreateNumber(10);
        var divisor = CreateNumber(2);
        var result = divisible.Division(divisor);
        CheckNumber(result, 5);
        CheckNumber(divisible, 10);
        CheckNumber(divisor, 2);
    }

    [Test]
    public void Division_ByOne_ReturnsDividend()
    {
        var divisible = CreateNumber(67, 23);
        var divisor = CreateNumber(1);
        var result = divisible.Division(divisor);
        CheckNumber(result, 67, 23);
    }

    [Test]
    public void Division_31By4_Returns7()
    {
        var divisible = CreateNumber(31);
        var divisor = CreateNumber(4);
        var result = divisible.Division(divisor);
        CheckNumber(result, 7);
    }

    [Test]
    public void Division_97By150_ReturnsZero()
    {
        var divisible = CreateNumber(97);
        var divisor = CreateNumber(150);
        var result = divisible.Division(divisor);
        CheckNumber(result, 0);
    }

    [Test]
    public void Division_EqualNumbers_ReturnsOne()
    {
        var divisible = CreateNumber(47, 92);
        var divisor = CreateNumber(47, 92);
        var result = divisible.Division(divisor);
        CheckNumber(result, 1);
    }

    [Test]
    public void Division_256By3_Returns85()
    {
        var divisible = CreateNumber(0, 1);
        var divisor = CreateNumber(3);
        var result = divisible.Division(divisor);
        CheckNumber(result, 85);
    }

    [Test]
    public void Division_512By2_Returns256()
    {
        var divisible = CreateNumber(0, 2);
        var divisor = CreateNumber(2);
        var result = divisible.Division(divisor);
        CheckNumber(result, 0, 1);
    }

    [Test]
    public void Division_4993301By2820_Returns1770()
    {
        var divisible = CreateNumber(21, 49, 76);
        var divisor = CreateNumber(4, 11);
        var result = divisible.Division(divisor);
        CheckNumber(result, 234, 6);
    }

    [Test]
    public void Division_65280By15_Returns4352()
    {
        var divisible = CreateNumber(0, 255);
        var divisor = CreateNumber(15);
        var result = divisible.Division(divisor);
        CheckNumber(result, 0, 17);
    }

    [Test]
    public void Division_4278190080By15_Returns285212672()
    {
        var divisible = CreateNumber(0, 0, 0, 255);
        var divisor = CreateNumber(15);
        var result = divisible.Division(divisor);
        CheckNumber(result, 0, 0, 0, 17);
    }

    [Test]
    public void Division_65536By256_Returns256()
    {
        var divisible = CreateNumber(0, 0, 1);
        var divisor = CreateNumber(0, 1);
        var result = divisible.Division(divisor);
        CheckNumber(result, 0, 1);
    }

    [Test]
    public void Division_65537By257_Returns255()
    {
        var divisible = CreateNumber(1, 0, 1);
        var divisor = CreateNumber(1, 1);
        var result = divisible.Division(divisor);
        CheckNumber(result, 255);
    }

    [Test]
    public void Division_17171207By3849_Returns4461()
    {
        var divisible = CreateNumber(7, 3, 6, 1); // 17171207
        var divisor = CreateNumber(9, 15); // 3849
        var result = divisible.Division(divisor);
        CheckNumber(result, 109, 17); // 4461
    }

    [Test]
    public void Division_514By2_Returns257()
    {
        var divisible = CreateNumber(2, 2); // 514
        var divisor = CreateNumber(2);
        var result = divisible.Division(divisor);
        CheckNumber(result, 1, 1); // 257
    }

    [Test]
    public void Division_256By2_Returns128()
    {
        var divisible = CreateNumber(0, 1);
        var divisor = CreateNumber(2);
        var result = divisible.Division(divisor);
        CheckNumber(result, 128);
    }

    [Test]
    public void Division_258By2_Returns129()
    {
        var divisible = CreateNumber(2, 1);
        var divisor = CreateNumber(2);
        var result = divisible.Division(divisor);
        CheckNumber(result, 129);
    }

    [Test]
    public void Mod_ModulusIsZero_ThrowsDivideByZeroException()
    {
        var first = CreateNumber(15);
        var second = CreateNumber(0);
        Assert.Throws(typeof(DivideByZeroException), () => first.Mod(second));
    }

    [Test]
    public void Mod_EqualOperands_ReturnsZero()
    {
        var first = CreateNumber(5, 3);
        var second = CreateNumber(5, 3);
        var result = first.Mod(second);
        CheckNumber(result, 0);
    }

    [Test]
    public void Mod_DividendLessThanModulus_ReturnsDividend()
    {
        var first = CreateNumber(5, 3);
        var second = CreateNumber(7, 8);
        var result = first.Mod(second);
        CheckNumber(result, 5, 3);
    }

    [Test]
    public void Mod_15By7_Returns1()
    {
        var first = CreateNumber(15);
        var second = CreateNumber(7);
        var result = first.Mod(second);
        CheckNumber(result, 1);
    }

    [Test]
    public void Mod_ZeroBy7_ReturnsZero()
    {
        var first = CreateNumber(0);
        var second = CreateNumber(7);
        var result = first.Mod(second);
        CheckNumber(result, 0);
    }

    [Test]
    public void Mod_535By28_Returns3()
    {
        var first = CreateNumber(23, 2);
        var second = CreateNumber(28);
        var result = first.Mod(second);
        CheckNumber(result, 3);
    }

    [Test]
    public void Mod_327680By4_ReturnsZero()
    {
        var first = CreateNumber(0, 0, 5);
        var second = CreateNumber(4);
        var result = first.Mod(second);
        CheckNumber(result, 0);
    }

    [Test]
    public void Mod_65536By403_Returns250()
    {
        var foundation = CreateNumber(147, 1);
        var bigInt = CreateNumber(0, 0, 1);
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 250);
    }

    [Test]
    public void Mod_131072By4352_Returns512()
    {
        var foundation = CreateNumber(0, 17);
        var bigInt = CreateNumber(0, 0, 2);
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 0, 2);
    }

    [Test]
    public void Mod_DividendLessThanMultiDigitModulus_ReturnsDividend()
    {
        var foundation = CreateNumber(145, 17, 57);
        var bigInt = CreateNumber(0, 0, 2);
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 0, 0, 2);
    }

    [Test]
    public void Mod_EqualLargeOperands_ReturnsZero()
    {
        var foundation = CreateNumber(145, 17, 57, 9);
        var bigInt = CreateNumber(145, 17, 57, 9);
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 0);
    }

    [Test]
    public void Mod_478By391_Returns87()
    {
        var foundation = CreateNumber(135, 1);
        var bigInt = CreateNumber(222, 1);
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 87);
    }

    [Test]
    public void Mod_16842733By16842732_Returns1()
    {
        var foundation = CreateNumber(236, 255, 0, 1);
        var bigInt = CreateNumber(237, 255, 0, 1);
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 1);
    }

    [Test]
    public void Mod_13200329By17354_Returns11289()
    {
        var bigInt = CreateNumber(201, 107, 201); // 13200329
        var foundation = CreateNumber(202, 67); // 17354
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 25, 44); // 11289
    }

    [Test]
    public void Mod_13265865By17354_Returns7409()
    {
        var bigInt = CreateNumber(201, 107, 202); // 13265865
        var foundation = CreateNumber(202, 67); // 17354
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 241, 28); // 7409
    }

    [Test]
    public void Mod_200704By449_Returns1()
    {
        var bigInt = CreateNumber(0, 16, 3); // 200704
        var foundation = CreateNumber(193, 1); // 449
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 1);
    }

    [Test]
    public void Mod_16711680By511_Returns447()
    {
        var bigInt = CreateNumber(0, 0, 255); // 16711680
        var foundation = CreateNumber(255, 1); // 511
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 191, 1); // 447
    }

    [Test]
    public void Mod_16711680By65279_Returns256()
    {
        var bigInt = CreateNumber(0, 0, 255); // 16711680
        var foundation = CreateNumber(255, 254); // 65279
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 0, 1); // 256
    }

    [Test]
    public void Mod_205609252335492By3137302433_Returns3000086404()
    {
        var bigInt = CreateNumber(132, 175, 114, 34, 0, 187); // 205609252335492
        var foundation = CreateNumber(161, 111, 255, 186); // 3137302433
        var result = bigInt.Mod(foundation);
        CheckNumber(result, 132, 175, 209, 178); // 3000086404
    }

    [Test]
    public void Power_ZeroExponent_ReturnsOne()
    {
        var bigInt = CreateNumber(12, 90);
        var degree = CreateNumber(0);
        var result = bigInt.Power(degree);
        CheckNumber(result, 1);
    }

    [Test]
    public void Power_ZeroBaseWithPositiveExponent_ReturnsZero()
    {
        var bigInt = CreateNumber(0);
        var degree = CreateNumber(10);
        var result = bigInt.Power(degree);
        CheckNumber(result, 0);
    }

    [Test]
    public void Power_Base10Exponent1_Returns10()
    {
        var bigInt = CreateNumber(10);
        var degree = CreateNumber(1);
        var result = bigInt.Power(degree);
        CheckNumber(result, 10);
    }

    [Test]
    public void Power_Base10Exponent2_Returns100()
    {
        var bigInt = CreateNumber(10);
        var degree = CreateNumber(2);
        var result = bigInt.Power(degree);
        CheckNumber(result, 100);
    }

    [Test]
    public void Power_Base10Exponent3_Returns1000()
    {
        var bigInt = CreateNumber(10);
        var degree = CreateNumber(3);
        var result = bigInt.Power(degree);
        CheckNumber(result, 232, 3);
    }

    [Test]
    public void Power_Base1Exponent10_Returns1()
    {
        var bigInt = CreateNumber(1);
        var degree = CreateNumber(10);
        var result = bigInt.Power(degree);
        CheckNumber(result, 1);
    }

    [Test]
    public void Power_Base2071Exponent2_Returns4289041()
    {
        var bigInt = CreateNumber(23, 8);
        var degree = CreateNumber(2);
        var result = bigInt.Power(degree);
        CheckNumber(result, 17, 114, 65);
    }

    [Test]
    public void Power_Base257Exponent2_Returns66049()
    {
        var bigInt = CreateNumber(1, 1);
        var degree = CreateNumber(2);
        var result = bigInt.Power(degree);
        CheckNumber(result, 1, 2, 1);
    }

    [Test]
    public void Power_Base257Exponent3_Returns16974593()
    {
        var bigInt = CreateNumber(1, 1);
        var degree = CreateNumber(3);
        var result = bigInt.Power(degree);
        CheckNumber(result, 1, 3, 3, 1);
    }

    [Test]
    public void Power_Base256Exponent2_Returns65536()
    {
        var bigInt = CreateNumber(0, 1);
        var degree = CreateNumber(2);
        var result = bigInt.Power(degree);
        CheckNumber(result, 0, 0, 1);
    }

    [Test]
    public void Power_Base24Exponent10_Returns63403380965376()
    {
        var bigInt = CreateNumber(24);
        var degree = CreateNumber(10);
        var result = bigInt.Power(degree);
        CheckNumber(result, 0, 0, 0, 64, 170, 57);
    }

    [Test]
    public void Square_2_Returns4()
    {
        var bigInt = CreateNumber(2);
        var result = bigInt.Square();
        CheckNumber(result, 4);
    }

    [Test]
    public void Square_60_Returns3600()
    {
        var bigInt = CreateNumber(60);
        var result = bigInt.Square();
        CheckNumber(result, 16, 14);
    }

    [Test]
    public void Square_10_Returns100()
    {
        var bigInt = CreateNumber(10);
        var result = bigInt.Square();
        CheckNumber(result, 100);
    }

    [Test]
    public void Square_255_Returns65025()
    {
        var bigInt = CreateNumber(255);
        var result = bigInt.Square();
        CheckNumber(result, 1, 254);
    }

    [Test]
    public void Square_13916_Returns193655056()
    {
        var bigInt = CreateNumber(92, 54);
        var result = bigInt.Square();
        CheckNumber(result, 16, 241, 138, 11);
    }

    [Test]
    public void Square_Zero_ReturnsZero()
    {
        var bigInt = CreateNumber(0);
        var result = bigInt.Square();
        CheckNumber(result, 0);
    }

    [Test]
    public void Square_One_ReturnsOne()
    {
        var bigInt = CreateNumber(1);
        var result = bigInt.Square();
        CheckNumber(result, 1);
    }

    [Test]
    public void Square_65536_Returns4294967296()
    {
        var bigInt = CreateNumber(0, 0, 1);
        var result = bigInt.Square();
        CheckNumber(result, 0, 0, 0, 0, 1);
    }

    [Test]
    public void Square_459269_Returns210928014361()
    {
        var bigInt = CreateNumber(5, 2, 7);
        var result = bigInt.Square();
        CheckNumber(result, 25, 20, 74, 28, 49);
    }

    [Test]
    public void Square_4294967295_Returns18446744065119617025()
    {
        var bigInt = CreateNumber(255, 255, 255, 255);
        var result = bigInt.Square();
        CheckNumber(result, 1, 0, 0, 0, 254, 255, 255, 255);
    }

    [Test]
    public void Compare_EqualNumbers_ReturnsEqual()
    {
        var first = CreateNumber(10, 11);
        var second = CreateNumber(10, 11);
        Assert.AreEqual(CompareResult.Equal, first.Compare(second));
    }

    [Test]
    public void Compare_FirstGreaterThanSecond_ReturnsGreater()
    {
        var first = CreateNumber(2);
        var second = CreateNumber(1);
        Assert.AreEqual(CompareResult.Greater, first.Compare(second));
    }

    [Test]
    public void Compare_FirstLessThanSecond_ReturnsLess()
    {
        var first = CreateNumber(0);
        var second = CreateNumber(1);
        Assert.AreEqual(CompareResult.Less, first.Compare(second));
    }

    [Test]
    public void Compare_3850And4105_ReturnsLess()
    {
        var first = CreateNumber(10, 15);
        var second = CreateNumber(9, 16);
        Assert.AreEqual(CompareResult.Less, first.Compare(second));
    }

    [Test]
    public void ToBits_Zero_ReturnsSingleFalseBit()
    {
        var bigInt = CreateNumber(0);
        var bits = bigInt.ToBits();
        // Check Up
        Assert.AreEqual(1, bits.Length);
        Assert.IsFalse(bits[0]);
    }

    [Test]
    public void ToBits_58_ReturnsSixBits()
    {
        var bigInt = CreateNumber(58);
        var bits = bigInt.ToBits();
        // Check Up
        Assert.AreEqual(6, bits.Length);
        Assert.IsFalse(bits[0]);
        Assert.IsTrue(bits[1]);
        Assert.IsFalse(bits[2]);
        Assert.IsTrue(bits[3]);
        Assert.IsTrue(bits[4]);
        Assert.IsTrue(bits[5]);
    }

    [Test]
    public void ToBits_314_ReturnsNineBits()
    {
        var bigInt = CreateNumber(58, 1); // 314
        var bits = bigInt.ToBits();
        // Check Up
        Assert.AreEqual(9, bits.Length);
        Assert.IsFalse(bits[0]);
        Assert.IsTrue(bits[1]);
        Assert.IsFalse(bits[2]);
        Assert.IsTrue(bits[3]);
        Assert.IsTrue(bits[4]);
        Assert.IsTrue(bits[5]);
        Assert.IsFalse(bits[6]);
        Assert.IsFalse(bits[7]);
        Assert.IsTrue(bits[8]);
    }

    [Test]
    public void IsZero_OneDigitNonZero_ReturnsFalse()
    {
        var bigInt = CreateNumber(1);
        Assert.IsFalse(bigInt.IsZero);
    }

    [Test]
    public void IsZero_MultiDigitNonZero_ReturnsFalse()
    {
        var bigInt = CreateNumber(0, 4, 4);
        Assert.IsFalse(bigInt.IsZero);
    }

    [Test]
    public void IsZero_Zero_ReturnsTrue()
    {
        var bigInt = CreateNumber(0);
        Assert.IsTrue(bigInt.IsZero);
    }

    [Test]
    public void FromInt_NegativeNumber_ThrowsArgumentException()
    {
        Assert.Throws(typeof(ArgumentException), () => BigInt.FromInt(-1));
    }

    [Test]
    public void FromInt_Zero_ReturnsZero()
    {
        var bigInt = BigInt.FromInt(0);
        CheckNumber(bigInt, 0);
    }

    [Test]
    public void FromInt_42_Returns42()
    {
        var bigInt = BigInt.FromInt(42);
        CheckNumber(bigInt, 42);
    }

    [Test]
    public void FromInt_259_Returns259()
    {
        var bigInt = BigInt.FromInt(259);
        CheckNumber(bigInt, 3, 1);
    }

    [Test]
    public void FromInt_65279_Returns65279()
    {
        var bigInt = BigInt.FromInt(65279);
        CheckNumber(bigInt, 255, 254);
    }

    [Test]
    public void FromInt_200705_Returns200705()
    {
        var bigInt = BigInt.FromInt(200705);
        CheckNumber(bigInt, 1, 16, 3);
    }

    [Test]
    public void FromInt_2147483647_Returns2147483647()
    {
        var bigInt = BigInt.FromInt(2147483647);
        CheckNumber(bigInt, 255, 255, 255, 127);
    }

    [Test]
    public void IsEven_Zero_ReturnsTrue()
    {
        var bigInt = BigInt.FromInt(0);
        Assert.IsTrue(bigInt.IsEven);
    }

    [Test]
    public void IsEven_One_ReturnsFalse()
    {
        var bigInt = BigInt.FromInt(1);
        Assert.IsFalse(bigInt.IsEven);
    }

    [Test]
    public void IsEven_Two_ReturnsTrue()
    {
        var bigInt = BigInt.FromInt(2);
        Assert.IsTrue(bigInt.IsEven);
    }

    [Test]
    public void IsEven_Three_ReturnsFalse()
    {
        var bigInt = BigInt.FromInt(3);
        Assert.IsFalse(bigInt.IsEven);
    }

    private static BigInt CreateNumber(params int[] numbers)
    {
        return BigInt.FromBytes(numbers);
    }

    private static void CheckNumber(BigInt bigInt, params int[] expectedNumbers)
    {
        TestHelper.CheckNumber(bigInt, expectedNumbers);
    }
}