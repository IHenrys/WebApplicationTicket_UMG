using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationTicket_UMG.Models.MotivoAtencion
{
    // Capa de estructura: define las propiedades de la tabla MotivoAtencion
    public class csEstructuraMotivoAtencion
    {
        // Clase que mapea los campos del JSON entrante
        public class requestMotivoAtencion
        {
            // Identificador unico del motivo
            public int id_motivo { get; set; }

            // Descripcion del motivo de atencion
            public string descripcion { get; set; }
        }
    }
}