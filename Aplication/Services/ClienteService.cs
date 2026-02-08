using Freigth_Offers_Manager.Aplication.Interfaces;
using Freigth_Offers_Manager.Domain.Entities;

namespace Freigth_Offers_Manager.Aplication.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CriarAsync(string nome, string contato, string observacao)
        {
            var cliente = new Cliente(nome, contato, observacao);
            await _repository.AddAsync(cliente);
            return cliente.Id;
        }

        public async Task AtualizarAsync(int id, string nome, string contato, string observacao)
        {
            var cliente = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Cliente não encontrado");

            cliente.Atualizar(nome, contato, observacao);
            await _repository.UpdateAsync(cliente);
        }

        public async Task AtivarAsync(int id)
        {
            var cliente = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Cliente não encontrado");

            cliente.Ativar();
            await _repository.UpdateAsync(cliente);
        }

        public async Task DesativarAsync(int id)
        {
            var cliente = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Cliente não encontrado");

            cliente.Desativar();
            await _repository.UpdateAsync(cliente);
        }

        public Task<IEnumerable<Cliente>> BuscarAsync(string? nome, bool? ativo)
            => _repository.SearchAsync(nome, ativo);
    
    }
}
