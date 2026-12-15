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
    public class PrognozeRepository
    {
        public void PridetiPrognoze(Prognoze prognoze)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    INSERT INTO prognoze
                    (naudotojo_id, data, prognozuojama_miego_trukme_min, faktine_miego_trukme_min, paklaida_min, prognozes_sukurimo_laikas)
                    VALUES
                    (@naudotojo_id, @data, @prognozuojama_miego_trukme_min, @faktine_miego_trukme_min, @paklaida_min, @prognozes_sukurimo_laikas);
                ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@naudotojo_id", prognoze.NaudotojoId);
                    cmd.Parameters.AddWithValue("@data", prognoze.Data);
                    cmd.Parameters.AddWithValue("@prognozuojama_miego_trukme_min", prognoze.PrognozuojamaMiegoTrukmeMin);
                    cmd.Parameters.AddWithValue("@faktine_miego_trukme_min", prognoze.FaktineMiegoTrukmeMin);
                    cmd.Parameters.AddWithValue("@paklaida_min", prognoze.PaklaidaMin);
                    cmd.Parameters.AddWithValue("@prognozes_sukurimo_laikas", prognoze.PrognozesSukurimoLaikas);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool ArPrognozeEgzistuoja(int naudotojoId, DateTime data)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT COUNT(*)
            FROM prognoze
            WHERE naudotojo_id = @naudotojo_id
              AND data = @data;
        ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@naudotojo_id", naudotojoId);
                    cmd.Parameters.AddWithValue("@data", data.Date);

                    int kiekis = Convert.ToInt32(cmd.ExecuteScalar());
                    return kiekis > 0;
                }
            }
        }

        public DataTable GautiPrognozesPagalNaudotoja(int naudotojoId)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        data,
                        prognozuojama_miego_trukme_min,
                        faktine_miego_trukme_min,
                        paklaida_min,
                        prognozes_sukurimo_laikas
                    FROM prognoze
                    WHERE naudotojo_id = @naudotojo_id
                    ORDER BY data DESC, prognozes_id DESC;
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

        public Prognoze? GautiNaujausiaPrognozePagalNaudotoja(int naudotojoId)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT 
                prognozes_id,
                naudotojo_id,
                data,
                prognozuojama_miego_trukme_min,
                faktine_miego_trukme_min,
                paklaida_min,
                prognozes_sukurimo_laikas
            FROM prognoze
            WHERE naudotojo_id = @naudotojo_id
            ORDER BY data DESC, prognozes_id DESC
            LIMIT 1;
        ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@naudotojo_id", naudotojoId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Prognoze
                            {
                                PrognozesId = Convert.ToInt32(reader["prognozes_id"]),
                                NaudotojoId = Convert.ToInt32(reader["naudotojo_id"]),
                                Data = Convert.ToDateTime(reader["data"]),
                                PrognozuojamaMiegoTrukmeMin = Convert.ToInt32(reader["prognozuojama_miego_trukme_min"]),
                                FaktineMiegoTrukmeMin = Convert.ToInt32(reader["faktine_miego_trukme_min"]),
                                PaklaidaMin = Convert.ToInt32(reader["paklaida_min"]),
                                PrognozesSukurimoLaikas = (TimeSpan)reader["prognozes_sukurimo_laikas"]
                            };
                        }
                    }
                }
            }

            return null;
        }

        public DataTable GautiIstorijaPagalNaudotoja(int naudotojoId)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT
                p.data,
                mi.miego_trukme_min AS miego_trukme_min,
                p.prognozuojama_miego_trukme_min,
                p.faktine_miego_trukme_min,
                p.paklaida_min,
                rt.pavadinimas AS rekomendacijos_tipas,
                r.tekstas AS rekomendacija
            FROM prognoze p
            LEFT JOIN miego_irasas mi
                ON p.naudotojo_id = mi.naudotojo_id
               AND p.data = mi.data
            LEFT JOIN rekomendacija r
                ON p.prognozes_id = r.prognozes_id
            LEFT JOIN rekomendacijos_tipas rt
                ON r.rekomendacijos_tipo_id = rt.rekomendacijos_tipo_id
            WHERE p.naudotojo_id = @naudotojo_id
            ORDER BY p.data DESC, p.prognozes_id DESC;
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
