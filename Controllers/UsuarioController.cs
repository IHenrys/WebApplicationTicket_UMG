using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using WebApplicationTicket_UMG.Models.Usuario;

// Controlador API REST para gestionar Usuarios
namespace WebApplicationTicket_UMG.Controllers
{
    // Prefijo de ruta: todas las peticiones inician con api/Usuario
    [RoutePrefix("api/Usuario")]
    public class UsuarioController : ApiController
    {
        // Cadena de conexion obtenida desde Web.config
        string cadena = ConfigurationManager.ConnectionStrings["CadenaSQL"].ConnectionString;

        // METODO: Insertar - POST api/Usuario/Insertar
        [HttpPost]
        [Route("Insertar")]
        public IHttpActionResult Insertar([FromBody] csEstructuraUsuario.requestUsuario usuario)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@usuario", usuario.usuario);
                    cmd.Parameters.AddWithValue("@contrasena", usuario.contrasena);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Usuario insertado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Listar - GET api/Usuario/Listar
        [HttpGet]
        [Route("Listar")]
        public IHttpActionResult Listar()
        {
            try
            {
                List<csEstructuraUsuario.requestUsuario> lista = new List<csEstructuraUsuario.requestUsuario>();
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarUsuarios", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new csEstructuraUsuario.requestUsuario()
                        {
                            id_usuario = Convert.ToInt32(dr["id_usuario"]),
                            usuario = dr["usuario"].ToString(),
                            contrasena = dr["contrasena"].ToString()
                        });
                    }
                }
                return Ok(lista);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Editar - PUT api/Usuario/Editar
        [HttpPut]
        [Route("Editar")]
        public IHttpActionResult Editar([FromBody] csEstructuraUsuario.requestUsuario usuario)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EditarUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_usuario", usuario.id_usuario);
                    cmd.Parameters.AddWithValue("@usuario", usuario.usuario);
                    cmd.Parameters.AddWithValue("@contrasena", usuario.contrasena);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Usuario actualizado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Eliminar - POST api/Usuario/Eliminar/{id}
        [HttpPost]
        [Route("Eliminar/{id}")]
        public IHttpActionResult Eliminar(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_usuario", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return Ok(new { mensaje = "Usuario eliminado correctamente" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Buscar - GET api/Usuario/Buscar/{id}
        [HttpGet]
        [Route("Buscar/{id}")]
        public IHttpActionResult Buscar(int id)
        {
            try
            {
                csEstructuraUsuario.requestUsuario usuario = null;
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_usuario", id);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        usuario = new csEstructuraUsuario.requestUsuario()
                        {
                            id_usuario = Convert.ToInt32(dr["id_usuario"]),
                            usuario = dr["usuario"].ToString(),
                            contrasena = dr["contrasena"].ToString()
                        };
                    }
                }
                if (usuario == null)
                    return Ok(new { mensaje = "Usuario no encontrado" });
                return Ok(usuario);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        // METODO: Login de usuario
        // Tipo: POST - Ruta: api/Usuario/Login
        // Valida usuario y contrasena para autenticacion
        [HttpPost]
        [Route("Login")]
        public IHttpActionResult Login([FromBody] csEstructuraUsuario.requestUsuario usuario)
        {
            try
            {
                csEstructuraUsuario.requestUsuario result = null;
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_LoginUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@usuario", usuario.usuario);
                    cmd.Parameters.AddWithValue("@contrasena", usuario.contrasena);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        result = new csEstructuraUsuario.requestUsuario()
                        {
                            id_usuario = Convert.ToInt32(dr["id_usuario"]),
                            usuario = dr["usuario"].ToString()
                        };
                    }
                }
                if (result == null)
                    return Ok(new { mensaje = "Usuario o contrasena incorrectos", acceso = false });

                return Ok(new { mensaje = "Login exitoso", acceso = true, datos = result });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}