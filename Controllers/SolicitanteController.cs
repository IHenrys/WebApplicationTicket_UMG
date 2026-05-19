using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using WebApplicationTicket_UMG.Models.Solictante;

// Controlador API REST para gestionar Solicitantes
namespace WebApplicationTicket_UMG.Controllers
{
    // Prefijo de ruta: todas las peticiones inician con api/Solicitante
    [RoutePrefix("api/Solicitante")]
    public class SolicitanteController : ApiController
    {
        // Cadena de conexion obtenida desde Web.config
        string cadena = ConfigurationManager.ConnectionStrings["CadenaSQL"].ConnectionString;

        // METODO: Insertar - POST api/Solicitante/Insertar
        [HttpPost]
        [Route("Insertar")]
        public IHttpActionResult Insertar([FromBody] csEstructuraSolicitante.requestSolicitante solicitante)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarSolicitante", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@nombre", solicitante.nombre);
                    cmd.Parameters.AddWithValue("@identificacion", solicitante.identificacion);
                    cmd.Parameters.AddWithValue("@telefono", solicitante.telefono);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Solicitante insertado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Listar - GET api/Solicitante/Listar
        [HttpGet]
        [Route("Listar")]
        public IHttpActionResult Listar()
        {
            try
            {
                List<csEstructuraSolicitante.requestSolicitante> lista = new List<csEstructuraSolicitante.requestSolicitante>();
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarSolicitantes", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new csEstructuraSolicitante.requestSolicitante()
                        {
                            id_solicitante = Convert.ToInt32(dr["id_solicitante"]),
                            nombre = dr["nombre"].ToString(),
                            identificacion = dr["identificacion"].ToString(),
                            telefono = dr["telefono"].ToString()
                        });
                    }
                }
                return Ok(lista);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Editar - PUT api/Solicitante/Editar
        [HttpPut]
        [Route("Editar")]
        public IHttpActionResult Editar([FromBody] csEstructuraSolicitante.requestSolicitante solicitante)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EditarSolicitante", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_solicitante", solicitante.id_solicitante);
                    cmd.Parameters.AddWithValue("@nombre", solicitante.nombre);
                    cmd.Parameters.AddWithValue("@identificacion", solicitante.identificacion);
                    cmd.Parameters.AddWithValue("@telefono", solicitante.telefono);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Solicitante actualizado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Eliminar - POST api/Solicitante/Eliminar/{id}
        [HttpPost]
        [Route("Eliminar/{id}")]
        public IHttpActionResult Eliminar(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarSolicitante", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_solicitante", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Solicitante eliminado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Buscar - GET api/Solicitante/Buscar/{id}
        [HttpGet]
        [Route("Buscar/{id}")]
        public IHttpActionResult Buscar(int id)
        {
            try
            {
                csEstructuraSolicitante.requestSolicitante solicitante = null;
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarSolicitante", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_solicitante", id);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        solicitante = new csEstructuraSolicitante.requestSolicitante()
                        {
                            id_solicitante = Convert.ToInt32(dr["id_solicitante"]),
                            nombre = dr["nombre"].ToString(),
                            identificacion = dr["identificacion"].ToString(),
                            telefono = dr["telefono"].ToString()
                        };
                    }
                }
                if (solicitante == null)
                    return Ok(new { mensaje = "Solicitante no encontrado" });
                return Ok(solicitante);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}