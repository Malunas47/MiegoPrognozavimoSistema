using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;
using MiegoPrognozavimoSistema.Database;
using MiegoPrognozavimoSistema.Models;

namespace MiegoPrognozavimoSistema.Repositories
{
    public class NaudotojasRepository
    {
        public Naudotojas? RastiPagalVardaPavarde(string vardas, string pavarde)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        naudotojo_id,
                        vardas,
                        pavarde,
                        lytis,
                        gimimo_data,
                        ugis_cm,
                        svoris_kg,
                        darbo_rezimas_id
                    FROM naudotojas
                    WHERE vardas = @vardas 
                      AND pavarde = @pavarde
                    LIMIT 1;
                ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@vardas", vardas);
                    cmd.Parameters.AddWithValue("@pavarde", pavarde);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Naudotojas
                            {
                                NaudotojoId = Convert.ToInt32(reader["naudotojo_id"]),
                                Vardas = reader["vardas"].ToString() ?? "",
                                Pavarde = reader["pavarde"].ToString() ?? "",
                                Lytis = reader["lytis"].ToString() ?? "",
                                GimimoData = Convert.ToDateTime(reader["gimimo_data"]),
                                UgisCm = reader["ugis_cm"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ugis_cm"]),
                                SvorisKg = reader["svoris_kg"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["svoris_kg"]),
                                DarboRezimasId = reader["darbo_rezimas_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["darbo_rezimas_id"])
                            };
                        }
                    }
                }
            }

            return null;
        }

        public bool ArNaudotojasEgzistuoja(string vardas, string pavarde)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT COUNT(*)
            FROM naudotojas
            WHERE vardas = @vardas 
              AND pavarde = @pavarde;
        ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@vardas", vardas);
                    cmd.Parameters.AddWithValue("@pavarde", pavarde);

                    int kiekis = Convert.ToInt32(cmd.ExecuteScalar());
                    return kiekis > 0;
                }
            }
        }

        public void PridetiNaudotoja(Naudotojas naudotojas)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            INSERT INTO naudotojas
            (vardas, pavarde, lytis, gimimo_data, ugis_cm, svoris_kg, darbo_rezimas_id)
            VALUES
            (@vardas, @pavarde, @lytis, @gimimo_data, @ugis_cm, @svoris_kg, @darbo_rezimas_id);
        ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@vardas", naudotojas.Vardas);
                    cmd.Parameters.AddWithValue("@pavarde", naudotojas.Pavarde);
                    cmd.Parameters.AddWithValue("@lytis", naudotojas.Lytis);
                    cmd.Parameters.AddWithValue("@gimimo_data", naudotojas.GimimoData);
                    cmd.Parameters.AddWithValue("@ugis_cm", naudotojas.UgisCm);
                    cmd.Parameters.AddWithValue("@svoris_kg", naudotojas.SvorisKg);
                    cmd.Parameters.AddWithValue("@darbo_rezimas_id", naudotojas.DarboRezimasId);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
