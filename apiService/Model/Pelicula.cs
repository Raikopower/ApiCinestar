using System.Data;

namespace apiService.Model
{
    public class Pelicula
    {
        public int id { get; set; }
        public string Titulo { get; set; }
        public string Link { get; set; }
        public string Sinopsis { get; set; }


        public Pelicula(DataRow dr)
        {
            id = int.Parse(dr["id"].ToString());
            Titulo = dr["Titulo"].ToString();
            Link = dr["Link"].ToString();
            Sinopsis = dr["Sinopsis"].ToString();
        }
    }
}
