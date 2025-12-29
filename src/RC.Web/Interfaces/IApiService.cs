

using RC.Data.DTOs.Parsed;
using RC.Data.DTOs.Raw;


namespace RC.Web.Interfaces
{
    public interface IApiService
    {
        Task<List<RegionDTO>> GetRegionesAsync();
        Task<List<ComunaInfoDTO>> GetComunasPorRegionAsync(int idRegion);
        Task<ComunaInfoDTO?> GetComunaByIdAsync(int idRegion, int idComuna);
        Task<bool> UpdateComunaAsync(ComunaInfoDTO comuna);
    }
}
