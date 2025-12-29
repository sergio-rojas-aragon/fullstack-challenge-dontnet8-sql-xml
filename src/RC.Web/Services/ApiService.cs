
using RC.Data.DTOs.Parsed;
using RC.Data.DTOs.Raw;
using RC.Web.Interfaces;

namespace RC.Web.Services
{
    public class ApiService : IApiService
    {
        private IHttpClientFactory _client;
        private HttpClient httpClient;
        private string apiUrl;

        public ApiService(IHttpClientFactory client)
        {
            _client = client;
            httpClient = _client.CreateClient();
            apiUrl = "https://localhost:7036/api/Region";

        }

        public async Task<List<RegionDTO>> GetRegionesAsync()
        {
            List<RegionDTO> regiones = new List<RegionDTO>();
            try
            {
                var response = await httpClient.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    regiones = await httpClient.GetFromJsonAsync<List<RegionDTO>>(apiUrl) ?? new List<RegionDTO>();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return regiones;
        }

        public async Task<List<ComunaInfoDTO>> GetComunasPorRegionAsync(int idRegion)
        {
            List<ComunaInfoDTO> comunas = new List<ComunaInfoDTO>();
            string url = $"{apiUrl}/{ idRegion}/comuna";
            try
            {
                var response = await httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    comunas = await httpClient.GetFromJsonAsync<List<ComunaInfoDTO>>(url) ?? new List<ComunaInfoDTO>();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return comunas;
        }



        public async Task<ComunaInfoDTO?> GetComunaByIdAsync(int idRegion, int idComuna)
        {
            ComunaInfoDTO comuna = new ComunaInfoDTO();
            string url = $"{apiUrl}/{idRegion}/comuna/{idComuna}";
            try
            {
                var response = await httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    comuna = await httpClient.GetFromJsonAsync<ComunaInfoDTO>(url) ?? new ComunaInfoDTO();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return comuna;
        }


        public async Task<bool> UpdateComunaAsync(ComunaInfoDTO comuna)
        {
            //ComunaInfoDTO comuna = new ComunaInfoDTO();
            string url = $"{apiUrl}/{comuna.idRegion}/comuna/";
            // "{idRegion}/comuna/"
            try
            {
                // public async Task<ActionResult> UpdateComuna(int idRegion, [FromBody] ComunaInfoDTO comuna)
                var response = await httpClient.PostAsJsonAsync(url, comuna);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
