namespace Freigth_Offers_Manager.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public string Contato { get; private set; }
        public string Observacao { get; private set; }
        public bool Ativo { get; private set; }
        

        protected Cliente() { } // EF Core

        public Cliente(string nome, string contato, string observacao)
        {
            Atualizar(nome, contato, observacao);
            Ativo = true;
        }

        public void Ativar()
        {
            Ativo = true;
        }

        public void Desativar()
        {
            Ativo = false;
        }

        public void Atualizar(string nome, string contato, string observacao)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do cliente é obrigatório.");

            Nome = nome;
            Contato = contato;
            Observacao = observacao;
        }
    }
}
