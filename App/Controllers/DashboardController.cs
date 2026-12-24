using App.Models;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System.Diagnostics;

namespace App.Controllers
{
    public class DashboardController : Controller
    {
        private const int QuantasUltimas = 10;

        private readonly IRepositorioListas _listas;
        private readonly IAntiforgery _antiforgery;
        private readonly ILogger<DashboardController> _log;

        public DashboardController(IRepositorioListas listas, IAntiforgery antiforgery, ILogger<DashboardController> log)
        {
            _listas = listas;
            _antiforgery = antiforgery;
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
                : ListaParede.Calcular(largura, altura, portas, janelas, tipo));
            tela.Guardada = guardada;
            tela.Cliente = guardada?.Cliente;
            if (naoAchou)
                tela.Avisos.Add("Não foi possível abrir essa lista.");

            return View(tela);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken] // Conferido abaixo, porque o modo de exemplo não usa cookie
        public async Task<IActionResult> Guardar(string? largura, string? altura, string? portas, string? janelas, string? tipo,
            string? cliente, string? chave)
        {
            // A prévia do VS Code não manda cookie, então o modo de exemplo dispensa o antiforgery
            if (!_listas.Exemplo && !await _antiforgery.IsRequestValidAsync(HttpContext))
                return BadRequest("A página expirou. Volte, atualize e tente de novo.");

            // A conta é refeita no servidor: nenhum material vem do navegador
            var tela = Montar(ListaParede.Calcular(largura, altura, portas, janelas, tipo));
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

        private TelaModel Montar(ListaParede lista)
        {
            var tela = new TelaModel { Lista = lista, ModoExemplo = _listas.Exemplo, Chave = ObjectId.GenerateNewId().ToString() };

            if (!Tentar(() => tela.Clientes = PorNome(_listas.Clientes())))
                tela.Avisos.Add("Não foi possível ler o cadastro de clientes do ERP.");

            if (!Tentar(() => tela.Ultimas = _listas.Ultimas(QuantasUltimas)))
                tela.Avisos.Add("Não foi possível ler as últimas listas.");

            return tela;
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
