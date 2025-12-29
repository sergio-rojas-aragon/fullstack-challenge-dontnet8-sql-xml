
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RC.Data.Contexts;
using RC.Data.DTOs;
using RC.Data.DTOs.Parsed;
using RC.Data.DTOs.Raw;
using RC.Data.Interfaces;
using RC.Data.Services;
using Serilog;
using System.Data;

namespace RC.Data.Repositorys
{
    public class ComunasRepository : IComunasRepository
    {
        private readonly AppDbContext _context;
        private readonly ParseXmlService _xmlParse;

        public ComunasRepository(AppDbContext context)
        {
            _context = context;
            _xmlParse = new ParseXmlService();
        }

        /// <summary>Obtiene el listado de comunas por region</summary>
        public async Task<List<ComunaInfoDTO?>> GetComunasPorRegion(int idRegion)
        {
            try
            {
                var comunas = await _context.ComunaDTOs.FromSqlRaw($"EXEC SP_GetComunasByRegion @idRegion = {idRegion}").ToListAsync();

                var resultado = new List<ComunaInfoDTO>();
                foreach (var c in comunas)
                {
                    resultado.Add(_xmlParse.GetParsedXmlFromComuna(c));
                }


                return resultado;
            } catch (SqlException ex){

                Log.Error(ex, "Error al consultar el listado de comunas");
                throw new InvalidOperationException("Error al consultar el listado de comunas", ex);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error inesperado al consultar el listado de comunas");
                throw new InvalidOperationException("Error inesperado al consultar el listado de comunas", ex);
            }

        }

        public async Task<ComunaInfoDTO?> GetComuna(int idRegion, int idComuna)
        {
            var resultado = new ComunaInfoDTO();
            try
            {

                var comuna = await _context.ComunaDTOs.FromSqlRaw($"EXEC SP_GetComuna @idRegion = {idRegion}, @idComuna = {idComuna}").ToListAsync();

                if (comuna != null)
                {
                    resultado = _xmlParse.GetParsedXmlFromComuna(comuna.FirstOrDefault());
                }

                return resultado;
            }
            catch (SqlException ex)
            {

                Log.Error(ex, "Error al consultar por comuna");
                throw new InvalidOperationException("Error al consultar por comuna", ex);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error inesperado al  consultar por comuna");
                throw new InvalidOperationException("Error inesperado al  consultar por comuna", ex);

            }
        }

        public async Task<bool> UpdateComuna(int idRegion, ComunaInfoDTO comunaInfo)
        {
            try
            {
                var comuna = new ComunaDTO
                {
                    idComuna = comunaInfo.idComuna,
                    idRegion = idRegion,
                    Comuna = comunaInfo.Comuna,
                    InformacionAdicional = _xmlParse.ToXml(new InfoParseDTO { Densidad = comunaInfo.Densidad, Poblacion = comunaInfo.Poblacion, Superficie = comunaInfo.Superficie })
                };
                DataTable dt = CrearDataTableParaComuna(comuna);
                var paramComuna = new SqlParameter
                {
                    ParameterName = "@DatosComuna",
                    SqlDbType = SqlDbType.Structured,
                    TypeName = "TipoActualizacionComuna",
                    Value = dt
                };

                var sql = "EXEC dbo.SP_MERGEComuna @DatosComuna";

                int filasAfectadas = await _context.Database.ExecuteSqlRawAsync(sql, new object[] { paramComuna });
                return true;
            }
            catch (SqlException ex)
            {

                Log.Error(ex, "Error al realizar MERGE a comuna");
                throw new InvalidOperationException("Error al realizar MERGE a comuna", ex);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error inesperado al realizar MERGE a comuna");
                throw new InvalidOperationException("Error inesperado al realizar MERGE a comuna", ex);

            }

        }
        
        private DataTable CrearDataTableParaComuna(ComunaDTO comuna)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("idComuna", typeof(int));
            dt.Columns.Add("idRegion", typeof(int));
            dt.Columns.Add("Comuna", typeof(string));
            dt.Columns.Add("InformacionAdicional", typeof(string));

            // Añadir el único registro
            dt.Rows.Add(
                comuna.idComuna,
                comuna.idRegion,
                comuna.Comuna,
                comuna.InformacionAdicional
            );
            return dt;
        }

    }
}
