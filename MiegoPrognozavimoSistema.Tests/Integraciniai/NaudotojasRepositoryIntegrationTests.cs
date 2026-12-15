using MiegoPrognozavimoSistema.Repositories;
using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Database;
using MySql.Data.MySqlClient;

namespace MiegoPrognozavimoSistema.Tests.Integraciniai
{
    public class NaudotojasRepositoryIntegrationTests
    {
        //Pasikartojantys duomenys
        private Naudotojas SukurtiTestiniNaudotoja()
        {
            return new Naudotojas
            {
                Vardas = "Testas",
                Pavarde = Guid.NewGuid().ToString(),
                Lytis = "Vyras",
                GimimoData = new DateTime(2026, 12, 15),
                UgisCm = 190,
                SvorisKg = 90,
                DarboRezimasId = 1
            };
        }
        private void PasalintiTestiniNaudotoja(Naudotojas naudotojas)
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();

            string sql = @"DELETE FROM naudotojas
                               WHERE vardas = @vardas
                               AND pavarde = @pavarde";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@vardas", naudotojas.Vardas);
            cmd.Parameters.AddWithValue("@pavarde", naudotojas.Pavarde);

            cmd.ExecuteNonQuery();
        }

        [Fact]
        public void RastiPagalVardaPavarde_NerastasNaudotojas_GrazinaNull()
        {
            //Arrange
            var repository = new NaudotojasRepository();

            string vardas = "Testas";
            string pavarde = Guid.NewGuid().ToString();

            //Act
            var rezultatas = repository.RastiPagalVardaPavarde(vardas, pavarde);

            //Assert
            Assert.Null(rezultatas);
        }

        [Fact]
        public void PridetiNaudotoja_TeisingiDuomenys_NaudotojasISsaugomas()
        {
            //Arrange
            var repository = new NaudotojasRepository();
            var naudotojas = SukurtiTestiniNaudotoja();

            //Act
            repository.PridetiNaudotoja(naudotojas);

            try
            {
                var rezultatas = repository.RastiPagalVardaPavarde(naudotojas.Vardas, naudotojas.Pavarde);

                //Assert
                Assert.NotNull(rezultatas);
                Assert.Equal(naudotojas.Vardas, rezultatas.Vardas);
                Assert.Equal(naudotojas.Pavarde, rezultatas.Pavarde);
                Assert.Equal(naudotojas.UgisCm, rezultatas.UgisCm);
                Assert.Equal(naudotojas.SvorisKg, rezultatas.SvorisKg);
            }
            finally
            {
                PasalintiTestiniNaudotoja(naudotojas);
            }
        }

        [Fact]
        public void ArNaudotojasEgzistuoja_NaudotojasNerastas_GrazinaFalse()
        {
            //Arrange
            var repository = new NaudotojasRepository();

            string vardas = "Testas";
            string pavarde = Guid.NewGuid().ToString();

            //Act
            var rezultats = repository.ArNaudotojasEgzistuoja(vardas, pavarde);

            //Assert
            Assert.False(rezultats);
        }

        [Fact]
        public void ArNaudotojasEgzistuoja_NaudotojasRastas_GrazinaTrue()
        {
            //Arrange
            var repository = new NaudotojasRepository();
            var naudotojas = SukurtiTestiniNaudotoja();

            repository.PridetiNaudotoja(naudotojas);

            try
            {
                //Act
                var rezultatas = repository.ArNaudotojasEgzistuoja(naudotojas.Vardas, naudotojas.Pavarde);

                Assert.True(rezultatas);
            }
            finally
            {
                PasalintiTestiniNaudotoja(naudotojas);
            }
        }
    }
}
