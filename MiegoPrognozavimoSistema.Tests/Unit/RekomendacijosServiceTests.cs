using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Services;

namespace MiegoPrognozavimoSistema.Tests.Unit
{
    public class RekomendacijosServiceTests
    {
        //pasikartojantys duomenys 
        private Prognoze SukurtiNeutraliaPrognoze()
        {
            return new Prognoze
            {
                PrognozesId = 1,
                FaktineMiegoTrukmeMin = 480,
                PaklaidaMin = 0
            };
        }
        private PrognozesDuomenys SukurtiNeutraliusDuomenis()
        {
            return new PrognozesDuomenys
            {
                FizinisAktyvumasMin = 30,
                MinimaliTrukmeMin = 420
            };
        }


        [Theory]
        [InlineData(3, 7, 1)]
        [InlineData(4, 7, 4)]
        [InlineData(3, 8, 4)]
        [InlineData(4, 8, 4)]
        [InlineData(5, 8, 4)]
        [InlineData(4, 9, 4)]
        [InlineData(5, 9, 4)]
        public void SugeneruotiRekomendacija_StresasIrNerimas(int stresas, int nerimas, int tiketinasTipas)
        {
            //Arrange
            var service = new RekomendacijosService();
            var prognoze = SukurtiNeutraliaPrognoze();
            var duomenys = SukurtiNeutraliusDuomenis();
            duomenys.StresoLygisId = stresas;
            duomenys.NerimoLygis = nerimas;

            //Act
            var rezultatas = service.SugeneruotiRekomendacija(prognoze, duomenys);

            //Assert
            Assert.Equal(tiketinasTipas, rezultatas.RekomendacijosTipoId);
        }

        [Theory]
        [InlineData(6, 6, 1)]
        [InlineData(7, 6, 5)]
        [InlineData(6, 7, 5)]
        [InlineData(7, 7, 5)]
        public void SugeneruotiRekomendacija_MiegoAplinka(int triuksmas, int sviesa, int tiketinasTipas)
        {
            //Arrange
            var service = new RekomendacijosService();
            var prognoze = SukurtiNeutraliaPrognoze();
            var duomenys = SukurtiNeutraliusDuomenis();
            duomenys.TriuksmoLygis = triuksmas;
            duomenys.SviesosLygis = sviesa;

            //Act
            var rezultats = service.SugeneruotiRekomendacija(prognoze, duomenys);

            //Assert
            Assert.Equal(tiketinasTipas, rezultats.RekomendacijosTipoId);
        }
    }
}
