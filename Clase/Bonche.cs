using System;
using System.Collections.Generic;
using System.Text;

namespace RamirezPabloFloricolaMAUI.Clase
{
    public class Bonche
    {
        public int Id { get; set; }
        public int CajaId { get; set; }
        public int VariedadId { get; set; }
        public string Bloque { get; set; } = "";
        public string Cosechador { get; set; } = "";
        public int Tallos { get; set; }
        public int LongitudCm { get; set; }
        public bool Rechazado { get; set; }
        public string CausaRechazo { get; set; } = "";
    }
}
