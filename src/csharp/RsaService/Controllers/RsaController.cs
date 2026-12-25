using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RsaService.Contracts;

namespace RsaService.Controllers;

/// <summary>RSA key generation and cipher operations.</summary>
[ApiController]
[Route("api/v1/rsa")]
public sealed class RsaController : ControllerBase
{
    /// <summary>Generates an RSA key pair.</summary>
    /// <param name="request">Key-generation options.</param>
    /// <response code="200">The generated RSA key pair.</response>
    /// <response code="501">The endpoint is not implemented yet.</response>
    [HttpPost("keys")]
    [ProducesResponseType(typeof(RsaKeyPairResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status501NotImplemented)]
    public IActionResult GenerateKeyPair(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)]
        GenerateKeyPairRequest? request = null)
    {
        return StubNotImplemented("RSA key-pair generation is not implemented yet.");
    }

    /// <summary>Encrypts plaintext with an RSA public key.</summary>
    /// <param name="request">The plaintext and public key to use.</param>
    /// <response code="200">The encrypted data.</response>
    /// <response code="501">The endpoint is not implemented yet.</response>
    [HttpPost("cipher/encrypt")]
    [ProducesResponseType(typeof(EncryptResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status501NotImplemented)]
    public IActionResult Encrypt(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)]
        EncryptRequest? request = null)
    {
        return StubNotImplemented("RSA encryption is not implemented yet.");
    }

    /// <summary>Decrypts ciphertext with an RSA private key.</summary>
    /// <param name="request">The ciphertext and private key to use.</param>
    /// <response code="200">The decrypted data.</response>
    /// <response code="501">The endpoint is not implemented yet.</response>
    [HttpPost("cipher/decrypt")]
    [ProducesResponseType(typeof(DecryptResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status501NotImplemented)]
    public IActionResult Decrypt(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)]
        DecryptRequest? request = null)
    {
        return StubNotImplemented("RSA decryption is not implemented yet.");
    }

    private ObjectResult StubNotImplemented(string detail)
    {
        return Problem(
            statusCode: StatusCodes.Status501NotImplemented,
            title: "Not implemented",
            detail: detail);
    }
}