using System.Data;

namespace BE
{
    // Resultado de un reporte inteligente: los datos que se muestran en la grilla y en el PDF,
    // una explicacion de como se calcularon y una conclusion armada a partir de los datos
    public class ResultadoReporte
    {
        public string Titulo_389ME { get; set; }
        public string Descripcion_389ME { get; set; }
        public DataTable Datos_389ME { get; set; }
        public string Conclusion_389ME { get; set; }
    }
}
