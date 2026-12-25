namespace RsaService.Contracts;

/// <summary>Options for generating an RSA key pair.</summary>
public sealed record GenerateKeyPairRequest
{
    /// <summary>Requested RSA key size in bits. Defaults to 2048.</summary>
    public int KeySizeBits { get; init; } = 2048;
}

/// <summary>An RSA key pair in PEM format.</summary>
public sealed record RsaKeyPairResponse
{
    /// <summary>PEM-encoded RSA public key.</summary>
    public required string PublicKey { get; init; }

    /// <summary>PEM-encoded RSA private key.</summary>
    public required string PrivateKey { get; init; }
}

/// <summary>Data to encrypt with an RSA public key.</summary>
public sealed record EncryptRequest
{
    /// <summary>Base64-encoded plaintext.</summary>
    public string? Plaintext { get; init; }

    /// <summary>PEM-encoded RSA public key.</summary>
    public string? PublicKey { get; init; }
}

/// <summary>Data encrypted with an RSA public key.</summary>
public sealed record EncryptResponse
{
    /// <summary>Base64-encoded ciphertext.</summary>
    public required string Ciphertext { get; init; }
}

/// <summary>Data to decrypt with an RSA private key.</summary>
public sealed record DecryptRequest
{
    /// <summary>Base64-encoded ciphertext.</summary>
    public string? Ciphertext { get; init; }

    /// <summary>PEM-encoded RSA private key.</summary>
    public string? PrivateKey { get; init; }
}

/// <summary>Data decrypted with an RSA private key.</summary>
public sealed record DecryptResponse
{
    /// <summary>Base64-encoded plaintext.</summary>
    public required string Plaintext { get; init; }
}