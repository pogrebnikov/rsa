# RSA

Implementations of the RSA public-key cryptosystem in a variety of programming
languages. Each implementation is self-contained so that the algorithm can be
read, tested, and compared across languages.

> **Educational use only.** Raw RSA — modular exponentiation without padding —
> is deterministic and insecure. Do not use these implementations to protect
> real data. Production systems should use vetted cryptography libraries and
> standards such as RSA-OAEP for encryption and RSASSA-PSS for signatures.

## Implementations

Each language lives in its own directory under `src/`:

| Language | Location | Status |
| --- | --- | --- |
| C# | [`src/csharp/`](src/csharp/) | [ASP.NET Core REST API](src/csharp/README.md) (stub endpoints) |

New implementations should include their own build/test instructions and be
added to this table. The table reflects the current tree.

The C# service targets .NET 11 and documents its three RSA endpoints with
Swagger. Start the service with the [C# service instructions](src/csharp/README.md)
to open the Swagger UI at `http://localhost:5009/swagger`.

## How RSA works

RSA uses a public key for encryption or signature verification and a private
key for decryption or signing. A textbook key pair is generated as follows:

1. Choose two distinct large primes, `p` and `q`.
2. Compute the modulus `n = p * q`.
3. Compute `lambda(n) = lcm(p - 1, q - 1)`.
4. Choose an integer `e` such that `1 < e < lambda(n)` and
   `gcd(e, lambda(n)) = 1`. The value `65537` is a common choice.
5. Compute `d = e^-1 mod lambda(n)`.

The public key is `(n, e)` and the private key is `d` (kept together with `n`).
For a message represented as an integer `m` with `0 <= m < n`:

- Encryption: `c = m^e mod n`
- Decryption: `m = c^d mod n`

Correct implementations need big-integer modular exponentiation, a reliable
modular inverse, and validation of keys and message ranges. Raw RSA is shown
here only to explain the mathematics and is not secure in practice.

## Repository layout

```text
.
├── AGENTS.md
├── README.md
└── src/
    └── csharp/
        ├── README.md
        ├── RsaService.slnx
        ├── RsaService.Benchmarks/
        ├── RsaService/
        └── RsaService.Tests/
```

Language directories own their source code, tests, and language-specific
documentation. The root README is the entry point for the project.

## Contributing

1. Add or update the implementation in `src/<language>/`.
2. Include tests with known vectors and invalid-input cases.
3. Document how to build, run, and test that language implementation.
4. Update the implementation table in this README.
5. Keep generated binaries, caches, and secret keys out of the repository.

See [`AGENTS.md`](AGENTS.md) for the repository conventions that apply to both
human contributors and coding agents.

## Security notes

- Use a cryptographically secure random source when generating real keys.
- Never use textbook RSA, fixed keys, or a fixed seed for real encryption.
- Use a standard padding scheme (OAEP or PSS) and vetted libraries in
  production; do not treat a learning implementation as production-ready.
- Test private keys and messages should be clearly marked as test fixtures.
