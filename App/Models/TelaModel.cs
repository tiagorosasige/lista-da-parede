namespace App.Models
{
    /// <summary>Tudo o que a tela mostra.</summary>
    public class TelaModel
    {
        public ListaParede Lista { get; set; } = null!;
        public bool ModoExemplo { get; set; }

        /// <summary>Nome como aparece no campo (único) e o cliente correspondente.</summary>
        public Dictionary<string, ClienteErp> Clientes { get; set; } = new();
        public List<DtoListaParede> Ultimas { get; set; } = new();

        /// <summary>Preenchida quando a tela mostra uma lista já guardada.</summary>
        public DtoListaParede? Guardada { get; set; }

        public string? Cliente { get; set; }

        /// <summary>Id que a lista terá ao ser guardada. O mesmo em cliques repetidos.</summary>
        public string Chave { get; set; } = "";

        public List<string> Avisos { get; } = new();
    }

    public static class Brasilia
    {
        private static readonly TimeZoneInfo Fuso = Procurar();

        private static TimeZoneInfo Procurar()
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo"); }
            catch (TimeZoneNotFoundException) { return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"); }
        }

        public static string Formatar(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Fuso).ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
    }
}
