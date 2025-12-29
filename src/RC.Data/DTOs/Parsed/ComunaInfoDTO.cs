
namespace RC.Data.DTOs.Parsed
{

    /// <summary>para enviar y recibir la informacion pareseada del xml</summary>
    public class ComunaInfoDTO
    {
        public int idComuna { get; set; }
        public int idRegion { get; set; }
        public string Comuna { get; set; }
        public double Superficie { get; set; }
        public double Poblacion { get; set; }
        public double Densidad { get; set; }
    }
}
