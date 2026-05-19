using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationTicket_UMG.Models.Usuario
{
    // Capa de estructura: define las propiedades de la tabla Usuario
    public class csEstructuraUsuario
    {
        // Clase que mapea los campos del JSON entrante
        public class requestUsuario
        {
            // Identificador unico del usuario
            public int id_usuario { get; set; }

            // Nombre de usuario para login
            public string usuario { get; set; }

            // Contrasena del usuario
            public string contrasena { get; set; }
        }
    }
}