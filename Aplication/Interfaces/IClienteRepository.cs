using Freigth_Offers_Manager.Domain.Entities;

namespace Freigth_Offers_Manager.Aplication.Interfaces
{
    public interface IClienteRepository
    {
        Task<Cliente?> GetByIdAsync(int id);
        Task<IEnumerable<Cliente>> SearchAsync(string? nome, bool? ativo);
        Task AddAsync(Cliente cliente);
        Task UpdateAsync(Cliente cliente);
    }
}
