using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestiónDualTareas
{
    public class TaskItem
    {
        public string Descripcion { get; set; } = "";
        public string Prioridad { get; set; } = ""; // Alta / Normal
        public int Tiempo { get; set; } // minutos

        public override string ToString() =>
            $"{Descripcion} - {Prioridad} ({Tiempo} min)";
    }
}
