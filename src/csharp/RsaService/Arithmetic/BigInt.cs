using System.Collections;

namespace RsaService.Arithmetic;

public class BigInt
{
    private const int NumerationBase = 256;
    private const int BitCount = 8;
    private const int KaratsubaThreshold = 32;
    private readonly List<int> _numbers;

    private BigInt(IList<int> numbers)
    {
        CheckNumbers(numbers);
        _numbers = new List<int>(numbers);
    }

    /// <summary>
    /// Returns the length of a number
    /// </summary>
    public int Digit => _numbers.Count;

    /// <summary>
    /// Returns true if the number is even
    /// </summary>
    public bool IsEven => _numbers[0] % 2 == 0;

    public IList<int> Numbers => _numbers;

    public bool IsZero => IsZeroNumber(_numbers);

    public static BigInt FromBytes(IList<int> numbers)
    {
        return new BigInt(numbers);
    }

    public static BigInt FromInt(int number)
    {
        if (number < 0)
        {
            throw new ArgumentException("number < 0");
        }

        var bytes = BitConverter.GetBytes(number);
        var numbers = new List<int>();
        for (var i = bytes.Length - 1; i >= 0; --i)
        {
            if (bytes[i] > 0 || numbers.Count > 0)
            {
                numbers.Insert(0, bytes[i]);
            }
        }

        if (numbers.Count == 0)
        {
            numbers.Add(0);
        }

        return new BigInt(numbers);
    }

    public BigInt Addition(BigInt bigInt)
    {
        return new BigInt(Addition(_numbers, bigInt.Numbers));
    }

    public BigInt Subtraction(BigInt bigInt)
    {
        var compare = Compare(bigInt);
        if (compare == CompareResult.Less || compare == CompareResult.Equal)
        {
            return CreateZero();
        }

        return new BigInt(Subtraction(_numbers, bigInt.Numbers));
    }

    public void Increment()
    {
        ++_numbers[0];
        var i = 0;
        while (i < _numbers.Count - 1 && _numbers[i] >= NumerationBase)
        {
            _numbers[i] = 0;
            ++_numbers[i + 1];
            ++i;
        }

        if (_numbers[^1] >= NumerationBase)
        {
            _numbers[^1] = 0;
            _numbers.Add(1);
        }
    }

    public void Decrement()
    {
        --_numbers[0];
        var i = 0;
        while (i < _numbers.Count - 1 && _numbers[i] < 0)
        {
            _numbers[i] = NumerationBase - 1;
            --_numbers[i + 1];
            ++i;
        }

        if (_numbers[^1] == 0)
        {
            _numbers.RemoveAt(_numbers.Count - 1);
        }
    }

    public BigInt Multiplication(BigInt bigInt)
    {
        if (IsZero || bigInt.IsZero)
        {
            return CreateZero();
        }

        return new BigInt(Multiplication(bigInt.Numbers, _numbers));
    }

    /// <summary>
    /// Divides a number by a divisor and returns the result of the division
    /// </summary>
    /// <exception cref="DivideByZeroException">divisor is 0</exception>
    public BigInt Division(BigInt divisor)
    {
        if (divisor.IsZero)
        {
            throw new DivideByZeroException("divisor == 0");
        }

        var one = FromInt(1);
        if (divisor.Compare(one) == CompareResult.Equal)
        {
            return Clone();
        }

        var compare = Compare(divisor);
        if (compare == CompareResult.Less)
        {
            return CreateZero();
        }

        return compare == CompareResult.Equal ? FromInt(1) : new BigInt(Division(_numbers, divisor.Numbers));
    }

    /// <exception cref="DivideByZeroException">foundation is 0</exception>
    public BigInt Mod(BigInt foundation)
    {
        if (foundation.IsZero)
        {
            throw new DivideByZeroException("foundation == 0");
        }

        var compare = Compare(foundation);
        if (compare == CompareResult.Less)
        {
            return Clone();
        }

        if (compare == CompareResult.Equal)
        {
            return CreateZero();
        }

        return new BigInt(Mod(_numbers, foundation.Numbers));
    }

