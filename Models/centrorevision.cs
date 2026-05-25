namespace semana2clase2.Models
{
    public class centrorevision
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        //relacion con tabla provincia
        public int ProvinciaId { get; set; }
        public Provincia Provincia { get; set; }

    }
}
