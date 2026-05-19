using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using WebApplicationTicket_UMG.Models.MotivoAtencion;

// Controlador API REST para gestionar Motivos de Atencion
namespace WebApplicationTicket_UMG.Controllers
{
    // Prefijo de ruta: todas las peticiones inician con api/MotivoAtencion
    [RoutePrefix("api/MotivoAtencion")]
    public class MotivoAtencionController : ApiController
    {
        // Cadena de conexion obtenida desde Web.config
        string cadena = ConfigurationManager.ConnectionStrings["CadenaSQL"].ConnectionString;

        // METODO: Insertar - POST api/MotivoAtencion/Insertar
        [HttpPost]
        [Route("Insertar")]
        public IHttpActionResult Insertar([FromBody] csEstructuraMotivoAtencion.requestMotivoAtencion motivo)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarMotivoAtencion", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@descripcion", motivo.descripcion);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Motivo de atencion insertado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Listar - GET api/MotivoAtencion/Listar
        [HttpGet]
        [Route("Listar")]
        public IHttpActionResult Listar()
        {
            try
            {
                List<csEstructuraMotivoAtencion.requestMotivoAtencion> lista = new List<csEstructuraMotivoAtencion.requestMotivoAtencion>();
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarMotivosAtencion", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new csEstructuraMotivoAtencion.requestMotivoAtencion()
                        {
                            id_motivo = Convert.ToInt32(dr["id_motivo"]),
                            descripcion = dr["descripcion"].ToString()
                        });
                    }
                }
                return Ok(lista);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Editar - PUT api/MotivoAtencion/Editar
        [HttpPut]
        [Route("Editar")]
        public IHttpActionResult Editar([FromBody] csEstructuraMotivoAtencion.requestMotivoAtencion motivo)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EditarMotivoAtencion", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_motivo", motivo.id_motivo);
                    cmd.Parameters.AddWithValue("@descripcion", motivo.descripcion);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Motivo de atencion actualizado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Eliminar - POST api/MotivoAtencion/Eliminar/{id}
        [HttpPost]
        [Route("Eliminar/{id}")]
        public IHttpActionResult Eliminar(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarMotivoAtencion", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_motivo", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Motivo de atencion eliminado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Buscar - GET api/MotivoAtencion/Buscar/{id}
        [HttpGet]
        [Route("Buscar/{id}")]
        public IHttpActionResult Buscar(int id)
        {
            try
            {
                csEstructuraMotivoAtencion.requestMotivoAtencion motivo = null;
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarMotivoAtencion", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_motivo", id);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        motivo = new csEstructuraMotivoAtencion.requestMotivoAtencion()
                        {
                            id_motivo = Convert.ToInt32(dr["id_motivo"]),
                            descripcion = dr["descripcion"].ToString()
                        };
                    }
                }
                if (motivo == null)
                    return Ok(new { mensaje = "Motivo de atencion no encontrado" });
                return Ok(motivo);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}