    public BigInt Power(BigInt degree)
    {
        if (degree.IsZero)
        {
            return FromInt(1);
        }

        IList<int> result = new List<int> { 1 };
        IList<int> @base = new List<int>(_numbers);
        var bits = degree.ToBits();
        for (var i = 0; i < bits.Length - 1; ++i)
        {
            if (bits[i])
            {
                result = Multiplication(result, @base);
            }

            @base = Square(@base);
        }

        return new BigInt(Multiplication(result, @base));
    }

    /// <summary>
    /// Raises a number to a power modulo `foundation`
    /// </summary>
    /// <exception cref="DivideByZeroException">foundation == 0</exception>
    public BigInt Power(BigInt degree, BigInt foundation)
    {
        if (foundation.IsZero)
        {
            throw new DivideByZeroException("foundation is 0");
        }

        if (degree.IsZero)
        {
            return FromInt(1);
        }

        IList<int> result = new List<int> { 1 };
        IList<int> @base = new List<int>(_numbers);
        IList<int> foundationNumbers = foundation._numbers;
        var bits = degree.ToBits();
        for (var i = 0; i < bits.Length - 1; ++i)
        {
            if (bits[i])
            {
                result = Mod(Multiplication(result, @base), foundationNumbers);
            }

            @base = Mod(Square(@base), foundationNumbers);
        }

        return new BigInt(Mod(Multiplication(result, @base), foundationNumbers));
    }

    /// <summary>
    /// Raises a number to a power modulo `foundation`
    /// </summary>
    /// <exception cref="DivideByZeroException">foundation == 0</exception>
    public BigInt Power(IList<bool> degree, BigInt foundation)
    {
        if (foundation.IsZero)
        {
            throw new DivideByZeroException("foundation == 0");
        }

        if (degree is [false])
        {
            return FromInt(1);
        }

        IList<int> result = new List<int> { 1 };
        IList<int> @base = new List<int>(_numbers);
        IList<int> foundationNumbers = foundation._numbers;
        for (var i = 0; i < degree.Count - 1; ++i)
        {
            if (degree[i])
            {
                result = Mod(Multiplication(result, @base), foundationNumbers);
            }

            @base = Mod(Square(@base), foundationNumbers);
        }

        return new BigInt(Mod(Multiplication(result, @base), foundationNumbers));
    }

    /// <summary>
    /// Squares a number
    /// </summary>
    public BigInt Square()
    {
        return new BigInt(Square(_numbers));
    }

    public CompareResult Compare(BigInt bigInt)
    {
        return Compare(_numbers, bigInt.Numbers);
    }

    /// <summary>
    /// Returns a number as a byte array.
    /// </summary>
    public bool[] ToBits()
    {
        var firstBits = ToBits(_numbers[^1]);
        var result = new bool[(Digit - 1) * BitCount + firstBits.Count];
        for (var i = 0; i < Digit - 1; ++i)
        {
            var array = new BitArray(new[] { (byte)_numbers[i] });
            for (var j = 0; j < BitCount; ++j)
            {
                result[i * BitCount + j] = array[j];
            }
        }

        for (var i = 0; i < firstBits.Count; ++i)
        {
            result[(Digit - 1) * BitCount + i] = firstBits[i];
        }

        return result;
    }

    public BigInt Clone()
    {
        return new BigInt(_numbers);
    }

    /// <exception cref="ArgumentException"></exception>
    private static void CheckNumbers(IList<int> numbers)
    {
        if (numbers.Count == 0)
        {
            throw new ArgumentException($"Array of {nameof(numbers)} is empty");
        }

        if (numbers.Count > 1 && numbers[^1] == 0)
        {
            throw new ArgumentException("Most significant byte is 0 and number of digits is not 1", "numbers");
        }
    }

    private static BigInt CreateZero()
    {
        return FromInt(0);
    }

