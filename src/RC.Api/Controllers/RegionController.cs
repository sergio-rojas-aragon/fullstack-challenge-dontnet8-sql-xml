using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RC.Data.Contexts;
using RC.Data.DTOs.Parsed;
using RC.Data.DTOs.Raw;
using RC.Data.Interfaces;

namespace RC.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]

    //Fuerza a respuestas con XMLs
    [Produces("application/json")] 
    public class RegionController : ControllerBase
    {
        private IRegionesRepository _regionesRepository;
        private IComunasRepository _comunasRepository;
        private ILogger<RegionController> _logger;

        public RegionController(IRegionesRepository regionesRepository, IComunasRepository comunasRepository, ILogger<RegionController> logger)
        {
            _regionesRepository = regionesRepository;
            _comunasRepository = comunasRepository;
            _logger = logger;
        }
        
   
        [HttpGet]
        public async Task<ActionResult<List<RegionDTO>>> get()
        {
            var regiones = await _regionesRepository.GetRegiones();
            if (regiones == null || regiones.Count == 0)
            {
                return NotFound();
            }
            return Ok(regiones);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RegionDTO>> GetRegionById(int id)
        {
            var region = await _regionesRepository.GetRegionById(id);
            if (region == null)
            {
                _logger.LogInformation($"Region {id} no encontrada");
                return NotFound();
            }
            else
            {
                return Ok(region);
            }
        }


        [HttpGet("{idRegion:int}/comuna")]
        public async Task<ActionResult> GetComunasByRegion(int idRegion)
        {

            var comunas = await _comunasRepository.GetComunasPorRegion(idRegion);
            if (comunas == null)
            {
                _logger.LogInformation($"Comunas no encontradas para la region {idRegion}");
                return NotFound();
            }
            else
            {
                return Ok(comunas);
            }

        }

        [HttpGet("{idRegion:int}/comuna/{idComuna:int}")]
        public async Task<ActionResult> GetComuna(int idRegion, int idComuna)
        {

            var comuna = await _comunasRepository.GetComuna(idRegion, idComuna);
            if (comuna== null)
            {
                _logger.LogInformation($"comuna {idComuna} no encontrada para la region {idRegion}");
                return NotFound();
            }
            return Ok(comuna);


        }

        [HttpPost("{idRegion:int}/comuna/")]
        public async Task<ActionResult> UpdateComuna(int idRegion, [FromBody] ComunaInfoDTO comuna)
        {
            if (comuna == null) { 
                
                return BadRequest("El cuerpo de la peticion es obligatorio");

            }

            if (idRegion != comuna.idRegion)
            {
                // dejo un registro en el log
                _logger.LogWarning($"El idRegion {idRegion} no coincide con el idRegion {comuna.idRegion} del cuerpo de la peticion");
                return BadRequest("el idRegion debe coincidor con la informacion del cuerpo de la peticion");
            }

            var resultado = await _comunasRepository.UpdateComuna(idRegion, comuna);

            if (resultado)
            {
                return Ok(new { success=true });
            }
            else
            {
                _logger.LogError($"Devolvio false en la actualizacion de la comuna {comuna.idComuna}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al actualizar la comuna");
            }

        }
    }
}
