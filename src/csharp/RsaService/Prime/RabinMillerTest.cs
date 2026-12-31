using RsaService.Arithmetic;

namespace RsaService.Prime;

public class RabinMillerTest : IPrimeTest
{
    private static readonly BigInt Zero = BigInt.FromInt(0);
    private static readonly BigInt One = BigInt.FromInt(1);
    private static readonly BigInt Two = BigInt.FromInt(2);

    private readonly BigInt[] _witnesses;

    public RabinMillerTest(int countWitnesses)
    {
        _witnesses = new BigInt[countWitnesses];
        for (var i = 0; i < countWitnesses; ++i)
        {
            _witnesses[i] = BigInt.FromInt(i + 2);
        }
    }

    public RabinMillerTest(params BigInt[] witnesses)
    {
        _witnesses = witnesses;
    }

    #region IPrimeTest Members

    public bool CheckPrimality(BigInt number)
    {
        if (number.Compare(Two) == CompareResult.Less)
        {
            return false;
        }

        if (number.IsEven)
        {
            return number.Compare(Two) == CompareResult.Equal;
        }

        var buff = number.Subtraction(One);
        var degree = Zero.Clone();
        while (buff.IsEven)
        {
            buff = buff.Division(Two);
            degree.Increment();
        }

        foreach (var witness in _witnesses)
        {
            var normalizedWitness = witness.Mod(number);
            if (normalizedWitness.IsZero)
            {
                continue;
            }

            if (CheckPseudoprimeNumber(normalizedWitness, buff, number))
            {
                continue;
            }

            var power = normalizedWitness.Power(buff, number);
            var flag = false;
            for (var index = Zero.Clone(); index.Compare(degree.Subtraction(One)) == CompareResult.Less; index.Increment())
            {
                power = power.Square().Mod(number);
                if (power.Compare(One) == CompareResult.Equal)
                {
                    return false;
                }

                if (power.Compare(number.Subtraction(One)) == CompareResult.Equal)
                {
                    flag = true;
                    break;
                }
            }

            if (flag)
            {
                continue;
            }

            return false;
        }

        return true;
    }

    #endregion

    /// <summary>
    /// Checks the equality (witness ^ r) MOD number == 1
    /// </summary>
    private static bool CheckPseudoprimeNumber(BigInt witness, BigInt r, BigInt number)
    {
        var power = witness.Power(r, number);
        if (One.Compare(power) == CompareResult.Equal)
        {
            return true;
        }

        number = number.Subtraction(One);
        return number.Compare(power) == CompareResult.Equal;
    }
}