    private static IList<int> Addition(IList<int> first, IList<int> second)
    {
        var count = Math.Max(first.Count, second.Count);
        var result = new List<int>(count);
        var remainder = 0;
        for (var i = 0; i < count; ++i)
        {
            var n1 = GetElement(first, i);
            var n2 = GetElement(second, i);
            var sum = n1 + n2 + remainder;
            remainder = sum / NumerationBase;
            result.Add(sum % NumerationBase);
        }

        if (remainder > 0)
        {
            result.Add(remainder);
        }

        return result;
    }

    private static List<int> Subtraction(ICollection<int> first, IList<int> second)
    {
        var result = new List<int>(first);
        var count = Math.Min(first.Count, second.Count);
        for (var i = 0; i < count; ++i)
        {
            result[i] -= second[i];
            var k = i;
            while (result[k] < 0)
            {
                result[k] += NumerationBase;
                --result[k + 1];
                ++k;
            }
        }

        while (result[^1] == 0)
        {
            result.RemoveAt(result.Count - 1);
        }

        return result;
    }

    private static List<int> Multiplication(IList<int> first, IList<int> second)
    {
        return KaratsubaMultiplication(first, second);
    }

    private static List<int> KaratsubaMultiplication(IList<int> first, IList<int> second)
    {
        if (IsZeroNumber(first) || IsZeroNumber(second))
        {
            return [0];
        }

        if (Math.Min(first.Count, second.Count) <= KaratsubaThreshold)
        {
            var product = SchoolbookMultiplication(first, second);
            Trim(product);
            return product;
        }

        var split = Math.Max(first.Count, second.Count) / 2;
        var firstLow = Slice(first, 0, split);
        var firstHigh = Slice(first, split, first.Count - split);
        var secondLow = Slice(second, 0, split);
        var secondHigh = Slice(second, split, second.Count - split);

        var lowProduct = KaratsubaMultiplication(firstLow, secondLow);
        var highProduct = KaratsubaMultiplication(firstHigh, secondHigh);

        var firstSum = AddLists(firstLow, firstHigh);
        var secondSum = AddLists(secondLow, secondHigh);
        var middleProduct = KaratsubaMultiplication(firstSum, secondSum);
        middleProduct = SubtractLists(middleProduct, lowProduct);
        middleProduct = SubtractLists(middleProduct, highProduct);

        var result = new List<int>(first.Count + second.Count);
        AddShifted(result, lowProduct, 0);
        AddShifted(result, middleProduct, split);
        AddShifted(result, highProduct, split * 2);
        Trim(result);
        return result;
    }

    private static List<int> SchoolbookMultiplication(IList<int> first, IList<int> second)
    {
        var result = new List<int>(first.Count + second.Count);
        for (var i = 0; i < first.Count; ++i)
        {
            var remainder = 0;
            for (var j = 0; j < second.Count; ++j)
            {
                var pos = i + j;
                if (pos >= result.Count)
                {
                    result.Add(0);
                }

                var buff = result[pos] + first[i] * second[j] + remainder;
                remainder = buff / NumerationBase;
                result[pos] = buff % NumerationBase;
            }

            if (remainder > 0)
            {
                result.Add(remainder);
            }
        }

        return result;
    }

    private static List<int> Square(IList<int> numbers)
    {
        return KaratsubaSquare(numbers);
    }

    private static List<int> KaratsubaSquare(IList<int> numbers)
    {
        if (IsZeroNumber(numbers))
        {
            return [0];
        }

        if (numbers.Count <= KaratsubaThreshold)
        {
            var square = SchoolbookSquare(numbers);
            Trim(square);
            return square;
        }

        var split = numbers.Count / 2;
        var low = Slice(numbers, 0, split);
        var high = Slice(numbers, split, numbers.Count - split);

        var lowSquare = KaratsubaSquare(low);
        var highSquare = KaratsubaSquare(high);
        var sum = AddLists(low, high);
        var sumSquare = KaratsubaSquare(sum);
        var middle = SubtractLists(SubtractLists(sumSquare, lowSquare), highSquare);

        var result = new List<int>(numbers.Count * 2);
        AddShifted(result, lowSquare, 0);
        AddShifted(result, middle, split);
        AddShifted(result, highSquare, split * 2);
        Trim(result);
        return result;
    }

