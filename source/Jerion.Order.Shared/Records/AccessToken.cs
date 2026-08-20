using System;

namespace Jerion.Order.Shared.Records;

public sealed record AccessToken(string Token, DateTime CreatedAt, DateTime ExpiresAt);