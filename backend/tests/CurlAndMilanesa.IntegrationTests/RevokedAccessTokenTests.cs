using CurlAndMilanesa.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CurlAndMilanesa.IntegrationTests;

public sealed class RevokedAccessTokenTests : IDisposable
{
  private readonly MongoTestDatabase database = new();

  public void Dispose() => database.Dispose();

  [Fact]
  public async Task Revoked_token_is_reported_revoked_and_unknown_token_is_not()
  {
    await database.SeedAsync(productStock: 1);
    var revoked = database.Provider.GetRequiredService<IRevokedAccessTokenRepository>();

    await revoked.RevokeAsync("jti-1", DateTimeOffset.UtcNow.AddMinutes(15), CancellationToken.None);

    Assert.True(await revoked.IsRevokedAsync("jti-1", CancellationToken.None));
    Assert.False(await revoked.IsRevokedAsync("jti-otro", CancellationToken.None));
  }

  [Fact]
  public async Task Revoking_the_same_token_twice_is_harmless()
  {
    await database.SeedAsync(productStock: 1);
    var revoked = database.Provider.GetRequiredService<IRevokedAccessTokenRepository>();
    var expires = DateTimeOffset.UtcNow.AddMinutes(15);

    await revoked.RevokeAsync("jti-2", expires, CancellationToken.None);
    await revoked.RevokeAsync("jti-2", expires, CancellationToken.None);

    Assert.True(await revoked.IsRevokedAsync("jti-2", CancellationToken.None));
  }
}
