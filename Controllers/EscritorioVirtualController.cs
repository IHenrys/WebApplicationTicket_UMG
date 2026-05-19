using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;

using WebApplicationTicket_UMG.Models.EscritorioVitual;

// Controlador API REST para gestionar Escritorios Virtuales
namespace WebApplicationTicket_UMG.Controllers
{
    // Prefijo de ruta: todas las peticiones inician con api/EscritorioVirtual
    [RoutePrefix("api/EscritorioVirtual")]
    public class EscritorioVirtualController : ApiController
    {
        // Cadena de conexion obtenida desde Web.config
        string cadena = ConfigurationManager.ConnectionStrings["CadenaSQL"].ConnectionString;

        // METODO: Insertar - POST api/EscritorioVirtual/Insertar
        [HttpPost]
        [Route("Insertar")]
        public IHttpActionResult Insertar([FromBody] csEstructuraEscritorioVirtual.requestEscritorioVirtual escritorio)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarEscritorioVirtual", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@nombre_pc", escritorio.nombre_pc);
                    cmd.Parameters.AddWithValue("@id_empleado", escritorio.id_empleado);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Escritorio virtual insertado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Listar - GET api/EscritorioVirtual/Listar
        [HttpGet]
        [Route("Listar")]
        public IHttpActionResult Listar()
        {
            try
            {
                List<csEstructuraEscritorioVirtual.requestEscritorioVirtual> lista = new List<csEstructuraEscritorioVirtual.requestEscritorioVirtual>();
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarEscritoriosVirtuales", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new csEstructuraEscritorioVirtual.requestEscritorioVirtual()
                        {
                            id_escritorio = Convert.ToInt32(dr["id_escritorio"]),
                            nombre_pc = dr["nombre_pc"].ToString(),
                            id_empleado = Convert.ToInt32(dr["id_empleado"])
                        });
                    }
                }
                return Ok(lista);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Editar - PUT api/EscritorioVirtual/Editar
        [HttpPut]
        [Route("Editar")]
        public IHttpActionResult Editar([FromBody] csEstructuraEscritorioVirtual.requestEscritorioVirtual escritorio)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EditarEscritorioVirtual", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_escritorio", escritorio.id_escritorio);
                    cmd.Parameters.AddWithValue("@nombre_pc", escritorio.nombre_pc);
                    cmd.Parameters.AddWithValue("@id_empleado", escritorio.id_empleado);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Escritorio virtual actualizado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Eliminar - POST api/EscritorioVirtual/Eliminar/{id}
        [HttpPost]
        [Route("Eliminar/{id}")]
        public IHttpActionResult Eliminar(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarEscritorioVirtual", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_escritorio", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Escritorio virtual eliminado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Buscar - GET api/EscritorioVirtual/Buscar/{id}
        [HttpGet]
        [Route("Buscar/{id}")]
        public IHttpActionResult Buscar(int id)
        {
            try
            {
                csEstructuraEscritorioVirtual.requestEscritorioVirtual escritorio = null;
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarEscritorioVirtual", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_escritorio", id);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        escritorio = new csEstructuraEscritorioVirtual.requestEscritorioVirtual()
                        {
                            id_escritorio = Convert.ToInt32(dr["id_escritorio"]),
                            nombre_pc = dr["nombre_pc"].ToString(),
                            id_empleado = Convert.ToInt32(dr["id_empleado"])
                        };
                    }
                }
                if (escritorio == null)
                    return Ok(new { mensaje = "Escritorio virtual no encontrado" });
                return Ok(escritorio);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}