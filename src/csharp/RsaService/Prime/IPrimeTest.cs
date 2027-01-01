using RsaService.Arithmetic;

namespace RsaService.Prime;

public interface IPrimeTest
{
    bool CheckPrimality(BigInt number);
}