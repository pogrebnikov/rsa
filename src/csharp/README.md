# C# RSA Service

ASP.NET Core Web API targeting .NET 11. The service currently provides the
project structure, request/response models, and Swagger documentation for the
RSA API. The endpoint methods are stubs and do not perform RSA operations yet.

## Prerequisites

- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)

## Run the API

From the repository root:

```powershell
dotnet run --project src/csharp/RsaService/RsaService.csproj --launch-profile http
```

The API starts at `http://localhost:5009`.

- Swagger UI: `http://localhost:5009/swagger`
- OpenAPI document: `http://localhost:5009/swagger/v1/swagger.json`

Swagger is enabled in the Development environment, which the `http` and
`https` launch profiles set automatically. The [RsaService.http](RsaService/RsaService.http)
file contains sample requests for an HTTP client.

## Endpoints

All three endpoints are `POST` methods and currently return
`501 Not Implemented` with an `application/problem+json` response.

| Operation | Endpoint | Request body |
| --- | --- | --- |
| Generate an RSA key pair | `/api/v1/rsa/keys` | `{ "keySizeBits": 2048 }` |
| Encrypt data | `/api/v1/rsa/cipher/encrypt` | `{ "plaintext": "<base64>", "publicKey": "<PEM>" }` |
| Decrypt data | `/api/v1/rsa/cipher/decrypt` | `{ "ciphertext": "<base64>", "privateKey": "<PEM>" }` |

The request and success-response models are available in Swagger as the
intended contract. Field values are not processed until the endpoints are
implemented.

## BigInt arithmetic

`RsaService/Arithmetic/BigInt.cs` implements unsigned arbitrary-precision
integers using base-256 digits. Multiplication uses recursive Karatsuba
multiplication and falls back to schoolbook multiplication for small operands.
Squaring uses a dedicated Karatsuba squaring path and an optimized schoolbook
base case that computes only the upper triangle of digit products. The tests
under `RsaService.Tests/Arithmetic/` verify the arithmetic.

## Build and test

```powershell
dotnet build src/csharp/RsaService.slnx
dotnet test src/csharp/RsaService.slnx
```

The test project verifies that each endpoint is mapped, returns the expected
`501` response, and appears in the generated Swagger document.

## Benchmarks

The `RsaService.Benchmarks` console project uses
[BenchmarkDotNet](https://benchmarkdotnet.org/) to benchmark
`BigInt.Multiplication` with 256-, 1024-, and 2048-bit operands. Run the
benchmarks in Release configuration from the repository root:

```powershell
dotnet run --project src/csharp/RsaService.Benchmarks/RsaService.Benchmarks.csproj -c Release
```

BenchmarkDotNet `0.16.0-preview.2` is used because the latest stable release,
`0.15.8`, does not recognize the `net11.0` runtime moniker. Upgrade to the
stable `0.16.x` release once it is available.

BenchmarkDotNet writes its reports to a `BenchmarkDotNet.Artifacts` directory
in the current working directory. Close other CPU-intensive applications while
the benchmarks run so that the measurements are not affected by unrelated load.

## Project layout

```text
src/csharp/
├── RsaService.slnx
├── RsaService.Benchmarks/
│   ├── MultiplicationBenchmarks.cs
│   ├── Program.cs
│   └── RsaService.Benchmarks.csproj
├── RsaService/
│   ├── Arithmetic/BigInt.cs
│   ├── Arithmetic/CompareResult.cs
│   ├── Controllers/RsaController.cs
│   ├── Contracts/RsaContracts.cs
│   ├── Program.cs
│   └── RsaService.csproj
└── RsaService.Tests/
    ├── Arithmetic/
    ├── RsaEndpointsTests.cs
    └── TestHelper.cs
```

The C# implementation uses Swashbuckle.AspNetCore for Swagger generation and
the Swagger UI. The API is an educational scaffold; see the repository README
for security notes before adding cryptographic behavior.
