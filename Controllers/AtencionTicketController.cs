using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using WebApplicationTicket_UMG.Models.AtencionTicket;

// Controlador API REST para gestionar Atenciones de Ticket
namespace WebApplicationTicket_UMG.Controllers
{
    [RoutePrefix("api/AtencionTicket")]
    public class AtencionTicketController : ApiController
    {
        string cadena = ConfigurationManager.ConnectionStrings["CadenaSQL"].ConnectionString;

        [HttpPost]
        [Route("Insertar")]
        public IHttpActionResult Insertar([FromBody] csEstructuraAtencionTicket.requestAtencionTicket atencion)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarAtencionTicket", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_ticket", atencion.id_ticket);
                    cmd.Parameters.AddWithValue("@id_empleado", atencion.id_empleado);
                    cmd.Parameters.AddWithValue("@fecha_inicio", atencion.fecha_inicio ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fecha_fin", atencion.fecha_fin ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@observaciones", atencion.observaciones ?? (object)DBNull.Value);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Atencion de ticket insertada correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpGet]
        [Route("Listar")]
        public IHttpActionResult Listar()
        {
            try
            {
                List<csEstructuraAtencionTicket.requestAtencionTicket> lista = new List<csEstructuraAtencionTicket.requestAtencionTicket>();
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarAtencionTicket", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new csEstructuraAtencionTicket.requestAtencionTicket()
                        {
                            id_atencion = Convert.ToInt32(dr["id_atencion"]),
                            id_ticket = Convert.ToInt32(dr["id_ticket"]),
                            id_empleado = Convert.ToInt32(dr["id_empleado"]),
                            fecha_inicio = dr["fecha_inicio"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fecha_inicio"]),
                            fecha_fin = dr["fecha_fin"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fecha_fin"]),
                            observaciones = dr["observaciones"] == DBNull.Value ? "" : dr["observaciones"].ToString()
                        });
                    }
                }
                return Ok(lista);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPut]
        [Route("Editar")]
        public IHttpActionResult Editar([FromBody] csEstructuraAtencionTicket.requestAtencionTicket atencion)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EditarAtencionTicket", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_atencion", atencion.id_atencion);
                    cmd.Parameters.AddWithValue("@id_ticket", atencion.id_ticket);
                    cmd.Parameters.AddWithValue("@id_empleado", atencion.id_empleado);
                    cmd.Parameters.AddWithValue("@fecha_inicio", atencion.fecha_inicio ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fecha_fin", atencion.fecha_fin ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@observaciones", atencion.observaciones ?? (object)DBNull.Value);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Atencion de ticket actualizada correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPost]
        [Route("Eliminar/{id}")]
        public IHttpActionResult Eliminar(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarAtencionTicket", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_atencion", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Atencion de ticket eliminada correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpGet]
        [Route("Buscar/{id}")]
        public IHttpActionResult Buscar(int id)
        {
            try
            {
                csEstructuraAtencionTicket.requestAtencionTicket atencion = null;
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarAtencionTicket", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_atencion", id);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        atencion = new csEstructuraAtencionTicket.requestAtencionTicket()
                        {
                            id_atencion = Convert.ToInt32(dr["id_atencion"]),
                            id_ticket = Convert.ToInt32(dr["id_ticket"]),
                            id_empleado = Convert.ToInt32(dr["id_empleado"]),
                            fecha_inicio = dr["fecha_inicio"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fecha_inicio"]),
                            fecha_fin = dr["fecha_fin"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["fecha_fin"]),
                            observaciones = dr["observaciones"] == DBNull.Value ? "" : dr["observaciones"].ToString()
                        };
                    }
                }
                if (atencion == null)
                    return Ok(new { mensaje = "Atencion de ticket no encontrada" });
                return Ok(atencion);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}