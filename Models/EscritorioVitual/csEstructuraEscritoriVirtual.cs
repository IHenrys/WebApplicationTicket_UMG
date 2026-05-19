using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationTicket_UMG.Models.EscritorioVitual
{
    // Capa de estructura: define las propiedades de la tabla EscritorioVirtual
    public class csEstructuraEscritorioVirtual
    {
        // Clase que mapea los campos del JSON entrante
        public class requestEscritorioVirtual
        {
            // Identificador unico del escritorio
            public int id_escritorio { get; set; }

            // Nombre del equipo o computadora
            public string nombre_pc { get; set; }

            // Id del empleado asignado al escritorio
            public int id_empleado { get; set; }
        }
    }
}