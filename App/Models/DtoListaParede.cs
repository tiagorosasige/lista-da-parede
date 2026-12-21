using MongoDB.Bson.Serialization.Attributes;
using VendaERP.Core;

namespace App.Models
{
    /// <summary>Lista guardada. A coleção no banco do ERP tem o nome da classe: DtoListaParede.</summary>
    public class DtoListaParede : Entity
    {
        /// <summary>Gravada em UTC, mostrada no horário de Brasília.</summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime Data { get; set; }

        public string ClienteId { get; set; } = "";
        public string Cliente { get; set; } = "";

        // Medidas
        public double Largura { get; set; }
        public double Altura { get; set; }
        public int Portas { get; set; }
        public int Janelas { get; set; }
        public string TipoTijolo { get; set; } = "";
        public double Area { get; set; }

        // Materiais
        public int Tijolos { get; set; }
        public int SacosCimento { get; set; }
        public int SacosCal { get; set; }
        public int LatasAreia { get; set; }
    }
}
