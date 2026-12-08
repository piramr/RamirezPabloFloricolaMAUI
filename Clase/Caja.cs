using System;
using System.Collections.Generic;
using System.Text;

namespace RamirezPabloFloricolaMAUI.Clase
{
    public class Caja
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = "";
        public string TipoCaja { get; set; } = "";
        public string CodigoEtiqueta { get; set; } = "";
        public string Estado { get; set; } = "Armando";
        public DateTime? FechaCierre { get; set; }
        public string MotivoReapertura { get; set; } = "";
    }
}
