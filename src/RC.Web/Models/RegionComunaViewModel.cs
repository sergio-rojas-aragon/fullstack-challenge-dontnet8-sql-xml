
using RC.Data.DTOs.Parsed;
using RC.Data.DTOs.Raw;

namespace RC.Web.Models
{
    public class RegionComunaViewModel
    {
        public int? idRegion { get; set; }
        public int? idComuna { get; set; }

        public List<RegionDTO> Regiones { get; set; }
        public List<ComunaInfoDTO> Comunas { get; set; }
    }
}
