using System;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Domain.Entities;

public class Cidade : BaseEntity
{
    public Cidade(Guid estadoId, string nome, int ibge)
    {
        EstadoId = estadoId;
        Nome = nome;
        Ibge = ibge;
    }

    public Cidade() // ORM
    {
    }

    public Guid EstadoId { get; private init; }
    public string Nome { get; private init; }
    public int Ibge { get; private init; }

    public Uf Estado { get; private init; }
}