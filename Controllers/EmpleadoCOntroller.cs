using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using WebApplicationTicket_UMG.Models.Empleado;

// Controlador API REST para gestionar Empleados
namespace WebApplicationTicket_UMG.Controllers
{
    // Prefijo de ruta: todas las peticiones inician con api/Empleado
    [RoutePrefix("api/Empleado")]
    public class EmpleadoController : ApiController
    {
        // Cadena de conexion obtenida desde Web.config
        string cadena = ConfigurationManager.ConnectionStrings["CadenaSQL"].ConnectionString;

        // METODO: Insertar - POST api/Empleado/Insertar
        [HttpPost]
        [Route("Insertar")]
        public IHttpActionResult Insertar([FromBody] csEstructuraEmpleado.requestEmpleado empleado)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarEmpleado", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@nombre", empleado.nombre);
                    cmd.Parameters.AddWithValue("@puesto", empleado.puesto);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Empleado insertado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Listar - GET api/Empleado/Listar
        [HttpGet]
        [Route("Listar")]
        public IHttpActionResult Listar()
        {
            try
            {
                List<csEstructuraEmpleado.requestEmpleado> lista = new List<csEstructuraEmpleado.requestEmpleado>();
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarEmpleados", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new csEstructuraEmpleado.requestEmpleado()
                        {
                            id_empleado = Convert.ToInt32(dr["id_empleado"]),
                            nombre = dr["nombre"].ToString(),
                            puesto = dr["puesto"].ToString()
                        });
                    }
                }
                return Ok(lista);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Editar - PUT api/Empleado/Editar
        [HttpPut]
        [Route("Editar")]
        public IHttpActionResult Editar([FromBody] csEstructuraEmpleado.requestEmpleado empleado)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EditarEmpleado", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_empleado", empleado.id_empleado);
                    cmd.Parameters.AddWithValue("@nombre", empleado.nombre);
                    cmd.Parameters.AddWithValue("@puesto", empleado.puesto);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Empleado actualizado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Eliminar - POST api/Empleado/Eliminar/{id}
        [HttpPost]
        [Route("Eliminar/{id}")]
        public IHttpActionResult Eliminar(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarEmpleado", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_empleado", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Empleado eliminado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Buscar - GET api/Empleado/Buscar/{id}
        [HttpGet]
        [Route("Buscar/{id}")]
        public IHttpActionResult Buscar(int id)
        {
            try
            {
                csEstructuraEmpleado.requestEmpleado empleado = null;
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarEmpleado", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_empleado", id);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        empleado = new csEstructuraEmpleado.requestEmpleado()
                        {
                            id_empleado = Convert.ToInt32(dr["id_empleado"]),
                            nombre = dr["nombre"].ToString(),
                            puesto = dr["puesto"].ToString()
                        };
                    }
                }
                if (empleado == null)
                    return Ok(new { mensaje = "Empleado no encontrado" });
                return Ok(empleado);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}