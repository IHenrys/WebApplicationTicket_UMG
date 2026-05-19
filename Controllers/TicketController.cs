using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using WebApplicationTicket_UMG.Models.Ticket;


// Controlador principal API REST para gestionar Tickets
// Recibe peticiones HTTP y se comunica con la base de datos
namespace WebApplicationTicket_UMG.Controllers
{
    // Prefijo de ruta: todas las peticiones inician con api/Ticket
    [RoutePrefix("api/Ticket")]
    public class TicketController : ApiController
    {
        // Cadena de conexion obtenida desde Web.config
        string cadena = ConfigurationManager.ConnectionStrings["CadenaSQL"].ConnectionString;

        // METODO: Insertar un nuevo Ticket
        // Tipo: POST
        // Ruta: api/Ticket/Insertar
        // Recibe: objeto requestTicket en formato JSON
        [HttpPost]
        [Route("Insertar")]
        public IHttpActionResult Insertar([FromBody] csEstructuraTicket.requestTicket ticket)
        {
            try
            {
                // Abrimos conexion a SQL Server
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    // Llamamos al stored procedure sp_InsertarTicket
                    SqlCommand cmd = new SqlCommand("sp_InsertarTicket", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parametros que coinciden exactamente con la tabla Ticket en SQL
                    cmd.Parameters.AddWithValue("@correlativo", ticket.correlativo);
                    cmd.Parameters.AddWithValue("@id_solicitante", ticket.id_solicitante);
                    cmd.Parameters.AddWithValue("@id_motivo", ticket.id_motivo);
                    cmd.Parameters.AddWithValue("@estado", ticket.estado);

                    // Ejecutamos la insercion
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                // Respuesta exitosa al cliente
                return Ok(new { mensaje = "Ticket insertado correctamente" });
            }
            catch (Exception ex)
            {
                // Si ocurre un error retornamos el mensaje
                return BadRequest(ex.Message);
            }
        }

        // METODO: Listar todos los Tickets
        // Tipo: GET
        // Ruta: api/Ticket/Listar
        // Retorna: lista de tickets en formato JSON
        [HttpGet]
        [Route("Listar")]
        public IHttpActionResult Listar()
        {
            try
            {
                // Lista que almacenara todos los tickets encontrados
                List<csEstructuraTicket.requestTicket> lista = new List<csEstructuraTicket.requestTicket>();

                // Abrimos conexion a SQL Server
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    // Llamamos al stored procedure sp_ListarTickets
                    SqlCommand cmd = new SqlCommand("sp_ListarTickets", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();

                    // Leemos cada fila que retorna el stored procedure
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        // Mapeamos cada fila a un objeto requestTicket
                        lista.Add(new csEstructuraTicket.requestTicket()
                        {
                            id_ticket = Convert.ToInt32(dr["id_ticket"]),
                            correlativo = dr["correlativo"].ToString(),
                            id_solicitante = Convert.ToInt32(dr["id_solicitante"]),
                            id_motivo = Convert.ToInt32(dr["id_motivo"]),
                            estado = dr["estado"].ToString()
                        });
                    }
                }

                // Retornamos la lista completa en formato JSON
                return Ok(lista);
            }
            catch (Exception ex)
            {
                // Si ocurre un error retornamos el mensaje
                return BadRequest(ex.Message);
            }
        }
        // METODO: Editar Ticket existente
        // Tipo: PUT - Ruta: api/Ticket/Editar
        [HttpPut]
        [Route("Editar")]
        public IHttpActionResult Editar([FromBody] csEstructuraTicket.requestTicket ticket)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    // Llamamos sp_EditarTicket con los nuevos valores
                    SqlCommand cmd = new SqlCommand("sp_EditarTicket", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id_ticket", ticket.id_ticket);
                    cmd.Parameters.AddWithValue("@correlativo", ticket.correlativo);
                    cmd.Parameters.AddWithValue("@id_solicitante", ticket.id_solicitante);
                    cmd.Parameters.AddWithValue("@id_motivo", ticket.id_motivo);
                    cmd.Parameters.AddWithValue("@estado", ticket.estado);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Ticket actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        // METODO: Eliminar Ticket
        // Tipo: DELETE - Ruta: api/Ticket/Eliminar/{id}
        [HttpPost]
        [Route("Eliminar/{id}")]
        public IHttpActionResult Eliminar(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    // Llamamos sp_EliminarTicket con el id del ticket
                    SqlCommand cmd = new SqlCommand("sp_EliminarTicket", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id_ticket", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Ticket eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        // METODO: Buscar Ticket por id
        // Tipo: GET - Ruta: api/Ticket/Buscar/{id}
        [HttpGet]
        [Route("Buscar/{id}")]
        public IHttpActionResult Buscar(int id)
        {
            try
            {
                csEstructuraTicket.requestTicket ticket = null;

                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarTicket", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_ticket", id);
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        ticket = new csEstructuraTicket.requestTicket()
                        {
                            id_ticket = Convert.ToInt32(dr["id_ticket"]),
                            correlativo = dr["correlativo"].ToString(),
                            id_solicitante = Convert.ToInt32(dr["id_solicitante"]),
                            id_motivo = Convert.ToInt32(dr["id_motivo"]),
                            estado = dr["estado"].ToString()
                        };
                    }
                }
                if (ticket == null)
                    return Ok(new { mensaje = "Ticket no encontrado" });

                return Ok(ticket);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}