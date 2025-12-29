
using Microsoft.AspNetCore.Mvc;
using RC.Web.Interfaces;
using RC.Web.Models;


namespace RC.Web.Controllers
{
    public class ComunasController : Controller
    {
        private IApiService _apiService;

        public ComunasController(IApiService apiService)
        {

            _apiService = apiService;
        }

        // GET: RegionController
        public async Task<ActionResult> Index()
        {

            var model = new RegionComunaViewModel();
            try
            {
                model.Regiones = await _apiService.GetRegionesAsync();
               
            }
            catch (Exception)
            {

                throw;
            }

            
            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> Index(RegionComunaViewModel model)
        {

            model.Regiones = await _apiService.GetRegionesAsync();

            // Si el usuario seleccionó una región, traer las comunas
            if (model.idRegion.HasValue)
            {
                model.Comunas = await _apiService.GetComunasPorRegionAsync(model.idRegion.Value);
            }

            return View(model);
        }

        // GET: RegionController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: RegionController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: RegionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: RegionController/Edit/5
        public async Task<ActionResult> Edit(int idr,int idc)
        {
            var model = new ComunaViewModel();
            model.Comuna = await _apiService.GetComunaByIdAsync(idr, idc);
            return View(model);

        }

        // POST: RegionController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(ComunaViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }
                else {

                //actualiza
                   var result = await _apiService.UpdateComunaAsync(model.Comuna);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Error al actualizar la comuna.");
                        return View(model);
                    }

                }
            }
            catch
            {
                return View();
            }
        }

        // GET: RegionController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: RegionController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
