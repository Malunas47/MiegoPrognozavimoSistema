using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Services;

namespace MiegoPrognozavimoSistema.Tests.Unit
{
    public class RekomendacijosServiceTests
    {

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

            var prognoze = new Prognoze
            {
                PrognozesId = 1,
                FaktineMiegoTrukmeMin = 480,
                PaklaidaMin = 0
            };

            var duomenys = new PrognozesDuomenys
            {
                StresoLygisId = stresas,
                NerimoLygis = nerimas,
                FizinisAktyvumasMin = 30,
                MinimaliTrukmeMin = 420
            };

            //Act
            var rezultatas = service.SugeneruotiRekomendacija(prognoze, duomenys);

            //Assert
            Assert.Equal(tiketinasTipas, rezultatas.RekomendacijosTipoId);
        }
    }
}
