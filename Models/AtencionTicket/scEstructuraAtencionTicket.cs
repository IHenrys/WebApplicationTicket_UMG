using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationTicket_UMG.Models.AtencionTicket
{

    // Capa de estructura: define las propiedades de la tabla AtencionTicket
    public class csEstructuraAtencionTicket
    {
        // Clase que mapea los campos del JSON entrante

            public class requestAtencionTicket
            {
                public int id_atencion { get; set; }
                public int id_ticket { get; set; }
                public int id_empleado { get; set; }
                public DateTime? fecha_inicio { get; set; }
                public DateTime? fecha_fin { get; set; }
                public string observaciones { get; set; }
            }
        }

    }
