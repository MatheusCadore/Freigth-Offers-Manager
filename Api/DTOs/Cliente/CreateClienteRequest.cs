namespace Freigth_Offers_Manager.Api.DTOs.Cliente
{
    public record CreateClienteRequest(
      string Nome,
      string? Contato,
      string? Observacao
    );
}
