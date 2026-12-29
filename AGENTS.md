# AGENTS.md

This file gives coding agents and contributors the shared conventions for this
repository.

## Project

This is an educational project that implements the RSA public-key cryptosystem
in several programming languages. Each language implementation should be easy
to read, idiomatic for that language, and independent of the others.

## Repository layout

- `src/<language>/` — source, tests, and language-specific documentation for
  one implementation.
- `src/csharp/` — C# implementation workspace.
- `README.md` — user-facing overview, implementation table, and contributing
  notes.
- `AGENTS.md` — these repository conventions.

Keep language implementations self-contained under their own directory. Do not
introduce a runtime dependency between language directories.

## Implementation expectations

Unless a language directory documents a narrower scope, an implementation
should cover:

- key generation with two distinct primes;
- modular exponentiation and modular inverse;
- raw encryption and decryption for integers in the valid message range;
- validation of keys, ciphertexts, and message ranges;
- tests using known vectors plus edge and invalid-input cases.

Implement the RSA arithmetic rather than calling a library's ready-made RSA
API. Using a language's standard big-integer and random-number facilities is
fine. Keep dependencies minimal and document any that are added.

Use the existing conventions in the language directory. When starting a new
implementation, favor clear names, small functions, and behavior that can be
tested without network access.

## Testing

- Tests must be deterministic: do not use random number generators or
  randomized inputs. Use fixed known vectors or fixed deterministic data.
- Add tests only when they cover needed behavior or prevent a regression.

## Security

- Treat all code here as educational, not production cryptography.
- Use a cryptographically secure random source for key generation and never use
  time-based or fixed seeds for real keys.
- Do not commit real private keys, secrets, or generated key pairs. Clearly
  mark fixed keys used by tests as test-only fixtures.
- Explain that raw RSA is insecure without padding. Do not claim that an
  implementation is production-ready unless it has actually been reviewed and
  uses appropriate standards.
- Do not paste private keys or other secrets into logs, issues, or test output.

## Adding or updating an implementation

1. Place it in `src/<language>/`, using a lowercase directory name where
   practical.
2. Include a local README with build, run, and test commands and the scope of
   the implementation.
3. Add or update tests for the changed behavior.
4. Update the implementation table in the root `README.md`.
5. Keep build output, packages, caches, and generated keys out of version
   control.

## Verification

Run the tests documented for the language you changed. If the language has no
test setup yet and you add an implementation, add one. Report the exact
commands you ran and any limitations you could not verify. Documentation-only
changes do not require a code test run, but links and commands should still be
checked.

Before finishing, confirm that tests pass where available, documentation is
updated, and no build artifacts or secrets were added.
