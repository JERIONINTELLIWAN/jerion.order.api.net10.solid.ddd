using System;
using System.Collections.Generic;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Domain.Entities;

public class Uf : BaseEntity
{
    public Uf(Guid regiaoId, string nome, string uf)
    {
        RegiaoId = regiaoId;
        Nome = nome;
        UF = uf;
    }

    public Uf() // ORM
    {
    }

    public Guid RegiaoId { get; private init; }
    public string Nome { get; private init; }
    public string UF { get; private init; }

    public Regiao Regiao { get; private init; }
    public IReadOnlyList<Cidade> Cidades { get; private init; }
}