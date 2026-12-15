using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;
using MiegoPrognozavimoSistema.Database;
using System.Data;

namespace MiegoPrognozavimoSistema.Repositories
{
    public class MiegoRepository
    {
        public DataTable GautiMiegoIrasusPagalNaudotoja(int naudotojoId)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        mi.miego_iraso_id,
                        mi.data,
                        mi.uzmigimo_laikas,
                        mi.prabudimo_laikas,
                        mi.miego_trukme_min,
                        mi.naktiniu_prabudimu_sk,
                        mi.uzmigimo_trukme_min,
                        mk.pavadinimas AS miego_kokybe
                    FROM miego_irasas mi
                    JOIN miego_kokybe mk 
                        ON mi.miego_kokybes_id = mk.miego_kokybes_id
                    WHERE mi.naudotojo_id = @naudotojo_id
                    ORDER BY mi.data DESC;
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

        public void PridetiMiegoIrasa(MiegoPrognozavimoSistema.Models.MiegoIrasas irasas)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            INSERT INTO miego_irasas
            (naudotojo_id, data, uzmigimo_laikas, prabudimo_laikas, miego_trukme_min,
             naktiniu_prabudimu_sk, uzmigimo_trukme_min, miego_kokybes_id)
            VALUES
            (@naudotojo_id, @data, @uzmigimo_laikas, @prabudimo_laikas, @miego_trukme_min,
             @naktiniu_prabudimu_sk, @uzmigimo_trukme_min, @miego_kokybes_id);
        ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@naudotojo_id", irasas.NaudotojoId);
                    cmd.Parameters.AddWithValue("@data", irasas.Data);
                    cmd.Parameters.AddWithValue("@uzmigimo_laikas", irasas.UzmigimoLaikas);
                    cmd.Parameters.AddWithValue("@prabudimo_laikas", irasas.PrabudimoLaikas);
                    cmd.Parameters.AddWithValue("@miego_trukme_min", irasas.MiegoTrukmeMin);
                    cmd.Parameters.AddWithValue("@naktiniu_prabudimu_sk", irasas.NaktiniuPrabudimuSk);
                    cmd.Parameters.AddWithValue("@uzmigimo_trukme_min", irasas.UzmigimoTrukmeMin);
                    cmd.Parameters.AddWithValue("@miego_kokybes_id", irasas.MiegoKokybesId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public MiegoPrognozavimoSistema.Models.MiegoIrasas? GautiNaujausiaMiegoIrasa(int naudotojoId)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT 
                miego_iraso_id,
                naudotojo_id,
                data,
                uzmigimo_laikas,
                prabudimo_laikas,
                miego_trukme_min,
                naktiniu_prabudimu_sk,
                uzmigimo_trukme_min,
                miego_kokybes_id
            FROM miego_irasas
            WHERE naudotojo_id = @naudotojo_id
            ORDER BY data DESC, miego_iraso_id DESC
            LIMIT 1;
        ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@naudotojo_id", naudotojoId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new MiegoPrognozavimoSistema.Models.MiegoIrasas
                            {
                                MiegoIrasoId = Convert.ToInt32(reader["miego_iraso_id"]),
                                NaudotojoId = Convert.ToInt32(reader["naudotojo_id"]),
                                Data = Convert.ToDateTime(reader["data"]),
                                UzmigimoLaikas = (TimeSpan)reader["uzmigimo_laikas"],
                                PrabudimoLaikas = (TimeSpan)reader["prabudimo_laikas"],
                                MiegoTrukmeMin = Convert.ToInt32(reader["miego_trukme_min"]),
                                NaktiniuPrabudimuSk = Convert.ToInt32(reader["naktiniu_prabudimu_sk"]),
                                UzmigimoTrukmeMin = Convert.ToInt32(reader["uzmigimo_trukme_min"]),
                                MiegoKokybesId = Convert.ToInt32(reader["miego_kokybes_id"])
                            };
                        }
                    }
                }
            }

            return null;
        }

        public void PridetiPilnaDienosIrasa(
    MiegoPrognozavimoSistema.Models.MiegoIrasas irasas,

    int dienosTipoId,
    decimal darboValandos,
    int ekranoLaikasMin,
    int ekranoLaikasPriesMiega,
    int fizinisAktyvumasMin,
    int laukePraleistaMin,
    int dienosMiegasMin,

    TimeSpan paskutinioValgioLaikas,
    bool sunkusMaistasVakare,
    int kofeinoKiekisMg,
    TimeSpan? paskutinioKofeinoLaikas,
    int alkoholioKiekisVnt,
    decimal vandensKiekisL,

    int stresoLygisId,
    int nerimoLygis,
    int nuotaikosLygis,
    int emocinisNuovargis,

    int sirdiesRitmas,
    bool ligaSimptomai,
    bool rukymoStatusas,
    bool vartotiVaistai,
    int skausmoLygis,
    int nuovargioLygis,

    decimal temperaturaC,
    int triuksmoLygis,
    int sviesosLygis,
    int oroDregmeProc,
    bool kambarioVedinimas,
    int lovosPatogumas,

    int pageidaujamaTrukmeMin,
    int minimaliTrukmeMin,
    int maksimaliTrukmeMin)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                using (MySqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlMiegoIrasas = @"
                    INSERT INTO miego_irasas
                    (naudotojo_id, data, uzmigimo_laikas, prabudimo_laikas, miego_trukme_min,
                     naktiniu_prabudimu_sk, uzmigimo_trukme_min, miego_kokybes_id)
                    VALUES
                    (@naudotojo_id, @data, @uzmigimo_laikas, @prabudimo_laikas, @miego_trukme_min,
                     @naktiniu_prabudimu_sk, @uzmigimo_trukme_min, @miego_kokybes_id);
                ";

                        using (MySqlCommand cmd = new MySqlCommand(sqlMiegoIrasas, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@naudotojo_id", irasas.NaudotojoId);
                            cmd.Parameters.AddWithValue("@data", irasas.Data);
                            cmd.Parameters.AddWithValue("@uzmigimo_laikas", irasas.UzmigimoLaikas);
                            cmd.Parameters.AddWithValue("@prabudimo_laikas", irasas.PrabudimoLaikas);
                            cmd.Parameters.AddWithValue("@miego_trukme_min", irasas.MiegoTrukmeMin);
                            cmd.Parameters.AddWithValue("@naktiniu_prabudimu_sk", irasas.NaktiniuPrabudimuSk);
                            cmd.Parameters.AddWithValue("@uzmigimo_trukme_min", irasas.UzmigimoTrukmeMin);
                            cmd.Parameters.AddWithValue("@miego_kokybes_id", irasas.MiegoKokybesId);
                            cmd.ExecuteNonQuery();
                        }

                        string sqlDienosIrasas = @"
                    INSERT INTO dienos_irasas
                    (naudotojo_id, data, dienos_tipo_id, darbo_valandos, ekrano_laikas_min,
                     ekrano_laikas_pries_mieg, fizinis_aktyvumas_min, lauke_praleista_min, dienos_miegas_min)
                    VALUES
                    (@naudotojo_id, @data, @dienos_tipo_id, @darbo_valandos, @ekrano_laikas_min,
                     @ekrano_laikas_pries_mieg, @fizinis_aktyvumas_min, @lauke_praleista_min, @dienos_miegas_min);
                ";

                        using (MySqlCommand cmd = new MySqlCommand(sqlDienosIrasas, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@naudotojo_id", irasas.NaudotojoId);
                            cmd.Parameters.AddWithValue("@data", irasas.Data);
                            cmd.Parameters.AddWithValue("@dienos_tipo_id", dienosTipoId);
                            cmd.Parameters.AddWithValue("@darbo_valandos", darboValandos);
                            cmd.Parameters.AddWithValue("@ekrano_laikas_min", ekranoLaikasMin);
                            cmd.Parameters.AddWithValue("@ekrano_laikas_pries_mieg", ekranoLaikasPriesMiega);
                            cmd.Parameters.AddWithValue("@fizinis_aktyvumas_min", fizinisAktyvumasMin);
                            cmd.Parameters.AddWithValue("@lauke_praleista_min", laukePraleistaMin);
                            cmd.Parameters.AddWithValue("@dienos_miegas_min", dienosMiegasMin);
                            cmd.ExecuteNonQuery();
                        }

                        string sqlMitybosIrasas = @"
                    INSERT INTO mitybos_irasas
                    (naudotojo_id, data, paskutinio_valgio_laikas, sunkus_maistas_vakare,
                     kofeino_kiekis_mg, paskutinio_kofeino_laikas, alkoholio_kiekis_vnt, vandens_kiekis_l)
                    VALUES
                    (@naudotojo_id, @data, @paskutinio_valgio_laikas, @sunkus_maistas_vakare,
                     @kofeino_kiekis_mg, @paskutinio_kofeino_laikas, @alkoholio_kiekis_vnt, @vandens_kiekis_l);
                ";

                        using (MySqlCommand cmd = new MySqlCommand(sqlMitybosIrasas, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@naudotojo_id", irasas.NaudotojoId);
                            cmd.Parameters.AddWithValue("@data", irasas.Data);
                            cmd.Parameters.AddWithValue("@paskutinio_valgio_laikas", paskutinioValgioLaikas);
                            cmd.Parameters.AddWithValue("@sunkus_maistas_vakare", sunkusMaistasVakare ? 1 : 0);
                            cmd.Parameters.AddWithValue("@kofeino_kiekis_mg", kofeinoKiekisMg);

                            if (paskutinioKofeinoLaikas.HasValue && kofeinoKiekisMg > 0)
                                cmd.Parameters.AddWithValue("@paskutinio_kofeino_laikas", paskutinioKofeinoLaikas.Value);
                            else
                                cmd.Parameters.AddWithValue("@paskutinio_kofeino_laikas", DBNull.Value);

                            cmd.Parameters.AddWithValue("@alkoholio_kiekis_vnt", alkoholioKiekisVnt);
                            cmd.Parameters.AddWithValue("@vandens_kiekis_l", vandensKiekisL);
                            cmd.ExecuteNonQuery();
                        }

                        string sqlStresoIrasas = @"
                    INSERT INTO streso_irasas
                    (naudotojo_id, data, streso_lygis_id, nerimo_lygis, nuotaikos_lygis, emocinis_nuovargis)
                    VALUES
                    (@naudotojo_id, @data, @streso_lygis_id, @nerimo_lygis, @nuotaikos_lygis, @emocinis_nuovargis);
                ";

                        using (MySqlCommand cmd = new MySqlCommand(sqlStresoIrasas, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@naudotojo_id", irasas.NaudotojoId);
                            cmd.Parameters.AddWithValue("@data", irasas.Data);
                            cmd.Parameters.AddWithValue("@streso_lygis_id", stresoLygisId);
                            cmd.Parameters.AddWithValue("@nerimo_lygis", nerimoLygis);
                            cmd.Parameters.AddWithValue("@nuotaikos_lygis", nuotaikosLygis);
                            cmd.Parameters.AddWithValue("@emocinis_nuovargis", emocinisNuovargis);
                            cmd.ExecuteNonQuery();
                        }

                        string sqlSveikatosIrasas = @"
                    INSERT INTO sveikatos_irasas
                    (naudotojo_id, data, sirdies_ritmas, liga_simptomai, rukymo_statusas,
                     vartoti_vaistai, skausmo_lygis, nuovargio_lygis)
                    VALUES
                    (@naudotojo_id, @data, @sirdies_ritmas, @liga_simptomai, @rukymo_statusas,
                     @vartoti_vaistai, @skausmo_lygis, @nuovargio_lygis);
                ";

                        using (MySqlCommand cmd = new MySqlCommand(sqlSveikatosIrasas, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@naudotojo_id", irasas.NaudotojoId);
                            cmd.Parameters.AddWithValue("@data", irasas.Data);
                            cmd.Parameters.AddWithValue("@sirdies_ritmas", sirdiesRitmas);
                            cmd.Parameters.AddWithValue("@liga_simptomai", ligaSimptomai ? 1 : 0);
                            cmd.Parameters.AddWithValue("@rukymo_statusas", rukymoStatusas ? 1 : 0);
                            cmd.Parameters.AddWithValue("@vartoti_vaistai", vartotiVaistai ? 1 : 0);
                            cmd.Parameters.AddWithValue("@skausmo_lygis", skausmoLygis);
                            cmd.Parameters.AddWithValue("@nuovargio_lygis", nuovargioLygis);
                            cmd.ExecuteNonQuery();
                        }

                        string sqlAplinkosIrasas = @"
                    INSERT INTO aplinkos_irasas
                    (naudotojo_id, data, temperatura_c, triuksmo_lygis, sviesos_lygis,
                     oro_dregme_proc, kambario_vedinimas, lovos_patogumas)
                    VALUES
                    (@naudotojo_id, @data, @temperatura_c, @triuksmo_lygis, @sviesos_lygis,
                     @oro_dregme_proc, @kambario_vedinimas, @lovos_patogumas);
                ";

                        using (MySqlCommand cmd = new MySqlCommand(sqlAplinkosIrasas, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@naudotojo_id", irasas.NaudotojoId);
                            cmd.Parameters.AddWithValue("@data", irasas.Data);
                            cmd.Parameters.AddWithValue("@temperatura_c", temperaturaC);
                            cmd.Parameters.AddWithValue("@triuksmo_lygis", triuksmoLygis);
                            cmd.Parameters.AddWithValue("@sviesos_lygis", sviesosLygis);
                            cmd.Parameters.AddWithValue("@oro_dregme_proc", oroDregmeProc);
                            cmd.Parameters.AddWithValue("@kambario_vedinimas", kambarioVedinimas ? 1 : 0);
                            cmd.Parameters.AddWithValue("@lovos_patogumas", lovosPatogumas);
                            cmd.ExecuteNonQuery();
                        }

                        string sqlMiegoTikslas = @"
                    INSERT INTO miego_tikslas
                    (naudotojo_id, pageidaujama_trukme_min, minimali_trukme_min,
                     maksimali_trukme_min, aktyvus, nustatymo_data)
                    VALUES
                    (@naudotojo_id, @pageidaujama_trukme_min, @minimali_trukme_min,
                     @maksimali_trukme_min, 1, @nustatymo_data);
                ";

                        using (MySqlCommand cmd = new MySqlCommand(sqlMiegoTikslas, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@naudotojo_id", irasas.NaudotojoId);
                            cmd.Parameters.AddWithValue("@pageidaujama_trukme_min", pageidaujamaTrukmeMin);
                            cmd.Parameters.AddWithValue("@minimali_trukme_min", minimaliTrukmeMin);
                            cmd.Parameters.AddWithValue("@maksimali_trukme_min", maksimaliTrukmeMin);
                            cmd.Parameters.AddWithValue("@nustatymo_data", irasas.Data);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable GautiDienuIstorijaPagalNaudotoja(int naudotojoId)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT
                mi.data AS Data,
                CONCAT(FLOOR(mi.miego_trukme_min / 60), ' val. ', mi.miego_trukme_min % 60, ' min.') AS miego_trukme,
                mk.pavadinimas AS miego_kokybe,

                IFNULL(dt.pavadinimas, '-') AS dienos_tipas,

                CONCAT(IFNULL(FLOOR(di.ekrano_laikas_pries_mieg / 60), 0), ' val. ', IFNULL(di.ekrano_laikas_pries_mieg, 0) % 60, ' min.') AS ekranai_pries_miega,

                CONCAT(IFNULL(mit.kofeino_kiekis_mg, 0), ' mg') AS kofeinas,

                IFNULL(sl.pavadinimas, '-') AS streso_lygis,

                CASE 
                    WHEN p.prognozuojama_miego_trukme_min IS NULL THEN '-'
                    ELSE CONCAT(FLOOR(p.prognozuojama_miego_trukme_min / 60), ' val. ', p.prognozuojama_miego_trukme_min % 60, ' min.')
                END AS prognoze,

                CASE 
                    WHEN p.paklaida_min IS NULL THEN '-'
                    ELSE CONCAT(p.paklaida_min, ' min.')
                END AS paklaida,

                IFNULL(r.tekstas, '-') AS rekomendacija

            FROM miego_irasas mi

            JOIN miego_kokybe mk
                ON mi.miego_kokybes_id = mk.miego_kokybes_id

            LEFT JOIN dienos_irasas di
                ON mi.naudotojo_id = di.naudotojo_id
               AND mi.data = di.data

            LEFT JOIN dienos_tipas dt
                ON di.dienos_tipo_id = dt.dienos_tipo_id

            LEFT JOIN mitybos_irasas mit
                ON mi.naudotojo_id = mit.naudotojo_id
               AND mi.data = mit.data

            LEFT JOIN streso_irasas si
                ON mi.naudotojo_id = si.naudotojo_id
               AND mi.data = si.data

            LEFT JOIN streso_lygis sl
                ON si.streso_lygis_id = sl.streso_lygio_id

            LEFT JOIN prognoze p
                ON mi.naudotojo_id = p.naudotojo_id
               AND mi.data = p.data

            LEFT JOIN rekomendacija r
                ON p.prognozes_id = r.prognozes_id

            WHERE mi.naudotojo_id = @naudotojo_id

            ORDER BY mi.data DESC, mi.miego_iraso_id DESC;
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
