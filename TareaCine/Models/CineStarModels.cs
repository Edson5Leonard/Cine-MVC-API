using System.Collections.Generic;

namespace TareaCine.Models
{
    public class Pelicula
    {
        public int id { get; set; }
        public string Titulo { get; set; }
        public string FechaEstreno { get; set; }
        public string Director { get; set; }
        public string Generos { get; set; }
        public int idClasificacion { get; set; }
        public int idEstado { get; set; }
        public string Duracion { get; set; }
        public string Link { get; set; }
        public string Reparto { get; set; }
        public string Sinopsis { get; set; }
        public string Geneross { get; set; } 
    }

    public class Cine
    {
        public int id { get; set; }
        public string RazonSocial { get; set; }
        public int Salas { get; set; }
        public int idDistrito { get; set; }
        public string Direccion { get; set; }
        public string Telefonos { get; set; }
        public string Detalle { get; set; } 
    }

    public class CineTarifa
    {
        public string DiasSemana { get; set; }
        public string Precio { get; set; } 
    }

    public class CinePelicula
    {
        public string Titulo { get; set; }
        public string Horarios { get; set; }
    }
    public class CineViewModel
    {
        public Cine Cine { get; set; }
        public List<CineTarifa> Tarifas { get; set; }
        public List<CinePelicula> Peliculas { get; set; }
    }
}
