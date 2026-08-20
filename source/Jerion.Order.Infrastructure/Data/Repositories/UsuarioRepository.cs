using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Domain.Repositories;
using Jerion.Order.Domain.ValueObjects;
using Jerion.Order.Infrastructure.Data.Context;
using Jerion.Order.Infrastructure.Data.Repositories.Common;

namespace Jerion.Order.Infrastructure.Data.Repositories;

public class UsuarioRepository(JerionContext context) : EfRepository<Usuario>(context), IUsuarioRepository
{
    public override async Task<Usuario> GetByIdAsync(Guid id, bool readOnly = false) =>
        await (readOnly ? DbSet.AsNoTracking() : DbSet.AsQueryable())
            .Include(u => u.Tokens.OrderByDescending(t => t.ExpiraEm))
            .FirstOrDefaultAsync(u => u.Id == id);

    public async Task<Usuario> ObterPorEmailAsync(Email email) =>
        await DbSet
            .Include(u => u.Tokens.OrderByDescending(t => t.ExpiraEm))
            .FirstOrDefaultAsync(u => u.Email.Address == email.Address);

    public async Task<Usuario> ObterPorTokenAtualizacaoAsync(string tokenAtualizacao)
    {
        var user = await DbSet
            .AsNoTracking()
            .Include(u => u.Tokens)
            .FirstOrDefaultAsync(u => u.Tokens.Any(t => t.Atualizacao == tokenAtualizacao));

        return user;
    }

    public async Task<bool> VerificarSeEmailExisteAsync(Email email) =>
        await DbSet
            .AsNoTracking()
            .AnyAsync(u => u.Email.Address == email.Address);
}