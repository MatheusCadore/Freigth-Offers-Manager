using Freigth_Offers_Manager.Aplication.Interfaces;
using Freigth_Offers_Manager.Domain.Entities;
using Freigth_Offers_Manager.Infrstucture.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Freigth_Offers_Manager.Infrstucture.Repositories
{
    public class ClienteRepository : IClienteRepository 
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Cliente>> SearchAsync(string? nome, bool? ativo)
        {
            IQueryable<Cliente> query = _context.Clientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nome))
                query = query.Where(c => c.Nome.Contains(nome));

            if (ativo.HasValue)
                query = query.Where(c => c.Ativo == ativo.Value);

            return await query
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }

    }
}
