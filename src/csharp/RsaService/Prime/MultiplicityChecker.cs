using RsaService.Arithmetic;

namespace RsaService.Prime;

public class MultiplicityChecker
{
    private readonly List<BigInt> _factors = [];

    public MultiplicityChecker(int maxFactor)
    {
        for (var i = 2; i <= maxFactor; ++i)
        {
            var number = BigInt.FromInt(i);
            var isPrimeNumber = true;
            foreach (var factor in _factors)
            {
                if (!factor.Mod(number).IsZero)
                {
                    continue;
                }

                isPrimeNumber = false;
                break;
            }

            if (isPrimeNumber)
            {
                _factors.Add(number);
            }
        }
    }

    /// <summary>
    /// Returns true if the number is divisible
    /// </summary>
    public bool Check(BigInt number)
    {
        foreach (var factor in _factors)
        {
            var compareResult = number.Compare(factor);
            if (compareResult == CompareResult.Less || compareResult == CompareResult.Equal)
            {
                return false;
            }

            if (number.Mod(factor).IsZero)
            {
                return true;
            }
        }

        return false;
    }
}