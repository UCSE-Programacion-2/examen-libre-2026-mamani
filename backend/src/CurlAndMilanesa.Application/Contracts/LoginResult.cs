using CurlAndMilanesa.Domain.Users;

namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Reúne la cuenta autenticada y sus tokens.</summary>
public sealed record LoginResult(User User, TokenPair Tokens);
