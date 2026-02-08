namespace Freigth_Offers_Manager.Api.DTOs.Cliente
{
    public record UpdateClienteRequest(
      string Nome,
      string? Contato,
      string? Observacao
    );
}
