using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiegoPrognozavimoSistema.Models
{
    public class PrognozesDuomenys
    {
        public int NaudotojoId { get; set; }
        public DateTime Data { get; set; }

        public int MiegoTrukmeMin { get; set; }
        public int NaktiniuPrabudimuSk { get; set; }
        public int UzmigimoTrukmeMin { get; set; }
        public int MiegoKokybesId { get; set; }

        public decimal DarboValandos { get; set; }
        public int EkranoLaikasMin { get; set; }
        public int EkranoLaikasPriesMieg { get; set; }
        public int FizinisAktyvumasMin { get; set; }
        public int LaukePraleistaMin { get; set; }
        public int DienosMiegasMin { get; set; }

        public TimeSpan? PaskutinioValgioLaikas { get; set; }
        public bool SunkusMaistasVakare { get; set; }
        public int KofeinoKiekisMg { get; set; }
        public TimeSpan? PaskutinioKofeinoLaikas { get; set; }
        public int AlkoholioKiekisVnt { get; set; }
        public decimal VandensKiekisL { get; set; }

        public int StresoLygisId { get; set; }
        public int NerimoLygis { get; set; }
        public int NuotaikosLygis { get; set; }
        public int EmocinisNuovargis { get; set; }

        public int SirdiesRitmas { get; set; }
        public bool LigaSimptomai { get; set; }
        public bool RukymoStatusas { get; set; }
        public bool VartotiVaistai { get; set; }
        public int SkausmoLygis { get; set; }
        public int NuovargioLygis { get; set; }

        public decimal TemperaturaC { get; set; }
        public int TriuksmoLygis { get; set; }
        public int SviesosLygis { get; set; }
        public int OroDregmeProc { get; set; }
        public bool KambarioVedinimas { get; set; }
        public int LovosPatogumas { get; set; }

        public int PageidaujamaTrukmeMin { get; set; } = 480;
        public int MinimaliTrukmeMin { get; set; } = 420;
        public int MaksimaliTrukmeMin { get; set; } = 540;
    }
}
