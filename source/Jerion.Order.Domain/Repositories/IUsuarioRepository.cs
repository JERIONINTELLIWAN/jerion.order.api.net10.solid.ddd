using System.Threading.Tasks;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Domain.ValueObjects;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Domain.Repositories;

public interface IUsuarioRepository : IAsyncRepository<Usuario>
{
    Task<Usuario> ObterPorEmailAsync(Email email);
    Task<Usuario> ObterPorTokenAtualizacaoAsync(string tokenAtualizacao);
    Task<bool> VerificarSeEmailExisteAsync(Email email);
}