    private static List<int> SchoolbookSquare(IList<int> numbers)
    {
        var result = new List<int>(new int[numbers.Count * 2]);
        for (var i = 0; i < numbers.Count; ++i)
        {
            var pos = i + i;
            var buff = result[pos] + numbers[i] * numbers[i];
            var remainder = buff / NumerationBase;
            result[pos] = buff % NumerationBase;
            for (var j = i + 1; j < numbers.Count; ++j)
            {
                pos = i + j;
                buff = result[pos] + 2 * numbers[i] * numbers[j] + remainder;
                remainder = buff / NumerationBase;
                result[pos] = buff % NumerationBase;
            }

            result[pos + 1] = remainder;
        }

        return result;
    }

    private static List<int> AddLists(IList<int> first, IList<int> second)
    {
        var result = new List<int>(Addition(first, second));
        Trim(result);
        return result;
    }

    private static List<int> SubtractLists(IList<int> first, IList<int> second)
    {
        var result = new List<int>(first);
        var borrow = 0;
        for (var i = 0; i < result.Count; ++i)
        {
            var subtrahend = i < second.Count ? second[i] : 0;
            var value = result[i] - subtrahend - borrow;
            if (value < 0)
            {
                value += NumerationBase;
                borrow = 1;
            }
            else
            {
                borrow = 0;
            }

            result[i] = value;
        }

        if (borrow != 0)
        {
            throw new InvalidOperationException("Subtrahend is greater than minuend");
        }

        Trim(result);
        return result;
    }

    private static void AddShifted(List<int> result, IList<int> addend, int shift)
    {
        while (result.Count < shift)
        {
            result.Add(0);
        }

        var carry = 0;
        var i = 0;
        while (i < addend.Count || carry > 0)
        {
            var index = shift + i;
            if (index >= result.Count)
            {
                result.Add(0);
            }

            var value = result[index] + (i < addend.Count ? addend[i] : 0) + carry;
            result[index] = value % NumerationBase;
            carry = value / NumerationBase;
            ++i;
        }
    }

    private static List<int> Slice(IList<int> numbers, int start, int count)
    {
        if (count <= 0 || start >= numbers.Count)
        {
            return [0];
        }

        var length = Math.Min(count, numbers.Count - start);
        while (length > 1 && numbers[start + length - 1] == 0)
        {
            --length;
        }

        var result = new List<int>(length);
        for (var i = 0; i < length; ++i)
        {
            result.Add(numbers[start + i]);
        }

        return result;
    }

    private static bool IsZeroNumber(IList<int> numbers)
    {
        return numbers is [0];
    }

    private static void Trim(List<int> numbers)
    {
        while (numbers.Count > 1 && numbers[^1] == 0)
        {
            numbers.RemoveAt(numbers.Count - 1);
        }

        if (numbers.Count == 0)
        {
            numbers.Add(0);
        }
    }

