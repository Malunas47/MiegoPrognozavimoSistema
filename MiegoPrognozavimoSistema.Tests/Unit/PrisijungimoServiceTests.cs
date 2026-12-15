using MiegoPrognozavimoSistema.Services;

namespace MiegoPrognozavimoSistema.Tests.Unit
{
    public class PrisijungimoServiceTests
    {
        [Theory]
        [InlineData("", "Testukas")]
        [InlineData("Testas", "")]
        [InlineData("   ", "Testukas")]
        [InlineData("Testas", "   ")]
        [InlineData("", "")]
        public void Prisijungti_NeteisingiDuomenys_GrazinaNull(string vardas, string pavarde)
        {
            //Arrange
            var service = new PrisijungimoService();

            //Act
            var rezultatas = service.Prisijungti(vardas, pavarde);

            //Assert
            Assert.Null(rezultatas);
        }
    }
}
