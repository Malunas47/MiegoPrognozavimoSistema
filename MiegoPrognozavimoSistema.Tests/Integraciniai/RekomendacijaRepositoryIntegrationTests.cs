using MiegoPrognozavimoSistema.Repositories;

namespace MiegoPrognozavimoSistema.Tests.Integraciniai
{
    public class RekomendacijaRepositoryIntegrationTests
    {
        [Fact]
        public void ArRekomendacijaEgzistuoja_NeraPrognozes_GrazinaFalse()
        {
            //Arrange
            var repositorija = new RekomendacijaRepository();
            int neegzistuojanciosPrognozesId = 0;

            //Act
            bool rezultatas = repositorija.ArRekomendacijaEgzistuoja(neegzistuojanciosPrognozesId);

            //Assert
            Assert.False(rezultatas);
        }
    }
}
