using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiegoPrognozavimoSistema.Models;

namespace MiegoPrognozavimoSistema.Services
{
    public class RekomendacijosService
    {
        public Rekomendacija SugeneruotiRekomendacija(Prognoze prognoze, PrognozesDuomenys duomenys)
        {
            if (duomenys.StresoLygisId >= 4 || duomenys.NerimoLygis >= 8)
            {
                return SukurtiRekomendacija(
                    prognoze.PrognozesId,
                    4,
                    "Pastebėtas aukštas streso arba nerimo lygis. Rekomenduojama prieš miegą vengti intensyvaus darbo, sumažinti mokymosi krūvį vakare ir skirti laiko atsipalaidavimui."
                );
            }

            if (duomenys.EkranoLaikasPriesMieg > 90)
            {
                return SukurtiRekomendacija(
                    prognoze.PrognozesId,
                    1,
                    "Ekrano laikas prieš miegą yra didelis. Rekomenduojama bent 1 valandą prieš miegą sumažinti telefono, kompiuterio ar televizoriaus naudojimą."
                );
            }

            if (duomenys.KofeinoKiekisMg > 0 &&
                duomenys.PaskutinioKofeinoLaikas.HasValue &&
                duomenys.PaskutinioKofeinoLaikas.Value >= new TimeSpan(16, 0, 0))
            {
                return SukurtiRekomendacija(
                    prognoze.PrognozesId,
                    2,
                    "Kofeinas buvo vartotas gana vėlai. Rekomenduojama kofeiną vartoti pirmoje dienos pusėje, nes vėlyvas kofeino vartojimas gali sutrumpinti miego trukmę."
                );
            }

            if (duomenys.AlkoholioKiekisVnt > 0)
            {
                return SukurtiRekomendacija(
                    prognoze.PrognozesId,
                    2,
                    "Buvo vartotas alkoholis. Nors alkoholis gali padėti greičiau užmigti, jis dažnai blogina miego kokybę ir gali didinti naktinių prabudimų skaičių."
                );
            }

            if (duomenys.TriuksmoLygis >= 7 || duomenys.SviesosLygis >= 7)
            {
                return SukurtiRekomendacija(
                    prognoze.PrognozesId,
                    5,
                    "Miego aplinkoje buvo daug triukšmo arba šviesos. Rekomenduojama sumažinti apšvietimą, triukšmą ir pasirūpinti ramesne miego aplinka."
                );
            }

            if (duomenys.LigaSimptomai || duomenys.SkausmoLygis >= 5 || duomenys.NuovargioLygis >= 8)
            {
                return SukurtiRekomendacija(
                    prognoze.PrognozesId,
                    3,
                    "Sveikatos arba nuovargio rodikliai gali turėti įtakos miegui. Rekomenduojama stebėti savijautą, skirti daugiau laiko poilsiui ir prireikus kreiptis į specialistą."
                );
            }

            if (duomenys.FizinisAktyvumasMin < 30)
            {
                return SukurtiRekomendacija(
                    prognoze.PrognozesId,
                    3,
                    "Fizinis aktyvumas buvo mažas. Rekomenduojama dienos metu daugiau judėti, nes reguliarus fizinis aktyvumas gali pagerinti miego kokybę."
                );
            }

            if (prognoze.FaktineMiegoTrukmeMin < duomenys.MinimaliTrukmeMin)
            {
                return SukurtiRekomendacija(
                    prognoze.PrognozesId,
                    1,
                    "Faktinė miego trukmė buvo mažesnė už minimalų miego tikslą. Rekomenduojama peržiūrėti dienos įpročius ir siekti pastovesnio miego režimo."
                );
            }

            if (prognoze.PaklaidaMin > 120)
            {
                return SukurtiRekomendacija(
                    prognoze.PrognozesId,
                    1,
                    "Prognozės paklaida yra didelė. Rekomenduojama kelias dienas iš eilės tiksliau pildyti dienos ir miego duomenis, kad sistema galėtų pateikti tikslesnes prognozes."
                );
            }

            return SukurtiRekomendacija(
                prognoze.PrognozesId,
                1,
                "Miego rodikliai atrodo pakankamai geri. Rekomenduojama palaikyti pastovų miego grafiką ir toliau stebėti dienos įpročius."
            );
        }

        private Rekomendacija SukurtiRekomendacija(int prognozesId, int rekomendacijosTipoId, string tekstas)
        {
            return new Rekomendacija
            {
                PrognozesId = prognozesId,
                RekomendacijosTipoId = rekomendacijosTipoId,
                Tekstas = tekstas,
                SukurimoData = DateTime.Today
            };
        }
    }
}
