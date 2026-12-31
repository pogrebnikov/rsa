using RsaService.Arithmetic;

namespace RsaService.Prime;

public interface IPrimeGenerator
{
    BigInt Generate(int length);

    /// <summary>
    /// Returns a prime number greater than the number
    /// </summary>
    BigInt GenerateFrom(BigInt number);
}