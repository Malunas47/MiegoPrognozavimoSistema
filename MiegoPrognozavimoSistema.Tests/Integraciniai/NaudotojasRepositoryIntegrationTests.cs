using MiegoPrognozavimoSistema.Repositories;
using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Database;
using MySql.Data.MySqlClient;

namespace MiegoPrognozavimoSistema.Tests.Integraciniai
{
    public class NaudotojasRepositoryIntegrationTests
    {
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
            var naudotojas = new Naudotojas
            {
                Vardas = "Testas",
                Pavarde = Guid.NewGuid().ToString(),
                Lytis = "Vyras",
                GimimoData = new DateTime(2026, 12, 15),
                UgisCm = 190,
                SvorisKg = 90,
                DarboRezimasId = 1
            };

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
        }
    }
}
