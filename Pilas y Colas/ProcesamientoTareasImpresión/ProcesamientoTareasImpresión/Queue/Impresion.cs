using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcesamientoTareasImpresión.Queue
{
    public class Impresion
    {
        public string NombreArchivo { get; set; } = "";
        public int Paginas { get; set; }
        public string Usuario { get; set; } = "";

        public override string ToString()
            => $"{NombreArchivo} - {Paginas} páginas - Enviado por: {Usuario}";
    }
}
