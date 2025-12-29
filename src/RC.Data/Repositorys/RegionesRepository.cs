using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RC.Data.Contexts;
using RC.Data.DTOs.Raw;
using RC.Data.Interfaces;
using Serilog;

namespace RC.Data.QueryModels
{
    // inyeccion de dependencias con .net8
    public class RegionesRepository(AppDbContext context) : IRegionesRepository
    {

        public async Task<List<RegionDTO>> GetRegiones()
        {
            try
            {
                var regiones = await context.RegionDTOs.FromSqlRaw("EXEC [SP_ListarRegiones]").ToListAsync();
                return regiones;
            }
            catch (SqlException ex)
            {

                Log.Error(ex, "Error al consultar el listado de regiones");
                throw new InvalidOperationException("Error al consultar el listado de regiones", ex);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error inesperado al listado de regiones");
                throw new InvalidOperationException("Error inesperado al listado de regiones", ex);
            }

        }

        public async Task<RegionDTO?> GetRegionById(int idRegion)
        {
            try
            {
                var region = await context.RegionDTOs.FromSqlRaw($"EXEC SP_GetRegion @idRegion = {idRegion}").ToListAsync();
                return region.FirstOrDefault();
            }
            catch (SqlException ex)
            {

                Log.Error(ex, "Error al obtener una region");
                throw new InvalidOperationException("Error al obtener una region", ex);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error inesperado al obtener una region");
                throw new InvalidOperationException("Error inesperado al obtener una region", ex);
            }


        }


    }
}
