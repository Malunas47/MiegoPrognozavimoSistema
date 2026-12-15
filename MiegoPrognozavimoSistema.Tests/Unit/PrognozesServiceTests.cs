using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Services;

namespace MiegoPrognozavimoSistema.Tests.Unit
{
    public class PrognozesServiceTests
    {
        //Pasikartojantys neutralus duomenys
        private PrognozesDuomenys SukurtiNeutraliusDuomenis()
        {
            return new PrognozesDuomenys
            {
                PageidaujamaTrukmeMin = 480,
                MinimaliTrukmeMin = 420,
                MaksimaliTrukmeMin = 540,
                MiegoTrukmeMin = 480,
                MiegoKokybesId = 3,
                FizinisAktyvumasMin = 20,
                VandensKiekisL = 1.5m,
                NuotaikosLygis = 5,
                TemperaturaC = 20,
                OroDregmeProc = 50,
                LovosPatogumas = 5
            };
        }

        [Fact]
        public void ApskaiciuotiPrognoze_NeutralusDuomenys_Grazina480min()
        {
            //Arrange
            var service = new PrognozesService();

            var duomenys = SukurtiNeutraliusDuomenis();

            //Act
            var rezultatas = service.ApskaiciuotiPrognoze(duomenys);

            //Assert
            Assert.Equal(480, rezultatas.PrognozuojamaMiegoTrukmeMin);
        }

        //Demonstracinis klaidingas testas
        /*
         [Fact]
        public void ApskaiciuotiPrognoze_NeutralusDuomenys_Grazina480min()
        {
            //Arrange
            var service = new PrognozesService();

            var duomenys = SukurtiNeutraliusDuomenis();

            //Act
            var rezultatas = service.ApskaiciuotiPrognoze(duomenys);

            //Assert
            Assert.Equal(481, rezultatas.PrognozuojamaMiegoTrukmeMin);
        }
         */

        [Theory]
        [InlineData(1, 450)]
        [InlineData(2, 450)]
        [InlineData(3, 480)]
        [InlineData(4, 500)]
        [InlineData(5, 500)]
        public void ApskaiciuotiPrognoze_MiegoKokybe(int miegoKokybesIvertis, int tiketinasRezultatas)
        {
            //Arange
            var service = new PrognozesService();

            var duomenys = SukurtiNeutraliusDuomenis();
            duomenys.MiegoKokybesId = miegoKokybesIvertis;

            //Act
            var rezultatas = service.ApskaiciuotiPrognoze(duomenys);

            //Assert
            Assert.Equal(tiketinasRezultatas, rezultatas.PrognozuojamaMiegoTrukmeMin);
        }

        [Theory]
        [InlineData(-1, 480)]
        [InlineData(0, 480)]
        [InlineData(1, 460)]
        [InlineData(2, 460)]
        [InlineData(3, 440)]
        [InlineData(4, 440)]
        public void ApskaiciuotiPrognoze_NaktiniaiPrabudimai(int prabudimai, int tiketinasRezultatas)
        {
            //Arange
            var service = new PrognozesService();

            var duomenys = SukurtiNeutraliusDuomenis();
            duomenys.NaktiniuPrabudimuSk = prabudimai;

            //Act
            var rezultatas = service.ApskaiciuotiPrognoze(duomenys);

            //Assert
            Assert.Equal(tiketinasRezultatas, rezultatas.PrognozuojamaMiegoTrukmeMin);
        }


        [Theory]
        [InlineData(24, 480)]
        [InlineData(25, 480)]
        [InlineData(26, 465)]
        [InlineData(44, 465)]
        [InlineData(45, 465)]
        [InlineData(46, 450)]
        public void ApskaiciuotiPrognoze_UzmigimoTrukme(int uzmigimoTrukme, int tiketinasRezultatas)
        {
            //Arrange
            var service = new PrognozesService();

            var duomenys = SukurtiNeutraliusDuomenis();
            duomenys.UzmigimoTrukmeMin = uzmigimoTrukme;

            //Act
            var rezultatas = service.ApskaiciuotiPrognoze(duomenys);

            //Assert
            Assert.Equal(tiketinasRezultatas, rezultatas.PrognozuojamaMiegoTrukmeMin);
        }


        [Theory]
        [InlineData(60, 480)]
        [InlineData(61, 460)]
        [InlineData(120, 460)]
        [InlineData(121, 445)]
        public void ApskaiciuotiPrognoze_EkranoLaikasPriesMiega(int ekranoLaikas, int tiketinasRezultatas)
        {
            //Arrange
            var service = new PrognozesService();
            var duomenys = SukurtiNeutraliusDuomenis();
            duomenys.EkranoLaikasPriesMieg = ekranoLaikas;

            //Act
            var rezultatas = service.ApskaiciuotiPrognoze(duomenys);

            //Assert
            Assert.Equal(tiketinasRezultatas, rezultatas.PrognozuojamaMiegoTrukmeMin);
        }

        [Theory]
        [InlineData(0, 470)]
        [InlineData(29, 480)]
        [InlineData(30, 500)]
        [InlineData(90, 500)]
        [InlineData(91, 480)]
        public void ApskaiciuotiPrognoze_FizinisAktyvumas(int aktyvumas, int tiketinasRezultatas)
        {   
            //Arrange
            var service = new PrognozesService();
            var duomenys = SukurtiNeutraliusDuomenis();

            duomenys.FizinisAktyvumasMin = aktyvumas;

            //Act
            var rezultatas = service.ApskaiciuotiPrognoze(duomenys);

            //Assert
            Assert.Equal(tiketinasRezultatas, rezultatas.PrognozuojamaMiegoTrukmeMin);
        }

        
    }
}