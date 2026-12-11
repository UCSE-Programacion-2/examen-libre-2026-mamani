namespace CurlAndMilanesa.Domain.Memberships;

public enum MembershipStatus { Active, Cancelled }

public sealed record Membership(string Id, string UserId, string OrderId, int ProductId, string ProductName,
  DateTimeOffset StartsAtUtc, DateTimeOffset EndsAtUtc, MembershipStatus Status);
