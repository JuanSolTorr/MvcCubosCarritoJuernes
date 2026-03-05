using Microsoft.EntityFrameworkCore;
using MvcCubosCarritoJuernes.Data;
using MvcCubosCarritoJuernes.Models;

namespace MvcCubosCarritoJuernes.Repositories
{
    public class CubosRepository
    {
        private CubosContext context;

        public CubosRepository(CubosContext context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {

            var consulta = from datos in this.context.Cubos
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Cubo> FindCuboAsync(int id)
        {
            var consulta = from datos in this.context.Cubos
                           where datos.idCubo == id
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task CreateCubosAsync(int idCubo, string nombre, string marca, string modelo, string imagen, int precio)
        {
            Cubo cubo = new Cubo();
            cubo.idCubo = idCubo;
            cubo.Nombre = nombre;
            cubo.Marca = marca;
            cubo.Modelo = modelo;
            cubo.Imagen = imagen;
            cubo.Precio = precio;
            await this.context.Cubos.AddAsync(cubo);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateCuboAsync(int id, string nombre, string marca, string modelo, string imagen, int precio)
        {
            Cubo cubo = await this.FindCuboAsync(id);
            cubo.Nombre = nombre;
            cubo.Marca = marca;
            cubo.Modelo = modelo;
            cubo.Imagen = imagen;
            cubo.Precio = precio;
            await this.context.SaveChangesAsync();
        }

        public async Task<List<Cubo>> GetCubosSessionAsync(List<int> idsCubos)
        {
            var consulta = from datos in this.context.Cubos
                           where idsCubos.Contains(datos.idCubo)
                           select datos;
            return await consulta.ToListAsync();
        }
    }
}