    /// <summary>
    /// Divides a number evenly
    /// </summary>
    /// <exception cref="DivideByZeroException">divisor == 0</exception>
    private static List<int> Division(List<int> divisible, IList<int> divisor)
    {
        divisible = new List<int>(divisible);
        var firstIndex = divisible.Count - divisor.Count;
        var result = new List<int>(new int[firstIndex + 1]);
        var lastIndex = divisible.Count - 1;
        do
        {
            if (lastIndex - firstIndex <= divisor.Count)
            {
                var t = lastIndex - firstIndex + 1;
                while (Compare(divisible, divisor, firstIndex, t, 0, divisor.Count) == CompareResult.Less)
                {
                    --firstIndex;
                    ++t;
                    if (firstIndex < 0)
                    {
                        break;
                    }
                }

                if (firstIndex < 0)
                {
                    break;
                }
            }

            // Subtraction phase
            for (var i = 0; i < divisor.Count; ++i)
            {
                var k = firstIndex + i;
                divisible[k] -= divisor[i];
                while (divisible[k] < 0)
                {
                    divisible[k] += NumerationBase;
                    --divisible[k + 1];
                    ++k;
                }
            }

            while (lastIndex >= 0 && divisible[lastIndex] == 0)
            {
                --lastIndex;
            }

            ++result[firstIndex];
        } while (firstIndex >= 0);

        while (result.Count > 1 && result[^1] == 0)
        {
            result.RemoveAt(result.Count - 1);
        }

        return result;
    }

    private static IList<int> Mod(IEnumerable<int> number, IList<int> foundation)
    {
        var result = new List<int>(number);
        var foundationCount = foundation.Count;
        var resultCount = result.Count;
        while (Compare(result, foundation) == CompareResult.Greater)
        {
            var p = resultCount - foundationCount;
            var factor = 1;
            if (p > 0)
            {
                var highByte = foundation[foundationCount - 1];
                if (result[resultCount - 1] <= highByte)
                {
                    --p;
                    factor = result[resultCount - 2] / highByte;
                }
                else
                {
                    factor = result[resultCount - 1] / (highByte + 1);
                }

                factor = Math.Max(factor, 1);
            }

            for (var i = 0; i < foundationCount; ++i)
            {
                var index = i + p;
                result[index] -= foundation[i] * factor;
                while (result[index] < 0)
                {
                    var k = 1 - result[index] / NumerationBase;
                    result[index] += NumerationBase * k;
                    result[index + 1] -= k;
                    ++index;
                }
            }

            while (resultCount > 1 && result[resultCount - 1] == 0)
            {
                result.RemoveAt(resultCount - 1);
                --resultCount;
            }
        }

        if (Compare(result, foundation) == CompareResult.Equal)
        {
            return [0];
        }

        return result;
    }

    private static CompareResult Compare(IList<int> first, IList<int> second)
    {
        var compare = first.Count.CompareTo(second.Count);
        if (compare == 1)
        {
            return CompareResult.Greater;
        }

        if (compare == -1)
        {
            return CompareResult.Less;
        }

        for (var i = first.Count - 1; i >= 0; --i)
        {
            compare = first[i].CompareTo(second[i]);
            if (compare == 1)
            {
                return CompareResult.Greater;
            }

            if (compare == -1)
            {
                return CompareResult.Less;
            }
        }

        return CompareResult.Equal;
    }

    private static CompareResult Compare(IList<int> first, IList<int> second, int startIndexOfFirst, int firstLength,
        int startIndexOfSecond, int secondLength)
    {
        if (firstLength > secondLength)
        {
            return CompareResult.Greater;
        }

        if (firstLength < secondLength)
        {
            return CompareResult.Less;
        }

        for (var i = 0; i < firstLength; ++i)
        {
            var firstValue = first[startIndexOfFirst + firstLength - i - 1];
            var secondValue = second[startIndexOfSecond + secondLength - i - 1];
            if (firstValue > secondValue)
            {
                return CompareResult.Greater;
            }

            if (firstValue < secondValue)
            {
                return CompareResult.Less;
            }
        }

        return CompareResult.Equal;
    }

    private static IList<bool> ToBits(int number)
    {
        var array = new BitArray(new[] { (byte)number });
        var result = new List<bool>();
        for (var i = BitCount - 1; i >= 0; --i)
        {
            if (array[i])
            {
                result.Insert(0, true);
            }
            else if (result.Count > 0)
            {
                result.Insert(0, false);
            }
        }

        if (result.Count == 0)
        {
            result.Add(false);
        }

        return result;
    }

    private static int GetElement(IList<int> array, int index)
    {
        return index < array.Count ? array[index] : 0;
    }
}