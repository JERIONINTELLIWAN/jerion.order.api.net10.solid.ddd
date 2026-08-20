using Jerion.Order.Shared.Messages;

namespace Jerion.Order.Application.Responses;

public class UfResponse : IResponse
{
    public string Regiao { get; set; }
    public string Uf { get; set; }
    public string Nome { get; set; }
}