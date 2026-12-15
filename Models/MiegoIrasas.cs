using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiegoPrognozavimoSistema.Models
{
    public class MiegoIrasas
    {
        public int MiegoIrasoId { get; set; }
        public int NaudotojoId { get; set; }
        public DateTime Data { get; set; }
        public TimeSpan UzmigimoLaikas { get; set; }
        public TimeSpan PrabudimoLaikas { get; set; }
        public int MiegoTrukmeMin { get; set; }
        public int NaktiniuPrabudimuSk { get; set; }
        public int UzmigimoTrukmeMin { get; set; }
        public int MiegoKokybesId { get; set; }
    }
}
