using RC.Data.DTOs.Raw;


namespace RC.Data.Interfaces
{
    public interface IRegionesRepository
    {
        Task<List<RegionDTO>> GetRegiones();
        Task<RegionDTO?> GetRegionById(int idRegion);
    }
}
