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
    public class PrognozesDuomenysRepository
    {
        public PrognozesDuomenys? GautiNaujausiusDuomenis(int naudotojoId)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        mi.naudotojo_id,
                        mi.data,
                        mi.miego_trukme_min,
                        mi.naktiniu_prabudimu_sk,
                        mi.uzmigimo_trukme_min,
                        mi.miego_kokybes_id,

                        IFNULL(di.darbo_valandos, 0) AS darbo_valandos,
                        IFNULL(di.ekrano_laikas_min, 0) AS ekrano_laikas_min,
                        IFNULL(di.ekrano_laikas_pries_mieg, 0) AS ekrano_laikas_pries_mieg,
                        IFNULL(di.fizinis_aktyvumas_min, 0) AS fizinis_aktyvumas_min,
                        IFNULL(di.lauke_praleista_min, 0) AS lauke_praleista_min,
                        IFNULL(di.dienos_miegas_min, 0) AS dienos_miegas_min,

                        mi2.paskutinio_valgio_laikas,
                        IFNULL(mi2.sunkus_maistas_vakare, 0) AS sunkus_maistas_vakare,
                        IFNULL(mi2.kofeino_kiekis_mg, 0) AS kofeino_kiekis_mg,
                        mi2.paskutinio_kofeino_laikas,
                        IFNULL(mi2.alkoholio_kiekis_vnt, 0) AS alkoholio_kiekis_vnt,
                        IFNULL(mi2.vandens_kiekis_l, 2.0) AS vandens_kiekis_l,

                        IFNULL(si.streso_lygis_id, 3) AS streso_lygis_id,
                        IFNULL(si.nerimo_lygis, 5) AS nerimo_lygis,
                        IFNULL(si.nuotaikos_lygis, 5) AS nuotaikos_lygis,
                        IFNULL(si.emocinis_nuovargis, 5) AS emocinis_nuovargis,

                        IFNULL(svi.sirdies_ritmas, 70) AS sirdies_ritmas,
                        IFNULL(svi.liga_simptomai, 0) AS liga_simptomai,
                        IFNULL(svi.rukymo_statusas, 0) AS rukymo_statusas,
                        IFNULL(svi.vartoti_vaistai, 0) AS vartoti_vaistai,
                        IFNULL(svi.skausmo_lygis, 0) AS skausmo_lygis,
                        IFNULL(svi.nuovargio_lygis, 5) AS nuovargio_lygis,

                        IFNULL(ai.temperatura_c, 20.0) AS temperatura_c,
                        IFNULL(ai.triuksmo_lygis, 3) AS triuksmo_lygis,
                        IFNULL(ai.sviesos_lygis, 2) AS sviesos_lygis,
                        IFNULL(ai.oro_dregme_proc, 45) AS oro_dregme_proc,
                        IFNULL(ai.kambario_vedinimas, 1) AS kambario_vedinimas,
                        IFNULL(ai.lovos_patogumas, 7) AS lovos_patogumas,

                        IFNULL(mt.pageidaujama_trukme_min, 480) AS pageidaujama_trukme_min,
                        IFNULL(mt.minimali_trukme_min, 420) AS minimali_trukme_min,
                        IFNULL(mt.maksimali_trukme_min, 540) AS maksimali_trukme_min

                    FROM miego_irasas mi

                    LEFT JOIN dienos_irasas di
                        ON mi.naudotojo_id = di.naudotojo_id
                       AND mi.data = di.data

                    LEFT JOIN mitybos_irasas mi2
                        ON mi.naudotojo_id = mi2.naudotojo_id
                       AND mi.data = mi2.data

                    LEFT JOIN streso_irasas si
                        ON mi.naudotojo_id = si.naudotojo_id
                       AND mi.data = si.data

                    LEFT JOIN sveikatos_irasas svi
                        ON mi.naudotojo_id = svi.naudotojo_id
                       AND mi.data = svi.data

                    LEFT JOIN aplinkos_irasas ai
                        ON mi.naudotojo_id = ai.naudotojo_id
                       AND mi.data = ai.data

                    LEFT JOIN miego_tikslas mt
                        ON mt.miego_tikslo_id = (
                            SELECT mt2.miego_tikslo_id
                            FROM miego_tikslas mt2
                            WHERE mt2.naudotojo_id = mi.naudotojo_id
                              AND mt2.aktyvus = 1
                            ORDER BY mt2.nustatymo_data DESC, mt2.miego_tikslo_id DESC
                            LIMIT 1
                        )

                    WHERE mi.naudotojo_id = @naudotojo_id
                    ORDER BY mi.data DESC, mi.miego_iraso_id DESC
                    LIMIT 1;
                ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@naudotojo_id", naudotojoId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new PrognozesDuomenys
                            {
                                NaudotojoId = Convert.ToInt32(reader["naudotojo_id"]),
                                Data = Convert.ToDateTime(reader["data"]),

                                MiegoTrukmeMin = Convert.ToInt32(reader["miego_trukme_min"]),
                                NaktiniuPrabudimuSk = Convert.ToInt32(reader["naktiniu_prabudimu_sk"]),
                                UzmigimoTrukmeMin = Convert.ToInt32(reader["uzmigimo_trukme_min"]),
                                MiegoKokybesId = Convert.ToInt32(reader["miego_kokybes_id"]),

                                DarboValandos = Convert.ToDecimal(reader["darbo_valandos"]),
                                EkranoLaikasMin = Convert.ToInt32(reader["ekrano_laikas_min"]),
                                EkranoLaikasPriesMieg = Convert.ToInt32(reader["ekrano_laikas_pries_mieg"]),
                                FizinisAktyvumasMin = Convert.ToInt32(reader["fizinis_aktyvumas_min"]),
                                LaukePraleistaMin = Convert.ToInt32(reader["lauke_praleista_min"]),
                                DienosMiegasMin = Convert.ToInt32(reader["dienos_miegas_min"]),

                                PaskutinioValgioLaikas = reader["paskutinio_valgio_laikas"] == DBNull.Value ? null : (TimeSpan)reader["paskutinio_valgio_laikas"],
                                SunkusMaistasVakare = Convert.ToInt32(reader["sunkus_maistas_vakare"]) == 1,
                                KofeinoKiekisMg = Convert.ToInt32(reader["kofeino_kiekis_mg"]),
                                PaskutinioKofeinoLaikas = reader["paskutinio_kofeino_laikas"] == DBNull.Value ? null : (TimeSpan)reader["paskutinio_kofeino_laikas"],
                                AlkoholioKiekisVnt = Convert.ToInt32(reader["alkoholio_kiekis_vnt"]),
                                VandensKiekisL = Convert.ToDecimal(reader["vandens_kiekis_l"]),

                                StresoLygisId = Convert.ToInt32(reader["streso_lygis_id"]),
                                NerimoLygis = Convert.ToInt32(reader["nerimo_lygis"]),
                                NuotaikosLygis = Convert.ToInt32(reader["nuotaikos_lygis"]),
                                EmocinisNuovargis = Convert.ToInt32(reader["emocinis_nuovargis"]),

                                SirdiesRitmas = Convert.ToInt32(reader["sirdies_ritmas"]),
                                LigaSimptomai = Convert.ToInt32(reader["liga_simptomai"]) == 1,
                                RukymoStatusas = Convert.ToInt32(reader["rukymo_statusas"]) == 1,
                                VartotiVaistai = Convert.ToInt32(reader["vartoti_vaistai"]) == 1,
                                SkausmoLygis = Convert.ToInt32(reader["skausmo_lygis"]),
                                NuovargioLygis = Convert.ToInt32(reader["nuovargio_lygis"]),

                                TemperaturaC = Convert.ToDecimal(reader["temperatura_c"]),
                                TriuksmoLygis = Convert.ToInt32(reader["triuksmo_lygis"]),
                                SviesosLygis = Convert.ToInt32(reader["sviesos_lygis"]),
                                OroDregmeProc = Convert.ToInt32(reader["oro_dregme_proc"]),
                                KambarioVedinimas = Convert.ToInt32(reader["kambario_vedinimas"]) == 1,
                                LovosPatogumas = Convert.ToInt32(reader["lovos_patogumas"]),

                                PageidaujamaTrukmeMin = Convert.ToInt32(reader["pageidaujama_trukme_min"]),
                                MinimaliTrukmeMin = Convert.ToInt32(reader["minimali_trukme_min"]),
                                MaksimaliTrukmeMin = Convert.ToInt32(reader["maksimali_trukme_min"])
                            };
                        }
                    }
                }
            }

            return null;
        }
    }
}
