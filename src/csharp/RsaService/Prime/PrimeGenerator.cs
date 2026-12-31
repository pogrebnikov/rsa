using RsaService.Arithmetic;

namespace RsaService.Prime;

public class PrimeGenerator(IPrimeTest primeTest) : IPrimeGenerator
{
    private readonly MultiplicityChecker _multiplicityChecker = new(255);

    /// <summary>
    /// If the number is likely prime, then true is returned.
    /// </summary>
    private bool PrimeTestNumber(BigInt number)
    {
        return !_multiplicityChecker.Check(number) && primeTest.CheckPrimality(number);
    }

    private static BigInt GenerateOddNumber(int length)
    {
        var number = BigInt.FromBytes(GenerateArray(length));
        if (number.IsEven)
        {
            number.Increment();
        }

        return number;
    }

    private static int[] GenerateArray(int length)
    {
        var random = new Random();
        var bytes = new byte[length];
        random.NextBytes(bytes);
        var numbers = new int[length];
        for (var i = 0; i < length; ++i)
        {
            numbers[i] = bytes[i];
        }

        if (numbers[length - 1] == 0)
        {
            numbers[length - 1] = 1;
        }

        return numbers;
    }

    #region IPrimeGenerator Members

    public BigInt Generate(int length)
    {
        var number = GenerateOddNumber(length);
        return GenerateFrom(number);
    }

    public BigInt GenerateFrom(BigInt number)
    {
        if (number.IsEven)
        {
            number = number.Clone();
            number.Increment();
        }

        var two = BigInt.FromInt(2);
        while (!PrimeTestNumber(number))
        {
            number = number.Addition(two);
        }

        return number;
    }

    #endregion
}