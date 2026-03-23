using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TareaCine.Models;

namespace TareaCine.Data
{
    public class CineRepository
    {
        private readonly string _dbString;

        public CineRepository(string connectionString) => _dbString = connectionString;

        public List<Cine> ListarSedes()
        {
            var lista = new List<Cine>();
            using var cn = new SqlConnection(_dbString);
            using var cmd = new SqlCommand("sp_getCines", cn) { CommandType = CommandType.StoredProcedure };
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Cine
                {
                    id = (int)dr["id"],
                    RazonSocial = dr["RazonSocial"].ToString().Trim(),
                    Salas = (int)dr["Salas"],
                    idDistrito = (int)dr["idDistrito"],
                    Direccion = dr["Direccion"].ToString().Trim(),
                    Telefonos = dr["Telefonos"].ToString().Trim(),
                    Detalle = dr["Detalle"].ToString().Trim()
                });
            }
            return lista;
        }

        public List<Pelicula> ConsultarCartelera(int estadoFiltro)
        {
            var films = new List<Pelicula>();
            using var cn = new SqlConnection(_dbString);
            using var cmd = new SqlCommand("sp_getPeliculas", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@idEstado", estadoFiltro);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                films.Add(new Pelicula
                {
                    id = (int)dr["id"],
                    Titulo = dr["Titulo"].ToString().Trim(),
                    Link = dr["Link"]?.ToString().Trim() ?? "",
                    Sinopsis = dr["Sinopsis"]?.ToString().Trim() ?? ""
                });
            }
            return films;
        }

        public Cine ObtenerSede(int idSede)
        {
            Cine c = null;
            using var cn = new SqlConnection(_dbString);
            using var cmd = new SqlCommand("sp_getCine", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@id", idSede);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                c = new Cine
                {
                    id = (int)dr["id"],
                    RazonSocial = dr["RazonSocial"].ToString().Trim(),
                    Salas = (int)dr["Salas"],
                    idDistrito = (int)dr["idDistrito"],
                    Direccion = dr["Direccion"].ToString().Trim(),
                    Telefonos = dr["Telefonos"].ToString().Trim(),
                    Detalle = dr["Detalle"].ToString().Trim()
                };
            }
            return c;
        }

        public List<CineTarifa> ListarCostos(int idCine)
        {
            var costos = new List<CineTarifa>();
            using var cn = new SqlConnection(_dbString);
            using var cmd = new SqlCommand("sp_getCineTarifas", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@idCine", idCine);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                costos.Add(new CineTarifa
                {
                    DiasSemana = dr["DiasSemana"].ToString().Trim(),
                    Precio = dr["Precio"].ToString().Trim()
                });
            }
            return costos;
        }

        public List<CinePelicula> ListarFunciones(int idCine)
        {
            var funciones = new List<CinePelicula>();
            using var cn = new SqlConnection(_dbString);
            using var cmd = new SqlCommand("sp_getCinePeliculas", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@idCine", idCine);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                funciones.Add(new CinePelicula
                {
                    Titulo = dr["Titulo"].ToString().Trim(),
                    Horarios = dr["Horarios"].ToString().Trim()
                });
            }
            return funciones;
        }

        public Pelicula ObtenerFichaTecnica(int codigo)
        {
            Pelicula p = null;
            using var cn = new SqlConnection(_dbString);
            using var cmd = new SqlCommand("sp_getPelicula", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@id", codigo);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                p = new Pelicula
                {
                    id = (int)dr["id"],
                    Titulo = dr["Titulo"].ToString().Trim(),
                    FechaEstreno = dr["FechaEstreno"].ToString().Trim(),
                    Director = dr["Director"].ToString().Trim(),
                    Generos = dr["Generos"].ToString().Trim(),
                    idClasificacion = Convert.ToInt32(dr["idClasificacion"]),
                    idEstado = Convert.ToInt32(dr["idEstado"]),
                    Duracion = dr["Duracion"].ToString().Trim(),
                    Link = dr["Link"]?.ToString().Trim() ?? "",
                    Reparto = dr["Reparto"]?.ToString().Trim() ?? "",
                    Sinopsis = dr["Sinopsis"]?.ToString().Trim() ?? "",
                    Geneross = dr["Geneross"].ToString().Trim()
                };
            }
            return p;
        }
    }
}