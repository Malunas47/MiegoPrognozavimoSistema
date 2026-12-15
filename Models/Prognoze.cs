using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiegoPrognozavimoSistema.Models
{
    public class Prognoze
    {
        public int PrognozesId { get; set; }
        public int NaudotojoId { get; set; }
        public DateTime Data { get; set; }
        public int PrognozuojamaMiegoTrukmeMin { get; set; }
        public int FaktineMiegoTrukmeMin { get; set; }
        public int PaklaidaMin { get; set; }
        public TimeSpan PrognozesSukurimoLaikas { get; set; }
    }
}
