using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MiegoPrognozavimoSistema.Database;
using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Repositories;
using MiegoPrognozavimoSistema.Services;

namespace MiegoPrognozavimoSistema.Forms
{
    public partial class MainForm : Form
    {
        private readonly Naudotojas naudotojas;
        private readonly PrognozeRepository prognozeRepository;
        private readonly PrognozesService prognozesService;
        private readonly PrognozesDuomenysRepository prognozesDuomenysRepository;
        private readonly RekomendacijaRepository rekomendacijaRepository;
        private readonly RekomendacijosService rekomendacijosService;

        public MainForm(Naudotojas naudotojas)
        {
            InitializeComponent();

            this.FormClosed += MainForm_FormClosed;

            this.naudotojas = naudotojas;
            prognozeRepository = new PrognozeRepository();
            prognozesService = new PrognozesService();
            prognozesDuomenysRepository = new PrognozesDuomenysRepository();
            rekomendacijaRepository = new RekomendacijaRepository();
            rekomendacijosService = new RekomendacijosService();

            lblNaudotojas.Text = naudotojas.PilnasVardas;
            AtnaujintiDienuSarasa();
        }

        private void btnNaujasIrasas_Click(object sender, EventArgs e)
        {
            NaujasMiegoIrasasForm forma = new NaujasMiegoIrasasForm(naudotojas.NaudotojoId);

            if (forma.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ApskaiciuotiPrognozeAutomatiskai();
                    AtnaujintiDienuSarasa();
                    lblInfo.Text = "Įrašas išsaugotas. Prognozė ir rekomendacija sugeneruotos automatiškai.";
                }
                catch (Exception ex)
                {
                    lblInfo.Text = "Įrašas išsaugotas, bet nepavyko automatiškai apskaičiuoti prognozės arba rekomendacijos.";
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnManoMiegoIrasai_Click(object sender, EventArgs e)
        {
            AtnaujintiDienuSarasa();
            lblInfo.Text = "Rodomi jūsų įrašai pagal datą. Pasirinkite datą ir peržiūrėkite detales.";
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void listBoxDatos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxDatos.SelectedItem is DatosElementas pasirinktaData)
            {
                RodytiDienosDetales(pasirinktaData.Data);
            }
        }

        private void AtnaujintiDienuSarasa()
        {
            DateTime? anksciauPasirinkta = null;

            if (listBoxDatos.SelectedItem is DatosElementas pasirinktaData)
                anksciauPasirinkta = pasirinktaData.Data;

            List<DateTime> datos = GautiNaudotojoIrasuDatas();
            listBoxDatos.Items.Clear();

            foreach (DateTime data in datos)
            {
                listBoxDatos.Items.Add(new DatosElementas(data));
            }

            if (listBoxDatos.Items.Count == 0)
            {
                IsvalytiDienosDetales();
                lblInfo.Text = "Įrašų dar nėra. Sukurkite naują dienos ir miego įrašą.";
                return;
            }

            int pasirinkimoIndeksas = 0;

            if (anksciauPasirinkta.HasValue)
            {
                for (int i = 0; i < listBoxDatos.Items.Count; i++)
                {
                    if (listBoxDatos.Items[i] is DatosElementas elementas && elementas.Data.Date == anksciauPasirinkta.Value.Date)
                    {
                        pasirinkimoIndeksas = i;
                        break;
                    }
                }
            }

            listBoxDatos.SelectedIndex = pasirinkimoIndeksas;
        }

        private List<DateTime> GautiNaudotojoIrasuDatas()
        {
            List<DateTime> datos = new List<DateTime>();

            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT DISTINCT data
                    FROM miego_irasas
                    WHERE naudotojo_id = @naudotojo_id
                    ORDER BY data DESC;
                ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@naudotojo_id", naudotojas.NaudotojoId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            datos.Add(Convert.ToDateTime(reader["data"]));
                        }
                    }
                }
            }

            return datos;
        }

        private void RodytiDienosDetales(DateTime data)
        {
            try
            {
                DienosDetales? detales = GautiDienosDetales(data);

                if (detales == null)
                {
                    IsvalytiDienosDetales();
                    lblInfo.Text = "Nepavyko rasti pasirinktos dienos duomenų.";
                    return;
                }

                UzpildytiDienosDetales(detales);
                lblInfo.Text = "Rodomi pasirinktos dienos duomenys: " + data.ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                lblInfo.Text = "Nepavyko parodyti pasirinktos dienos detalių.";
                MessageBox.Show(ex.Message);
            }
        }

        private DienosDetales? GautiDienosDetales(DateTime data)
        {
            using (MySqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        mi.data,
                        mi.uzmigimo_laikas,
                        mi.prabudimo_laikas,
                        mi.miego_trukme_min,
                        mi.naktiniu_prabudimu_sk,
                        mi.uzmigimo_trukme_min,
                        mk.pavadinimas AS miego_kokybe,

                        dt.pavadinimas AS dienos_tipas,
                        di.darbo_valandos,
                        di.ekrano_laikas_min,
                        di.ekrano_laikas_pries_mieg,
                        di.fizinis_aktyvumas_min,
                        di.lauke_praleista_min,
                        di.dienos_miegas_min,

                        mit.paskutinio_valgio_laikas,
                        mit.sunkus_maistas_vakare,
                        mit.kofeino_kiekis_mg,
                        mit.paskutinio_kofeino_laikas,
                        mit.alkoholio_kiekis_vnt,
                        mit.vandens_kiekis_l,

                        sl.pavadinimas AS streso_lygis,
                        si.nerimo_lygis,
                        si.nuotaikos_lygis,
                        si.emocinis_nuovargis,

                        svi.sirdies_ritmas,
                        svi.liga_simptomai,
                        svi.rukymo_statusas,
                        svi.vartoti_vaistai,
                        svi.skausmo_lygis,
                        svi.nuovargio_lygis,

                        ai.temperatura_c,
                        ai.triuksmo_lygis,
                        ai.sviesos_lygis,
                        ai.oro_dregme_proc,
                        ai.kambario_vedinimas,
                        ai.lovos_patogumas,

                        mt.pageidaujama_trukme_min,
                        mt.minimali_trukme_min,
                        mt.maksimali_trukme_min,

                        p.prognozes_id,
                        p.prognozuojama_miego_trukme_min,
                        p.faktine_miego_trukme_min,
                        p.paklaida_min,
                        p.prognozes_sukurimo_laikas,

                        rt.pavadinimas AS rekomendacijos_tipas,
                        r.tekstas AS rekomendacija,
                        r.sukurimo_data AS rekomendacijos_sukurimo_data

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

                    LEFT JOIN prognoze p
                        ON p.prognozes_id = (
                            SELECT p2.prognozes_id
                            FROM prognoze p2
                            WHERE p2.naudotojo_id = mi.naudotojo_id
                              AND p2.data = mi.data
                            ORDER BY p2.prognozes_id DESC
                            LIMIT 1
                        )

                    LEFT JOIN rekomendacija r
                        ON r.rekomendacijos_id = (
                            SELECT r2.rekomendacijos_id
                            FROM rekomendacija r2
                            WHERE r2.prognozes_id = p.prognozes_id
                            ORDER BY r2.rekomendacijos_id DESC
                            LIMIT 1
                        )

                    LEFT JOIN rekomendacijos_tipas rt
                        ON r.rekomendacijos_tipo_id = rt.rekomendacijos_tipo_id

                    WHERE mi.naudotojo_id = @naudotojo_id
                      AND mi.data = @data

                    ORDER BY mi.miego_iraso_id DESC
                    LIMIT 1;
                ";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@naudotojo_id", naudotojas.NaudotojoId);
                    cmd.Parameters.AddWithValue("@data", data.Date);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new DienosDetales
                            {
                                Data = Convert.ToDateTime(reader["data"]),
                                UzmigimoLaikas = GautiTime(reader, "uzmigimo_laikas"),
                                PrabudimoLaikas = GautiTime(reader, "prabudimo_laikas"),
                                MiegoTrukmeMin = GautiInt(reader, "miego_trukme_min"),
                                NaktiniuPrabudimuSk = GautiInt(reader, "naktiniu_prabudimu_sk"),
                                UzmigimoTrukmeMin = GautiInt(reader, "uzmigimo_trukme_min"),
                                MiegoKokybe = GautiTeksta(reader, "miego_kokybe"),

                                DienosTipas = GautiTeksta(reader, "dienos_tipas"),
                                DarboValandos = GautiDecimal(reader, "darbo_valandos"),
                                EkranoLaikasMin = GautiInt(reader, "ekrano_laikas_min"),
                                EkranoLaikasPriesMieg = GautiInt(reader, "ekrano_laikas_pries_mieg"),
                                FizinisAktyvumasMin = GautiInt(reader, "fizinis_aktyvumas_min"),
                                LaukePraleistaMin = GautiInt(reader, "lauke_praleista_min"),
                                DienosMiegasMin = GautiInt(reader, "dienos_miegas_min"),

                                PaskutinioValgioLaikas = GautiTime(reader, "paskutinio_valgio_laikas"),
                                SunkusMaistasVakare = GautiBool(reader, "sunkus_maistas_vakare"),
                                KofeinoKiekisMg = GautiInt(reader, "kofeino_kiekis_mg"),
                                PaskutinioKofeinoLaikas = GautiTime(reader, "paskutinio_kofeino_laikas"),
                                AlkoholioKiekisVnt = GautiInt(reader, "alkoholio_kiekis_vnt"),
                                VandensKiekisL = GautiDecimal(reader, "vandens_kiekis_l"),

                                StresoLygis = GautiTeksta(reader, "streso_lygis"),
                                NerimoLygis = GautiInt(reader, "nerimo_lygis"),
                                NuotaikosLygis = GautiInt(reader, "nuotaikos_lygis"),
                                EmocinisNuovargis = GautiInt(reader, "emocinis_nuovargis"),

                                SirdiesRitmas = GautiInt(reader, "sirdies_ritmas"),
                                LigaSimptomai = GautiBool(reader, "liga_simptomai"),
                                RukymoStatusas = GautiBool(reader, "rukymo_statusas"),
                                VartotiVaistai = GautiBool(reader, "vartoti_vaistai"),
                                SkausmoLygis = GautiInt(reader, "skausmo_lygis"),
                                NuovargioLygis = GautiInt(reader, "nuovargio_lygis"),

                                TemperaturaC = GautiDecimal(reader, "temperatura_c"),
                                TriuksmoLygis = GautiInt(reader, "triuksmo_lygis"),
                                SviesosLygis = GautiInt(reader, "sviesos_lygis"),
                                OroDregmeProc = GautiInt(reader, "oro_dregme_proc"),
                                KambarioVedinimas = GautiBool(reader, "kambario_vedinimas"),
                                LovosPatogumas = GautiInt(reader, "lovos_patogumas"),

                                PageidaujamaTrukmeMin = GautiInt(reader, "pageidaujama_trukme_min"),
                                MinimaliTrukmeMin = GautiInt(reader, "minimali_trukme_min"),
                                MaksimaliTrukmeMin = GautiInt(reader, "maksimali_trukme_min"),

                                PrognozuojamaTrukmeMin = GautiInt(reader, "prognozuojama_miego_trukme_min"),
                                FaktineTrukmeMin = GautiInt(reader, "faktine_miego_trukme_min"),
                                PaklaidaMin = GautiInt(reader, "paklaida_min"),
                                PrognozesSukurimoLaikas = GautiTime(reader, "prognozes_sukurimo_laikas"),

                                RekomendacijosTipas = GautiTeksta(reader, "rekomendacijos_tipas"),
                                Rekomendacija = GautiTeksta(reader, "rekomendacija"),
                                RekomendacijosSukurimoData = GautiDate(reader, "rekomendacijos_sukurimo_data")
                            };
                        }
                    }
                }
            }

            return null;
        }

        private void UzpildytiDienosDetales(DienosDetales d)
        {
            lblSantraukaData.Text = d.Data.ToString("yyyy-MM-dd");
            lblSantraukaFaktiskai.Text = FormatuotiMinutes(d.FaktineTrukmeMin ?? d.MiegoTrukmeMin);
            lblSantraukaPrognoze.Text = FormatuotiMinutes(d.PrognozuojamaTrukmeMin);
            lblSantraukaPaklaida.Text = FormatuotiMinutes(d.PaklaidaMin);
            txtSantraukaRekomendacija.Text = string.IsNullOrWhiteSpace(d.Rekomendacija) ? "Rekomendacija dar nesugeneruota." : d.Rekomendacija;

            lblMiegasUzmigimo.Text = FormatuotiLaika(d.UzmigimoLaikas);
            lblMiegasPrabudimo.Text = FormatuotiLaika(d.PrabudimoLaikas);
            lblMiegasTrukme.Text = FormatuotiMinutes(d.MiegoTrukmeMin);
            lblMiegasPrabudimai.Text = FormatuotiSkaiciu(d.NaktiniuPrabudimuSk);
            lblMiegasUzmigimoTrukme.Text = FormatuotiMinutes(d.UzmigimoTrukmeMin);
            lblMiegasKokybe.Text = FormatuotiTeksta(d.MiegoKokybe);

            lblDienaTipas.Text = FormatuotiTeksta(d.DienosTipas);
            lblDienaDarbas.Text = FormatuotiValandas(d.DarboValandos);
            lblDienaEkranai.Text = FormatuotiMinutes(d.EkranoLaikasMin);
            lblDienaEkranaiPriesMiega.Text = FormatuotiMinutes(d.EkranoLaikasPriesMieg);
            lblDienaFizinisAktyvumas.Text = FormatuotiMinutes(d.FizinisAktyvumasMin);
            lblDienaLauke.Text = FormatuotiMinutes(d.LaukePraleistaMin);
            lblDienaDienosMiegas.Text = FormatuotiMinutes(d.DienosMiegasMin);

            lblMitybaValgioLaikas.Text = FormatuotiLaika(d.PaskutinioValgioLaikas);
            lblMitybaSunkusMaistas.Text = FormatuotiBool(d.SunkusMaistasVakare);
            lblMitybaKofeinas.Text = d.KofeinoKiekisMg.HasValue ? d.KofeinoKiekisMg.Value + " mg" : "-";
            lblMitybaKofeinoLaikas.Text = FormatuotiLaika(d.PaskutinioKofeinoLaikas);
            lblMitybaAlkoholis.Text = FormatuotiSkaiciu(d.AlkoholioKiekisVnt);
            lblMitybaVanduo.Text = d.VandensKiekisL.HasValue ? d.VandensKiekisL.Value.ToString("0.0") + " l" : "-";

            lblStresasLygis.Text = FormatuotiTeksta(d.StresoLygis);
            lblStresasNerimas.Text = FormatuotiSkaiciu(d.NerimoLygis);
            lblStresasNuotaika.Text = FormatuotiSkaiciu(d.NuotaikosLygis);
            lblStresasEmocinisNuovargis.Text = FormatuotiSkaiciu(d.EmocinisNuovargis);
            lblSveikataSirdiesRitmas.Text = d.SirdiesRitmas.HasValue ? d.SirdiesRitmas.Value + " bpm" : "-";
            lblSveikataLiga.Text = FormatuotiBool(d.LigaSimptomai);
            lblSveikataRuko.Text = FormatuotiBool(d.RukymoStatusas);
            lblSveikataVaistai.Text = FormatuotiBool(d.VartotiVaistai);
            lblSveikataSkausmas.Text = FormatuotiSkaiciu(d.SkausmoLygis);
            lblSveikataNuovargis.Text = FormatuotiSkaiciu(d.NuovargioLygis);

            lblAplinkaTemperatura.Text = d.TemperaturaC.HasValue ? d.TemperaturaC.Value.ToString("0.0") + " °C" : "-";
            lblAplinkaTriuksmas.Text = FormatuotiSkaiciu(d.TriuksmoLygis);
            lblAplinkaSviesa.Text = FormatuotiSkaiciu(d.SviesosLygis);
            lblAplinkaDregme.Text = d.OroDregmeProc.HasValue ? d.OroDregmeProc.Value + " %" : "-";
            lblAplinkaVedinimas.Text = FormatuotiBool(d.KambarioVedinimas);
            lblAplinkaLova.Text = FormatuotiSkaiciu(d.LovosPatogumas);
            lblTikslasPageidaujama.Text = FormatuotiMinutes(d.PageidaujamaTrukmeMin);
            lblTikslasMinimali.Text = FormatuotiMinutes(d.MinimaliTrukmeMin);
            lblTikslasMaksimali.Text = FormatuotiMinutes(d.MaksimaliTrukmeMin);

            lblPrognozePrognozuojama.Text = FormatuotiMinutes(d.PrognozuojamaTrukmeMin);
            lblPrognozeFaktine.Text = FormatuotiMinutes(d.FaktineTrukmeMin);
            lblPrognozePaklaida.Text = FormatuotiMinutes(d.PaklaidaMin);
            lblPrognozeSukurimoLaikas.Text = FormatuotiLaika(d.PrognozesSukurimoLaikas);

            lblRekomendacijaTipas.Text = FormatuotiTeksta(d.RekomendacijosTipas);
            lblRekomendacijaData.Text = d.RekomendacijosSukurimoData.HasValue ? d.RekomendacijosSukurimoData.Value.ToString("yyyy-MM-dd") : "-";
            txtRekomendacijaTekstas.Text = string.IsNullOrWhiteSpace(d.Rekomendacija) ? "Rekomendacija dar nesugeneruota." : d.Rekomendacija;
        }

        private void IsvalytiDienosDetales()
        {
            lblSantraukaData.Text = "-";
            lblSantraukaFaktiskai.Text = "-";
            lblSantraukaPrognoze.Text = "-";
            lblSantraukaPaklaida.Text = "-";
            txtSantraukaRekomendacija.Text = "Pasirinkite datą arba sukurkite naują įrašą.";
        }

        private void ApskaiciuotiPrognozeAutomatiskai()
        {
            PrognozesDuomenys? duomenys = prognozesDuomenysRepository.GautiNaujausiusDuomenis(naudotojas.NaudotojoId);

            if (duomenys == null)
            {
                lblInfo.Text = "Nepavyko gauti duomenų prognozei.";
                return;
            }

            bool prognozeJauYra = prognozeRepository.ArPrognozeEgzistuoja(naudotojas.NaudotojoId, duomenys.Data);

            if (prognozeJauYra)
            {
                lblInfo.Text = "Šiai dienai prognozė jau buvo apskaičiuota.";
                return;
            }

            Prognoze prognoze = prognozesService.ApskaiciuotiPrognoze(duomenys);
            prognozeRepository.PridetiPrognoze(prognoze);
            SugeneruotiRekomendacijaAutomatiskai();
        }

        private void SugeneruotiRekomendacijaAutomatiskai()
        {
            Prognoze? naujausiaPrognoze = prognozeRepository.GautiNaujausiaPrognozePagalNaudotoja(naudotojas.NaudotojoId);

            if (naujausiaPrognoze == null)
            {
                lblInfo.Text = "Prognozė nerasta, todėl rekomendacija nesugeneruota.";
                return;
            }

            bool rekomendacijaJauYra = rekomendacijaRepository.ArRekomendacijaEgzistuoja(naujausiaPrognoze.PrognozesId);

            if (rekomendacijaJauYra)
            {
                lblInfo.Text = "Šiai prognozei rekomendacija jau buvo sugeneruota.";
                return;
            }

            PrognozesDuomenys? duomenys = prognozesDuomenysRepository.GautiNaujausiusDuomenis(naudotojas.NaudotojoId);

            if (duomenys == null)
            {
                lblInfo.Text = "Nepavyko gauti duomenų rekomendacijai.";
                return;
            }

            Rekomendacija rekomendacija = rekomendacijosService.SugeneruotiRekomendacija(naujausiaPrognoze, duomenys);
            rekomendacijaRepository.PridetiRekomendacija(rekomendacija);
        }

        private int? GautiInt(MySqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? null : Convert.ToInt32(reader[column]);
        }

        private decimal? GautiDecimal(MySqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? null : Convert.ToDecimal(reader[column]);
        }

        private TimeSpan? GautiTime(MySqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? null : (TimeSpan)reader[column];
        }

        private DateTime? GautiDate(MySqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? null : Convert.ToDateTime(reader[column]);
        }

        private bool? GautiBool(MySqlDataReader reader, string column)
        {
            if (reader[column] == DBNull.Value)
                return null;

            return Convert.ToInt32(reader[column]) == 1;
        }

        private string GautiTeksta(MySqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? "" : reader[column].ToString() ?? "";
        }

        private string FormatuotiMinutes(int? minutes)
        {
            if (!minutes.HasValue)
                return "-";

            int valandos = minutes.Value / 60;
            int min = minutes.Value % 60;
            return valandos + " val. " + min + " min.";
        }

        private string FormatuotiValandas(decimal? valandos)
        {
            if (!valandos.HasValue)
                return "-";

            int pilnosValandos = (int)Math.Floor(valandos.Value);
            int minutes = (int)Math.Round((valandos.Value - pilnosValandos) * 60);
            return pilnosValandos + " val. " + minutes + " min.";
        }

        private string FormatuotiLaika(TimeSpan? laikas)
        {
            return laikas.HasValue ? laikas.Value.ToString(@"hh\:mm") : "-";
        }

        private string FormatuotiBool(bool? reiksme)
        {
            if (!reiksme.HasValue)
                return "-";

            return reiksme.Value ? "Taip" : "Ne";
        }

        private string FormatuotiSkaiciu(int? reiksme)
        {
            return reiksme.HasValue ? reiksme.Value.ToString() : "-";
        }

        private string FormatuotiTeksta(string tekstas)
        {
            return string.IsNullOrWhiteSpace(tekstas) ? "-" : tekstas;
        }

        private class DatosElementas
        {
            public DateTime Data { get; }

            public DatosElementas(DateTime data)
            {
                Data = data.Date;
            }

            public override string ToString()
            {
                return Data.ToString("yyyy-MM-dd");
            }
        }

        private class DienosDetales
        {
            public DateTime Data { get; set; }
            public TimeSpan? UzmigimoLaikas { get; set; }
            public TimeSpan? PrabudimoLaikas { get; set; }
            public int? MiegoTrukmeMin { get; set; }
            public int? NaktiniuPrabudimuSk { get; set; }
            public int? UzmigimoTrukmeMin { get; set; }
            public string MiegoKokybe { get; set; } = "";

            public string DienosTipas { get; set; } = "";
            public decimal? DarboValandos { get; set; }
            public int? EkranoLaikasMin { get; set; }
            public int? EkranoLaikasPriesMieg { get; set; }
            public int? FizinisAktyvumasMin { get; set; }
            public int? LaukePraleistaMin { get; set; }
            public int? DienosMiegasMin { get; set; }

            public TimeSpan? PaskutinioValgioLaikas { get; set; }
            public bool? SunkusMaistasVakare { get; set; }
            public int? KofeinoKiekisMg { get; set; }
            public TimeSpan? PaskutinioKofeinoLaikas { get; set; }
            public int? AlkoholioKiekisVnt { get; set; }
            public decimal? VandensKiekisL { get; set; }

            public string StresoLygis { get; set; } = "";
            public int? NerimoLygis { get; set; }
            public int? NuotaikosLygis { get; set; }
            public int? EmocinisNuovargis { get; set; }

            public int? SirdiesRitmas { get; set; }
            public bool? LigaSimptomai { get; set; }
            public bool? RukymoStatusas { get; set; }
            public bool? VartotiVaistai { get; set; }
            public int? SkausmoLygis { get; set; }
            public int? NuovargioLygis { get; set; }

            public decimal? TemperaturaC { get; set; }
            public int? TriuksmoLygis { get; set; }
            public int? SviesosLygis { get; set; }
            public int? OroDregmeProc { get; set; }
            public bool? KambarioVedinimas { get; set; }
            public int? LovosPatogumas { get; set; }

            public int? PageidaujamaTrukmeMin { get; set; }
            public int? MinimaliTrukmeMin { get; set; }
            public int? MaksimaliTrukmeMin { get; set; }

            public int? PrognozuojamaTrukmeMin { get; set; }
            public int? FaktineTrukmeMin { get; set; }
            public int? PaklaidaMin { get; set; }
            public TimeSpan? PrognozesSukurimoLaikas { get; set; }

            public string RekomendacijosTipas { get; set; } = "";
            public string Rekomendacija { get; set; } = "";
            public DateTime? RekomendacijosSukurimoData { get; set; }
        }
    }
}
