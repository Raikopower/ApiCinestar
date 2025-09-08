using apiService.Data;
using apiService.Model;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace apiService.Controllers
{

    [ApiController]
    [Route("pelicula")]
    public class PeliculaController : ControllerBase
    {
        Db db = new Db("CineStar");

        [HttpGet("all/{id}")]
        public List<Pelicula> GetPeliculas(string id)
        {
            db.Sentencia("sp_getPeliculas "+id);
            DataTable dt = db.getDataTable();
            if (dt.Rows.Count == 0) return null;

            List<Pelicula> peliculas = new List<Pelicula>();
            foreach (DataRow dr in dt.Rows)
                peliculas.Add(new Pelicula(dr));

            return peliculas;
        }


        [HttpGet("{id}")]
        public Pelicula GetPelicula(string id)
        {
            db.Sentencia("sp_getPelicula " + id);
            DataTable dt = db.getDataTable();

            DataRow dr = dt.Rows[0];
            Pelicula pelicula = new Pelicula(dr);

            return pelicula;
        }


    }
}
