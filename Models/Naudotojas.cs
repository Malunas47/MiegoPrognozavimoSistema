using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiegoPrognozavimoSistema.Models
{
    public class Naudotojas
    {
        public int NaudotojoId { get; set; }
        public string Vardas { get; set; }
        public string Pavarde { get; set; }
        public string Lytis { get; set; }
        public DateTime GimimoData { get; set; }
        public int UgisCm { get; set; }
        public decimal SvorisKg { get; set; }
        public int DarboRezimasId { get; set; }

        public string PilnasVardas
        {
            get
            {
                return Vardas + " " + Pavarde;
            }
        }
    }
}
