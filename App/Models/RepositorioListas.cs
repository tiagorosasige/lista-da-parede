using System.Collections.Concurrent;
using MongoDB.Bson;
using MongoDB.Driver;
using VendaERP.Core;
using VendaERP.Core.Models;

namespace App.Models
{
    public record ClienteErp(string Id, string Nome, string? Codigo);

    public interface IRepositorioListas
    {
        /// <summary>Verdadeiro quando os dados ficam só na memória.</summary>
        bool Exemplo { get; }

        /// <summary>
        /// Clientes com o texto no nome, em ordem de nome, até <see cref="RepositorioListasErp.ClientesNaBusca"/>.
        /// Sem texto, os primeiros do cadastro.
        /// </summary>
        List<ClienteErp> Clientes(string? busca);
        List<DtoListaParede> Ultimas(int quantidade);
        DtoListaParede? Abrir(string id);

        /// <summary>Grava uma vez só: repetir o mesmo Id não cria outra lista.</summary>
        void Guardar(DtoListaParede lista);
    }

    /// <summary>Banco do ERP. O cadastro de pessoas é só lido.</summary>
    public class RepositorioListasErp : IRepositorioListas
    {
        private readonly IServiceProvider _servicos;

        public RepositorioListasErp(IServiceProvider servicos) => _servicos = servicos;

        // Pedido só na hora do uso, para uma falha do banco não derrubar a conta
        private DBAccess Db => _servicos.GetRequiredService<DBAccess>();

        private IMongoCollection<DtoListaParede> Listas => Db.GetRepositoryFromType<DtoListaParede>().Collection;

        public bool Exemplo => false;

        /// <summary>Teto de clientes que a busca devolve: o cadastro nunca vem inteiro.</summary>
        public const int ClientesNaBusca = 50;

        // O BuscaTexto limita o tamanho do texto e trata os caracteres especiais. Texto vazio não filtra.
        public List<ClienteErp> Clientes(string? busca) => Db._repositoryPessoa.Collection
            .Find(Builders<DtoPessoa>.Filter.Eq(p => p.Cliente, true)
                & BuscaTexto.Filtro<DtoPessoa>(busca, p => p.NomeFantasia))
            .SortBy(p => p.NomeFantasia)
            .Limit(ClientesNaBusca)
            .Project(p => new ClienteErp(p.Id, p.NomeFantasia, p.Codigo))
            .ToList();

        public List<DtoListaParede> Ultimas(int quantidade) => Listas
            .Find(Builders<DtoListaParede>.Filter.Empty)
            .SortByDescending(l => l.Data)
            .Limit(Math.Clamp(quantidade, 1, UltimasMaximo))
            .ToList();

        private const int UltimasMaximo = 50;

        public DtoListaParede? Abrir(string id) =>
            ObjectId.TryParse(id, out _) ? Listas.Find(l => l.Id == id).FirstOrDefault() : null;

        public void Guardar(DtoListaParede lista)
        {
            try
            {
                Listas.InsertOne(lista);
            }
            catch (MongoWriteException e) when (e.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                // Clique repetido: a lista já está gravada
            }
        }
    }

    /// <summary>Dados de exemplo, só em desenvolvimento. Some quando o app reinicia.</summary>
    public class RepositorioListasExemplo : IRepositorioListas
    {
        private readonly ConcurrentDictionary<string, DtoListaParede> _listas = new();

        public bool Exemplo => true;

        private static readonly ClienteErp[] Cadastro =
        {
            new("000000000000000000000001", "Cliente Exemplo A", "1"),
            new("000000000000000000000002", "Cliente Exemplo B", "2"),
            new("000000000000000000000003", "Cliente Exemplo C", "3")
        };

        public List<ClienteErp> Clientes(string? busca) => Cadastro
            .Where(c => string.IsNullOrWhiteSpace(busca) || c.Nome.Contains(busca.Trim(), StringComparison.CurrentCultureIgnoreCase))
            .Take(RepositorioListasErp.ClientesNaBusca)
            .ToList();

        public List<DtoListaParede> Ultimas(int quantidade) =>
            _listas.Values.OrderByDescending(l => l.Data).Take(quantidade).ToList();

        public DtoListaParede? Abrir(string id) => _listas.TryGetValue(id, out var lista) ? lista : null;

        public void Guardar(DtoListaParede lista) => _listas.TryAdd(lista.Id, lista);
    }
}
