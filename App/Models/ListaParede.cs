using System.Globalization;

namespace App.Models
{
    /// <summary>Vão na parede, em metros. X é a distância da borda esquerda e Base, a altura do chão.</summary>
    public record Vao(string Nome, decimal X, decimal Base, decimal Largura, decimal Altura);

    /// <summary>Tipo de tijolo. Comprimento é o da face que aparece na parede, em cm, já com a junta.</summary>
    public record TipoTijolo(string Codigo, string Nome, int PorM2, int Comprimento);

    /// <summary>
    /// Conta do material para levantar uma parede. É uma estimativa: o traço quem confirma é o pedreiro.
    /// </summary>
    public class ListaParede
    {
        public static readonly TipoTijolo[] Tipos =
        {
            new("9x19x19", "Tijolo 9×19×19", 25, 20),
            new("14x19x39", "Bloco 14×19×39", 13, 40)
        };

        // Área descontada por vão, em m²
        private const decimal AreaPorPorta = 1.6m;
        private const decimal AreaPorJanela = 1.5m;

        // Medidas do vão no desenho, em metros. O produto bate com a área descontada.
        private const decimal LarguraPorta = 0.80m;
        private const decimal AlturaPorta = 2.00m;
        private const decimal LarguraJanela = 1.20m;
        private const decimal AlturaJanela = 1.25m;

        private const decimal PerdaTijolos = 1.10m;
        private const decimal CimentoPorM2 = 3m;       // kg
        private const decimal CalPorM2 = 3m;           // kg
        private const decimal AreiaPorM2 = 0.02m;      // m³
        private const decimal SacoCimento = 50m;       // kg
        private const decimal SacoCal = 20m;           // kg
        private const decimal LataAreia = 18m;         // litros

        private const decimal MedidaMaxima = 100m;     // m
        private const int VaosMaximos = 50;

        // Texto digitado, devolvido aos campos
        public string? Largura { get; private set; }
        public string? Altura { get; private set; }
        public string? Portas { get; private set; }
        public string? Janelas { get; private set; }
        public TipoTijolo Tipo { get; private set; } = Tipos[0];

        public bool Exemplo { get; private set; }
        public string? Erro { get; private set; }
        public bool Calculada { get; private set; }

        public decimal ParedeLargura { get; private set; }
        public decimal ParedeAltura { get; private set; }
        public List<Vao> Vaos { get; } = new();

        public decimal Area { get; private set; }
        public int Tijolos { get; private set; }
        public int SacosCimento { get; private set; }
        public int SacosCal { get; private set; }
        public int LatasAreia { get; private set; }

        public static ListaParede Calcular(string? largura, string? altura, string? portas, string? janelas, string? tipo)
        {
            // Primeiro acesso: nada foi enviado, a tela mostra uma parede de exemplo
            var exemplo = largura == null && altura == null;
            if (exemplo)
                (largura, altura, portas, janelas) = ("5,00", "2,80", "1", "1");

            var lista = new ListaParede
            {
                Exemplo = exemplo,
                Largura = largura,
                Altura = altura,
                Portas = portas,
                Janelas = janelas,
                Tipo = Tipos.FirstOrDefault(t => t.Codigo == tipo) ?? Tipos[0]
            };

            if (!LerMedida(largura, out var l) || !LerMedida(altura, out var a) || l <= 0 || a <= 0 || l > MedidaMaxima || a > MedidaMaxima)
                return lista.ComErro("Informe largura e altura em metros, maiores que zero e até 100.");

            if (!LerQuantidade(portas, out var qtdPortas) || !LerQuantidade(janelas, out var qtdJanelas))
                return lista.ComErro("Portas e janelas: informe um número inteiro de 0 a 50.");

            if ((qtdPortas > 0 && a < AlturaPorta) || (qtdJanelas > 0 && a < AlturaJanela))
                return lista.ComErro("A parede é baixa demais: a porta tem 2,00 m de altura e a janela, 1,25 m.");

            var larguraDosVaos = qtdPortas * LarguraPorta + qtdJanelas * LarguraJanela;
            var area = l * a - qtdPortas * AreaPorPorta - qtdJanelas * AreaPorJanela;
            if (larguraDosVaos > l || area <= 0)
                return lista.ComErro("Essas portas e janelas não cabem lado a lado nessa parede.");

            // Sobra de parede dividida por igual entre as bordas e os vãos. A janela se alinha com o alto da porta.
            var folga = (l - larguraDosVaos) / (qtdPortas + qtdJanelas + 1);
            var x = folga;
            for (var i = 0; i < qtdPortas; i++, x += LarguraPorta + folga)
                lista.Vaos.Add(new Vao("Porta", x, 0, LarguraPorta, AlturaPorta));
            var peitoril = Math.Min(AlturaPorta, a) - AlturaJanela;
            for (var i = 0; i < qtdJanelas; i++, x += LarguraJanela + folga)
                lista.Vaos.Add(new Vao("Janela", x, peitoril, LarguraJanela, AlturaJanela));

            lista.ParedeLargura = l;
            lista.ParedeAltura = a;
            lista.Area = area;

            // Perda só nos tijolos. Compras sempre arredondadas para cima.
            lista.Tijolos = (int)Math.Ceiling(area * lista.Tipo.PorM2 * PerdaTijolos);
            lista.SacosCimento = (int)Math.Ceiling(area * CimentoPorM2 / SacoCimento);
            lista.SacosCal = (int)Math.Ceiling(area * CalPorM2 / SacoCal);
            lista.LatasAreia = (int)Math.Ceiling(area * AreiaPorM2 * 1000 / LataAreia);
            lista.Calculada = true;
            return lista;
        }

        /// <summary>Remonta uma lista guardada, com os materiais como foram gravados.</summary>
        public static ListaParede Reabrir(DtoListaParede salva)
        {
            var br = CultureInfo.GetCultureInfo("pt-BR");
            var lista = Calcular(salva.Largura.ToString("0.00##", br), salva.Altura.ToString("0.00##", br),
                salva.Portas.ToString(), salva.Janelas.ToString(), salva.TipoTijolo);

            lista.Area = (decimal)salva.Area;
            lista.Tijolos = salva.Tijolos;
            lista.SacosCimento = salva.SacosCimento;
            lista.SacosCal = salva.SacosCal;
            lista.LatasAreia = salva.LatasAreia;
            return lista;
        }

        private ListaParede ComErro(string erro)
        {
            Erro = erro;
            return this;
        }

        // Aceita vírgula ou ponto como separador decimal, qualquer que seja o idioma do servidor
        private static bool LerMedida(string? texto, out decimal valor)
        {
            return decimal.TryParse(texto?.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor);
        }

        // Campo vazio vale zero
        private static bool LerQuantidade(string? texto, out int quantidade)
        {
            quantidade = 0;
            return string.IsNullOrWhiteSpace(texto)
                || (int.TryParse(texto.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out quantidade) && quantidade <= VaosMaximos);
        }
    }
}
