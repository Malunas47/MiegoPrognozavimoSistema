using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;
using MiegoPrognozavimoSistema.Database;
using MiegoPrognozavimoSistema.Models;
using System.Data;

namespace MiegoPrognozavimoSistema.Repositories
{
    public class RekomendacijaRepository
    {
        public void PridetiRekomendacija(Rekomendacija rekomendacija)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    INSERT INTO rekomendacija
                    (prognozes_id, rekomendacijos_tipo_id, tekstas, sukurimo_data)
                    VALUES
                    (@prognozes_id, @rekomendacijos_tipo_id, @tekstas, @sukurimo_data);
                ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@prognozes_id", rekomendacija.PrognozesId);
                    cmd.Parameters.AddWithValue("@rekomendacijos_tipo_id", rekomendacija.RekomendacijosTipoId);
                    cmd.Parameters.AddWithValue("@tekstas", rekomendacija.Tekstas);
                    cmd.Parameters.AddWithValue("@sukurimo_data", rekomendacija.SukurimoData);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool ArRekomendacijaEgzistuoja(int prognozesId)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT COUNT(*)
            FROM rekomendacija
            WHERE prognozes_id = @prognozes_id;
        ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@prognozes_id", prognozesId);

                    int kiekis = Convert.ToInt32(cmd.ExecuteScalar());
                    return kiekis > 0;
                }
            }
        }

        public DataTable GautiRekomendacijasPagalNaudotoja(int naudotojoId)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        p.data,
                        rt.pavadinimas AS rekomendacijos_tipas,
                        r.tekstas,
                        r.sukurimo_data
                    FROM rekomendacija r
                    JOIN rekomendacijos_tipas rt
                        ON r.rekomendacijos_tipo_id = rt.rekomendacijos_tipo_id
                    JOIN prognoze p
                        ON r.prognozes_id = p.prognozes_id
                    WHERE p.naudotojo_id = @naudotojo_id
                    ORDER BY r.sukurimo_data DESC, r.rekomendacijos_id DESC;
                ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@naudotojo_id", naudotojoId);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    return table;
                }
            }
        }
    }
}
