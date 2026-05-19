using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationTicket_UMG.Models.Empleado
{
    // Capa de estructura: define las propiedades de la tabla Empleado
    public class csEstructuraEmpleado
    {
        // Clase que mapea los campos del JSON entrante
        public class requestEmpleado
        {
            // Identificador unico del empleado
            public int id_empleado { get; set; }

            // Nombre completo del empleado
            public string nombre { get; set; }

            // Puesto o cargo del empleado
            public string puesto { get; set; }
        }
    }
}