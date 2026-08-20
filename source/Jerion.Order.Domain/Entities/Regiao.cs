using System.Collections.Generic;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Domain.Entities;

public class Regiao : BaseEntity
{
    public Regiao(string nome) =>
        Nome = nome;

    public Regiao() // ORM
    {
    }

    public string Nome { get; private init; }

    public IReadOnlyList<Uf> Estados { get; private init; }
}