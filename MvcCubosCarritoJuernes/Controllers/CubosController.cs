using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MvcCubosCarritoJuernes.Models;
using MvcCubosCarritoJuernes.Repositories;
using MvcCubosCarritoJuernes.Extentions;

namespace MvcCubosCarritoJuernes.Controllers
{
    public class CubosController : Controller
    {
        private CubosRepository repo;
        private IMemoryCache memoryCache;

        public CubosController(CubosRepository repo, IMemoryCache memoryCache)
        {
            this.repo = repo;
            this.memoryCache = memoryCache;
        }
        public async Task<IActionResult> Index(int? idcubo, int? idfavorito)
        {
            if (idfavorito != null)
            {
                // Como estoy almacenando en cache vamos a guardar directamente los objetos en lugar de los ids
                List<Cubo> cubosFavoritos;
                if (this.memoryCache.Get("FAVORITOS") == null)
                {
                    // No existe nada en cache
                    cubosFavoritos = new List<Cubo>();
                }
                else
                {
                    // Recuperamos el cache
                    cubosFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                }
                // Buscamos al empleado para guardarlo
                Cubo cuboFavorito = await this.repo.FindCuboAsync(idfavorito.Value);
                cubosFavoritos.Add(cuboFavorito);
                this.memoryCache.Set("FAVORITOS", cubosFavoritos);
            }
            if (idcubo != null)
            {
                //ALMACENAMOS LO MINIMO...
                List<int> idsCubosList;
                if (HttpContext.Session.GetObject<List<int>>
                    ("IDSCUBOS") != null)
                {
                    //RECUPERAMOS LA COLECCION
                    idsCubosList = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
                }
                else
                {
                    //CREAMOS LA COLECCION
                    idsCubosList = new List<int>();
                }
                //ALMACENAMOS EL ID DEL EMPLEADO
                idsCubosList.Add(idcubo.Value);
                //ALMACENAMOS EN SESSION LOS DATOS
                HttpContext.Session.SetObject("IDSCUBOS", idsCubosList);
            }
            List<Cubo> cubos = await this.repo.GetCubosAsync();
            return View(cubos);
        }

        public async Task<IActionResult> CubosAlmacenados(int? ideliminar)
        {
            //RECUPERAMOS LA COLECCION DE SESSION
            List<int> idsCubos =
                HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            if (idsCubos == null)
            {
                ViewData["MENSAJE"] = "No existen empleados en Session";
                return View();
            }
            else
            {
                // Preguntamos si hemos recibido algún dato para eliminar
                if (ideliminar != null)
                {
                    idsCubos.Remove(ideliminar.Value);
                    // Si no tenemos empleados en session, nuesta coleccion existe y se queda a 0
                    // Eliminamos session
                    if (idsCubos.Count == 0)
                    {
                        HttpContext.Session.Remove("IDSCUBOS");
                    }
                    else
                    {
                        // Actualizamos session
                        HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
                    }
                }
                List<Cubo> cubos = await this.repo.GetCubosSessionAsync(idsCubos);
                return View(cubos);
            }
        }


        public IActionResult CubosFavoritos(int? ideliminar)
        {
            if (ideliminar != null)
            {
                List<Cubo> cubosFavoritos =
                    this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                // Buscamos al empleado a eliminar su id
                if (cubosFavoritos != null)
                {
                    Cubo delete = cubosFavoritos.Find(z => z.idCubo == ideliminar.Value);
                    cubosFavoritos.Remove(delete);
                    if (cubosFavoritos.Count == 0)
                    {
                        this.memoryCache.Remove("FAVORITOS");
                    }
                    else
                    {
                        this.memoryCache.Set("FAVORITOS", cubosFavoritos);
                    }
                }
            }
            return View();
        }

        public async Task<IActionResult> Details(int id)
        {
            Cubo cubo = await this.repo.FindCuboAsync(id);
            return View(cubo);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Cubo cubo)
        {
            await this.repo.CreateCubosAsync(cubo.idCubo, cubo.Nombre, cubo.Marca, cubo.Modelo, cubo.Imagen, cubo.Precio);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            Cubo cubo = await this.repo.FindCuboAsync(id);
            return View(cubo);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Cubo cubo)
        {
            await this.repo.UpdateCuboAsync(cubo.idCubo, cubo.Nombre, cubo.Marca, cubo.Modelo, cubo.Imagen, cubo.Precio);
            return RedirectToAction("Index");
        }
    }
}
