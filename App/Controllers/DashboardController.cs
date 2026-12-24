using App.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace App.Controllers
{
    public class DashboardController : Controller
    {
        private const int QuantasUltimas = 10;

        private const int NomeDoClienteMaximo = 200;

        // O que a tela acrescenta ao nome repetido: " (código)" e " [Id]". Sai antes de buscar no cadastro.
        private static readonly Regex SufixoDoNome = new(@"(\s*\([^()]*\))?(\s*\[[^\[\]]*\])?$",
            RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(200));

        private readonly IRepositorioListas _listas;
        private readonly ILogger<DashboardController> _log;

        public DashboardController(IRepositorioListas listas, ILogger<DashboardController> log)
        {
            _listas = listas;
            _log = log;
        }

        [HttpGet]
        public IActionResult Index(string? largura, string? altura, string? portas, string? janelas, string? tipo, string? lista)
        {
            DtoListaParede? guardada = null;
            var naoAchou = false;
            if (lista != null)
            {
                Tentar(() => guardada = _listas.Abrir(lista));
                naoAchou = guardada == null;
            }

            var tela = Montar(guardada != null
                ? ListaParede.Reabrir(guardada)
                : ListaParede.Calcular(largura, altura, portas, janelas, tipo), null);
            tela.Guardada = guardada;
            tela.Cliente = guardada?.Cliente;
            if (naoAchou)
                tela.Avisos.Add("Não foi possível abrir essa lista.");

            return View(tela);
        }

        /// <summary>Nomes de clientes para o campo, buscados no cadastro conforme a pessoa digita.</summary>
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Clientes(string? busca)
        {
            var nomes = new List<string>();
            Tentar(() => nomes = PorNome(_listas.Clientes(Termo(busca))).Keys.ToList());
            return Json(nomes);
        }

        // O código antifalsificação é conferido pelo filtro que o Program.cs liga para o app todo.
        [HttpPost]
        public IActionResult Guardar(string? largura, string? altura, string? portas, string? janelas, string? tipo,
            string? cliente, string? chave)
        {
            if (cliente?.Length > NomeDoClienteMaximo)
                cliente = null;

            // A conta é refeita no servidor: nenhum material vem do navegador
            var tela = Montar(ListaParede.Calcular(largura, altura, portas, janelas, tipo), cliente);
            tela.Cliente = cliente;
            if (ObjectId.TryParse(chave, out _))
                tela.Chave = chave!;

            var calculo = tela.Lista;
            if (!calculo.Calculada || calculo.Exemplo)
                return View("Index", tela);

            if (cliente == null || !tela.Clientes.TryGetValue(cliente.Trim(), out var escolhido))
            {
                tela.Avisos.Add("Escolha um cliente do cadastro do ERP.");
                return View("Index", tela);
            }

            var nova = new DtoListaParede
            {
                Id = tela.Chave,
                Data = DateTime.UtcNow,
                ClienteId = escolhido.Id,
                Cliente = escolhido.Nome,
                Largura = (double)calculo.ParedeLargura,
                Altura = (double)calculo.ParedeAltura,
                Portas = calculo.Vaos.Count(v => v.Nome == "Porta"),
                Janelas = calculo.Vaos.Count(v => v.Nome == "Janela"),
                TipoTijolo = calculo.Tipo.Codigo,
                Area = (double)calculo.Area,
                Tijolos = calculo.Tijolos,
                SacosCimento = calculo.SacosCimento,
                SacosCal = calculo.SacosCal,
                LatasAreia = calculo.LatasAreia
            };

            if (!Tentar(() => _listas.Guardar(nova)))
            {
                tela.Avisos.Add("Não foi possível guardar. Tente de novo.");
                return View("Index", tela);
            }

            // Redireciona para que atualizar a página não envie de novo
            return RedirectToAction(nameof(Index), new { lista = nova.Id });
        }

        /// <summary>
        /// O cadastro não vem inteiro: a tela recebe os clientes que têm o texto digitado no nome, até o
        /// teto da busca. Sem texto, ou sem nenhum achado, vêm os primeiros em ordem de nome.
        /// </summary>
        private TelaModel Montar(ListaParede lista, string? clienteDigitado)
        {
            var tela = new TelaModel { Lista = lista, ModoExemplo = _listas.Exemplo, Chave = ObjectId.GenerateNewId().ToString() };

            var lidos = Tentar(() =>
            {
                var termo = Termo(clienteDigitado);
                var achados = _listas.Clientes(termo);
                if (achados.Count == 0 && !string.IsNullOrEmpty(termo))
                    achados = _listas.Clientes(null);
                tela.Clientes = PorNome(achados);
            });
            if (!lidos)
                tela.Avisos.Add("Não foi possível ler o cadastro de clientes do ERP.");

            if (!Tentar(() => tela.Ultimas = _listas.Ultimas(QuantasUltimas)))
                tela.Avisos.Add("Não foi possível ler as últimas listas.");

            return tela;
        }

        private static string? Termo(string? digitado)
        {
            if (string.IsNullOrWhiteSpace(digitado) || digitado.Length > NomeDoClienteMaximo)
                return null;

            return SufixoDoNome.Replace(digitado.Trim(), "").Trim();
        }

        // Nomes repetidos no cadastro ganham o código, ou o fim do Id, para não haver troca de cliente
        private static Dictionary<string, ClienteErp> PorNome(List<ClienteErp> clientes)
        {
            var porNome = new Dictionary<string, ClienteErp>();
            foreach (var grupo in clientes.Where(c => !string.IsNullOrWhiteSpace(c.Nome)).GroupBy(c => c.Nome.Trim()))
                foreach (var c in grupo)
                {
                    var nome = grupo.Count() == 1 ? grupo.Key : $"{grupo.Key} ({(string.IsNullOrWhiteSpace(c.Codigo) ? c.Id : c.Codigo)})";
                    if (!porNome.TryAdd(nome, c))
                        porNome.TryAdd($"{nome} [{c.Id}]", c);
                }
            return porNome;
        }

        private bool Tentar(Action acao)
        {
            try
            {
                acao();
                return true;
            }
            catch (Exception e)
            {
                _log.LogError(e, "Falha ao acessar o banco do ERP");
                return false;
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
