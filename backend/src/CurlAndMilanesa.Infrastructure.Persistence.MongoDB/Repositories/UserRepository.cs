using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Domain.Users;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sessions;
using MongoDB.Driver;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Repositories;

/// <summary>Persiste y consulta usuarios en MongoDB.</summary>
internal sealed class UserRepository(IMongoDatabase db) : MongoRepository<UserDocument>(db.GetCollection<UserDocument>("users")), IUserRepository
{
  /// <summary>Busca un usuario por identificador.</summary>
  public async Task<User?> GetByIdAsync(string id, CancellationToken ct)
  {
    var d = await base.GetByIdAsync(id, ct);
    return d is null ? null : UserMapper.ToDomain(d);
  }

  /// <summary>Busca un usuario por correo. La comparación ignora mayúsculas para encontrar cuentas guardadas sin normalizar.</summary>
  public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
  {
    var normalized = email.Trim().ToLowerInvariant();
    var filter = Builders<UserDocument>.Filter.Eq(userDocument => userDocument.Email, normalized);
    var options = new FindOptions { Collation = new Collation("en", strength: CollationStrength.Secondary) };
    var d = await Collection.FindInSession(filter, options).FirstOrDefaultAsync(ct);
    return d is null ? null : UserMapper.ToDomain(d);
  }

  /// <summary>Guarda un usuario y traduce conflictos de correo duplicado.</summary>
  public async Task InsertAsync(User user, CancellationToken ct)
  {
    try { await base.InsertAsync(UserMapper.ToDocument(user), ct); }

    catch (MongoWriteException e) when (e.WriteError.Code == 11000)
    {
      throw new EmailAlreadyRegisteredException();
    }
  }
  /// <summary>Actualiza un usuario existente.</summary>
  public Task ReplaceAsync(User user, CancellationToken ct) => base.ReplaceAsync(user.Id, UserMapper.ToDocument(user), ct);
}
