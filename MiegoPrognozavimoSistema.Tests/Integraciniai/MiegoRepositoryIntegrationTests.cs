using MiegoPrognozavimoSistema.Repositories;
using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Database;
using MySql.Data.MySqlClient;

namespace MiegoPrognozavimoSistema.Tests.Integraciniai
{
    public class MiegoRepositoryIntegrationTests
    {
        //Pradiniai duomenys, sukuriamas testinis zmogus ir idedamas i duomenu baze
        private Naudotojas SukurtiTestiniNaudotoja()
        {
            var repository = new NaudotojasRepository();

            var naudotojas = new Naudotojas
            {
                Vardas = "Testas",
                Pavarde = Guid.NewGuid().ToString(),
                Lytis = "Vyras",
                GimimoData = new DateTime(2000, 1, 1),
                UgisCm = 180,
                SvorisKg = 80,
                DarboRezimasId = 1
            };

            repository.PridetiNaudotoja(naudotojas);

            var rezultatas = repository.RastiPagalVardaPavarde(naudotojas.Vardas, naudotojas.Pavarde);

            Assert.NotNull(rezultatas);

            return rezultatas;
        }
        //Pradiniai duomenys, sukuriamas testinis miego irasas
        private MiegoIrasas SukurtiTestiniMiegoIrasa(int naudotojoId, DateTime data)
        {
            return new MiegoIrasas
            {
                NaudotojoId = naudotojoId,
                Data = data,
                UzmigimoLaikas = new TimeSpan(23, 0, 0),
                PrabudimoLaikas = new TimeSpan(7, 0, 0),
                MiegoTrukmeMin = 480,
                NaktiniuPrabudimuSk = 0,
                UzmigimoTrukmeMin = 15,
                MiegoKokybesId = 4
            };
        }

        //Zmogaus ir miego iraso istrinimas is db
        private void PasalintiTestiniusDuomenis(int naudotojoId)
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();

            string sqlMiegas = @"DELETE FROM miego_irasas
                         WHERE naudotojo_id = @id";

            using var cmdMiegas = new MySqlCommand(sqlMiegas, conn);
            cmdMiegas.Parameters.AddWithValue("@id", naudotojoId);
            cmdMiegas.ExecuteNonQuery();

            string sqlNaudotojas = @"DELETE FROM naudotojas
                             WHERE naudotojo_id = @id";

            using var cmdNaudotojas = new MySqlCommand(sqlNaudotojas, conn);
            cmdNaudotojas.Parameters.AddWithValue("@id", naudotojoId);
            cmdNaudotojas.ExecuteNonQuery();
        }


        [Fact]
        public void GautiNaujausiaMiegoIrasa_NeraIrasu_GrazinaNull()
        {
            //Arrange
            var repository = new MiegoRepository();
            var naudotojas = SukurtiTestiniNaudotoja();

            try
            {
                //Act
                var rezultatas = repository.GautiNaujausiaMiegoIrasa(naudotojas.NaudotojoId);

                //Assert
                Assert.Null(rezultatas);
            }
            finally
            {
                PasalintiTestiniusDuomenis(naudotojas.NaudotojoId);
            }
        }

        [Fact]
        public void PridetiMiegoIrasa_TeisingiDuomenys_IrasasIssaugomas()
        {
            //Arrange
            var repository = new MiegoRepository();
            var naudotojas = SukurtiTestiniNaudotoja();
            var irasas = SukurtiTestiniMiegoIrasa(naudotojas.NaudotojoId, DateTime.Today);

            try
            {
                //Act
                repository.PridetiMiegoIrasa(irasas);

                var rezultatas = repository.GautiNaujausiaMiegoIrasa(naudotojas.NaudotojoId);

                //Assert
                Assert.NotNull(rezultatas);
                Assert.Equal(irasas.NaudotojoId, rezultatas.NaudotojoId);
            }
            finally
            {
                PasalintiTestiniusDuomenis(naudotojas.NaudotojoId);
            }
        }
    }

}
