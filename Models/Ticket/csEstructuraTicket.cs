using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationTicket_UMG.Models.Ticket
{
    // Capa de estructura: define las propiedades que representan
    // las columnas de la tabla Ticket en la base de datos
    public class csEstructuraTicket
    {
        // Clase que mapea los campos del formulario o JSON entrante
        public class requestTicket
        {
            // Identificador unico del ticket
            public int id_ticket { get; set; }

            // Numero correlativo del ticket
            public string correlativo { get; set; }

            // Id del solicitante relacionado
            public int id_solicitante { get; set; }

            // Id del motivo de atencion relacionado
            public int id_motivo { get; set; }

            // Estado actual del ticket
            public string estado { get; set; }
        }
    }
}