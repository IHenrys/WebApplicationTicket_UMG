using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationTicket_UMG.Models.Solictante
{
    // Capa de estructura: define las propiedades de la tabla Solicitante
    public class csEstructuraSolicitante
    {
        // Clase que mapea los campos del JSON entrante
        public class requestSolicitante
        {
            // Identificador unico del solicitante
            public int id_solicitante { get; set; }

            // Nombre completo del solicitante
            public string nombre { get; set; }

            // Numero de identificacion
            public string identificacion { get; set; }

            // Telefono de contacto
            public string telefono { get; set; }
        }
    }
}