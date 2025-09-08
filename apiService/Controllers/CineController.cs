using apiService.Data;
using apiService.Model;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace apiService.Controllers
{
    [ApiController]
    [Route("cine")]
    public class CineController : ControllerBase
    {
        Db db = new Db("CineStar");


        [HttpGet("all")]
        public List<Cine> GetCines()
        {
            db.Sentencia("sp_getCines");
            DataTable dt = db.getDataTable();
            if (dt.Rows.Count == 0) return null;

            List<Cine> cines = new List<Cine>();
            foreach (DataRow dr in dt.Rows)
                cines.Add(new Cine(dr));

            return cines;

        }

        [HttpGet("{id}")]
        public Cine GetCine(int id)
        {
            db.Sentencia("sp_getCine " + id);

            DataTable dt = db.getDataTable();

            DataRow dr = dt.Rows[0];
            Cine cine = new Cine(dr);

            return cine;
        }


    }
}
