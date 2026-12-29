using BenchmarkDotNet.Attributes;
using RsaService.Arithmetic;

namespace RsaService.Benchmarks;

[MemoryDiagnoser]
public class MultiplicationBenchmarks
{
    private BigInt _operand1024BitA = null!;
    private BigInt _operand1024BitB = null!;
    private BigInt _operand2048BitA = null!;
    private BigInt _operand2048BitB = null!;
    private BigInt _operand256BitA = null!;
    private BigInt _operand256BitB = null!;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _operand256BitA = CreateOperand(32, 17);
        _operand256BitB = CreateOperand(32, 91);
        _operand1024BitA = CreateOperand(128, 29);
        _operand1024BitB = CreateOperand(128, 113);
        _operand2048BitA = CreateOperand(256, 41);
        _operand2048BitB = CreateOperand(256, 137);
    }

    [Benchmark]
    public BigInt Multiplication_256Bit()
    {
        return _operand256BitA.Multiplication(_operand256BitB);
    }

    [Benchmark]
    public BigInt Multiplication_1024Bit()
    {
        return _operand1024BitA.Multiplication(_operand1024BitB);
    }

    [Benchmark]
    public BigInt Multiplication_2048Bit()
    {
        return _operand2048BitA.Multiplication(_operand2048BitB);
    }

    private static BigInt CreateOperand(int byteCount, int seed)
    {
        var bytes = new int[byteCount];
        for (var i = 0; i < bytes.Length; i++)
        {
            bytes[i] = (seed + i * 53) % 256;
        }

        bytes[^1] = 255;
        return BigInt.FromBytes(bytes);
    }
}