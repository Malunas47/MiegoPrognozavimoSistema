using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiegoPrognozavimoSistema.Models;

namespace MiegoPrognozavimoSistema.Services
{
    public class PrognozesService
    {
        public Prognoze ApskaiciuotiPrognoze(PrognozesDuomenys duomenys)
        {
            int prognozuojamaTrukme = duomenys.PageidaujamaTrukmeMin;

            prognozuojamaTrukme += GautiMiegoPoveiki(duomenys);
            prognozuojamaTrukme += GautiDienosPoveiki(duomenys);
            prognozuojamaTrukme += GautiMitybosPoveiki(duomenys);
            prognozuojamaTrukme += GautiStresoPoveiki(duomenys);
            prognozuojamaTrukme += GautiSveikatosPoveiki(duomenys);
            prognozuojamaTrukme += GautiAplinkosPoveiki(duomenys);

            prognozuojamaTrukme = ApribotiPrognoze(
                prognozuojamaTrukme,
                duomenys.MinimaliTrukmeMin,
                duomenys.MaksimaliTrukmeMin
            );

            int paklaida = Math.Abs(duomenys.MiegoTrukmeMin - prognozuojamaTrukme);

            return new Prognoze
            {
                NaudotojoId = duomenys.NaudotojoId,
                Data = duomenys.Data,
                PrognozuojamaMiegoTrukmeMin = prognozuojamaTrukme,
                FaktineMiegoTrukmeMin = duomenys.MiegoTrukmeMin,
                PaklaidaMin = paklaida,
                PrognozesSukurimoLaikas = DateTime.Now.TimeOfDay
            };
        }

        private int GautiMiegoPoveiki(PrognozesDuomenys duomenys)
        {
            int poveikis = 0;

            if (duomenys.NaktiniuPrabudimuSk >= 3)
                poveikis -= 40;
            else if (duomenys.NaktiniuPrabudimuSk >= 1)
                poveikis -= 20;

            if (duomenys.UzmigimoTrukmeMin > 45)
                poveikis -= 30;
            else if (duomenys.UzmigimoTrukmeMin > 25)
                poveikis -= 15;

            if (duomenys.MiegoKokybesId >= 4)
                poveikis += 20;
            else if (duomenys.MiegoKokybesId <= 2)
                poveikis -= 30;

            return poveikis;
        }

        private int GautiDienosPoveiki(PrognozesDuomenys duomenys)
        {
            int poveikis = 0;

            if (duomenys.EkranoLaikasPriesMieg > 120)
                poveikis -= 35;
            else if (duomenys.EkranoLaikasPriesMieg > 60)
                poveikis -= 20;

            if (duomenys.EkranoLaikasMin > 480)
                poveikis -= 15;

            if (duomenys.FizinisAktyvumasMin >= 30 && duomenys.FizinisAktyvumasMin <= 90)
                poveikis += 20;
            else if (duomenys.FizinisAktyvumasMin == 0)
                poveikis -= 10;

            if (duomenys.DienosMiegasMin > 60)
                poveikis -= 20;

            if (duomenys.DarboValandos > 10)
                poveikis -= 15;

            return poveikis;
        }

        private int GautiMitybosPoveiki(PrognozesDuomenys duomenys)
        {
            int poveikis = 0;

            if (duomenys.SunkusMaistasVakare)
                poveikis -= 20;

            if (duomenys.KofeinoKiekisMg > 0)
            {
                poveikis -= 15;

                if (duomenys.PaskutinioKofeinoLaikas.HasValue &&
                    duomenys.PaskutinioKofeinoLaikas.Value >= new TimeSpan(16, 0, 0))
                {
                    poveikis -= 25;
                }
            }

            if (duomenys.AlkoholioKiekisVnt > 0)
                poveikis -= 25;

            if (duomenys.VandensKiekisL < 1.0m)
                poveikis -= 10;

            return poveikis;
        }

        private int GautiStresoPoveiki(PrognozesDuomenys duomenys)
        {
            int poveikis = 0;

            if (duomenys.StresoLygisId >= 4)
                poveikis -= 35;
            else if (duomenys.StresoLygisId == 3)
                poveikis -= 15;

            if (duomenys.NerimoLygis >= 8)
                poveikis -= 25;
            else if (duomenys.NerimoLygis >= 6)
                poveikis -= 15;

            if (duomenys.EmocinisNuovargis >= 8)
                poveikis -= 20;

            if (duomenys.NuotaikosLygis <= 3)
                poveikis -= 15;

            return poveikis;
        }

        private int GautiSveikatosPoveiki(PrognozesDuomenys duomenys)
        {
            int poveikis = 0;

            if (duomenys.LigaSimptomai)
                poveikis -= 25;

            if (duomenys.RukymoStatusas)
                poveikis -= 10;

            if (duomenys.VartotiVaistai)
                poveikis -= 10;

            if (duomenys.SkausmoLygis >= 5)
                poveikis -= 20;

            if (duomenys.NuovargioLygis >= 8)
                poveikis -= 15;

            if (duomenys.SirdiesRitmas > 90)
                poveikis -= 10;

            return poveikis;
        }

        private int GautiAplinkosPoveiki(PrognozesDuomenys duomenys)
        {
            int poveikis = 0;

            if (duomenys.TriuksmoLygis >= 7)
                poveikis -= 25;

            if (duomenys.SviesosLygis >= 7)
                poveikis -= 20;

            if (duomenys.TemperaturaC < 16 || duomenys.TemperaturaC > 25)
                poveikis -= 15;

            if (duomenys.OroDregmeProc < 30 || duomenys.OroDregmeProc > 70)
                poveikis -= 10;

            if (duomenys.KambarioVedinimas)
                poveikis += 10;

            if (duomenys.LovosPatogumas >= 8)
                poveikis += 10;
            else if (duomenys.LovosPatogumas <= 4)
                poveikis -= 15;

            return poveikis;
        }

        private int ApribotiPrognoze(int prognoze, int minimaliTrukme, int maksimaliTrukme)
        {
            if (prognoze < 240)
                prognoze = 240;

            if (prognoze > 720)
                prognoze = 720;

            if (prognoze < minimaliTrukme - 120)
                prognoze = minimaliTrukme - 120;

            if (prognoze > maksimaliTrukme + 120)
                prognoze = maksimaliTrukme + 120;

            return prognoze;
        }
    }
}
