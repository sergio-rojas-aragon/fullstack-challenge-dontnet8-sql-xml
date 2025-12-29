using RC.Data.DTOs.Parsed;
using RC.Data.DTOs.Raw;
namespace RC.Data.Interfaces
{
    public interface IComunasRepository
    {
        Task<List<ComunaInfoDTO?>> GetComunasPorRegion(int idRegion);
        Task<ComunaInfoDTO?> GetComuna(int idRegion, int idComuna);
        Task<bool> UpdateComuna(int idRegion, ComunaInfoDTO comuna);
    }
}
