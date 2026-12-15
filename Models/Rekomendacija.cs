using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiegoPrognozavimoSistema.Models
{
    public class Rekomendacija
    {
        public int RekomendacijosId { get; set; }
        public int PrognozesId { get; set; }
        public int RekomendacijosTipoId { get; set; }
        public string Tekstas { get; set; } = "";
        public DateTime SukurimoData { get; set; }
    }
}
