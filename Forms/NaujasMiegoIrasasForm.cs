using System;
using System.Windows.Forms;
using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Repositories;

namespace MiegoPrognozavimoSistema.Forms
{
    public partial class NaujasMiegoIrasasForm : Form
    {
        private readonly int naudotojoId;
        private readonly MiegoRepository miegoRepository;

        public NaujasMiegoIrasasForm(int naudotojoId)
        {
            InitializeComponent();

            this.naudotojoId = naudotojoId;
            miegoRepository = new MiegoRepository();

            lblKlaida.Text = "";
            UzkrautiMiegoKokybes();
            UzkrautiDienosTipus();

            numKofeinas.ValueChanged += numKofeinas_ValueChanged;
            numKofeinas.TextChanged += numKofeinas_TextChanged;
            chkNaudotiMinMaxTikslus.CheckedChanged += chkNaudotiMinMaxTikslus_CheckedChanged;
            numPageidaujamaVal.ValueChanged += PageidaujamaTikslas_ValueChanged;
            numPageidaujamaMin.ValueChanged += PageidaujamaTikslas_ValueChanged;

            AtnaujintiKofeinoLaikoBusena();
            AtnaujintiMinMaxTiksluBusena();
        }

        private void UzkrautiMiegoKokybes()
        {
            cmbMiegoKokybe.Items.Clear();

            cmbMiegoKokybe.Items.Add(new Pasirinkimas(1, "Labai prasta"));
            cmbMiegoKokybe.Items.Add(new Pasirinkimas(2, "Prasta"));
            cmbMiegoKokybe.Items.Add(new Pasirinkimas(3, "Vidutinė"));
            cmbMiegoKokybe.Items.Add(new Pasirinkimas(4, "Gera"));
            cmbMiegoKokybe.Items.Add(new Pasirinkimas(5, "Labai gera"));

            cmbMiegoKokybe.SelectedIndex = 3;
        }

        private void UzkrautiDienosTipus()
        {
            cmbDienosTipas.Items.Clear();

            cmbDienosTipas.Items.Add(new Pasirinkimas(1, "Darbo diena"));
            cmbDienosTipas.Items.Add(new Pasirinkimas(2, "Poilsio diena"));
            cmbDienosTipas.Items.Add(new Pasirinkimas(3, "Savaitgalis"));
            cmbDienosTipas.Items.Add(new Pasirinkimas(4, "Šventinė diena"));
            cmbDienosTipas.Items.Add(new Pasirinkimas(5, "Egzaminų / atsiskaitymų diena"));

            cmbDienosTipas.SelectedIndex = 0;
        }

        private int SkaiciuotiMiegoTrukmeMin()
        {
            TimeSpan uzmigimo = dtpUzmigimoLaikas.Value.TimeOfDay;
            TimeSpan prabudimo = dtpPrabudimoLaikas.Value.TimeOfDay;

            DateTime pradzia = DateTime.Today.Add(uzmigimo);
            DateTime pabaiga = DateTime.Today.Add(prabudimo);

            if (pabaiga <= pradzia)
            {
                pabaiga = pabaiga.AddDays(1);
            }

            return (int)(pabaiga - pradzia).TotalMinutes;
        }

        private int KonvertuotiTrukmeIMinutes(NumericUpDown valandos, NumericUpDown minutes)
        {
            return Convert.ToInt32(valandos.Value) * 60 + Convert.ToInt32(minutes.Value);
        }

        private decimal KonvertuotiTrukmeIValandas(NumericUpDown valandos, NumericUpDown minutes)
        {
            return Convert.ToDecimal(valandos.Value) + Convert.ToDecimal(minutes.Value) / 60m;
        }

        private void cmbDienosTipas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDienosTipas.SelectedItem == null)
                return;

            string dienosTipas = cmbDienosTipas.SelectedItem.ToString() ?? "";

            if (dienosTipas.Contains("Poilsio") || dienosTipas.Contains("Šventinė"))
            {
                numDarboValandosVal.Value = 0;
                numDarboValandosMin.Value = 0;
                numDarboValandosVal.Enabled = false;
                numDarboValandosMin.Enabled = false;
            }
            else
            {
                numDarboValandosVal.Enabled = true;
                numDarboValandosMin.Enabled = true;
            }
        }

        private void numKofeinas_ValueChanged(object sender, EventArgs e)
        {
            AtnaujintiKofeinoLaikoBusena();
        }

        private void numKofeinas_TextChanged(object sender, EventArgs e)
        {
            AtnaujintiKofeinoLaikoBusena();
        }

        private void AtnaujintiKofeinoLaikoBusena()
        {
            bool kofeinasVartotas = numKofeinas.Value > 0;

            dtpPaskutinioKofeinoLaikas.Enabled = kofeinasVartotas;
        }

        private void chkNaudotiMinMaxTikslus_CheckedChanged(object? sender, EventArgs e)
        {
            AtnaujintiMinMaxTiksluBusena();
        }

        private void PageidaujamaTikslas_ValueChanged(object? sender, EventArgs e)
        {
            if (!chkNaudotiMinMaxTikslus.Checked)
            {
                AtnaujintiMinMaxTiksluBusena();
            }
        }

        private void AtnaujintiMinMaxTiksluBusena()
        {
            bool naudotiRankiniuBudu = chkNaudotiMinMaxTikslus.Checked;

            numMinimaliVal.Enabled = naudotiRankiniuBudu;
            numMinimaliMin.Enabled = naudotiRankiniuBudu;
            numMaksimaliVal.Enabled = naudotiRankiniuBudu;
            numMaksimaliMin.Enabled = naudotiRankiniuBudu;

            if (!naudotiRankiniuBudu)
            {
                int pageidaujamaMin = KonvertuotiTrukmeIMinutes(numPageidaujamaVal, numPageidaujamaMin);
                int minimaliMin = Math.Max(240, pageidaujamaMin - 60);
                int maksimaliMin = Math.Min(720, pageidaujamaMin + 60);

                NustatytiTrukmesLaukus(numMinimaliVal, numMinimaliMin, minimaliMin);
                NustatytiTrukmesLaukus(numMaksimaliVal, numMaksimaliMin, maksimaliMin);
            }
        }

        private void NustatytiTrukmesLaukus(NumericUpDown valandos, NumericUpDown minutes, int bendraiMinuciu)
        {
            int val = bendraiMinuciu / 60;
            int min = bendraiMinuciu % 60;

            if (val < valandos.Minimum)
                val = Convert.ToInt32(valandos.Minimum);

            if (val > valandos.Maximum)
                val = Convert.ToInt32(valandos.Maximum);

            valandos.Value = val;
            minutes.Value = min;
        }

        private void btnIssaugoti_Click(object sender, EventArgs e)
        {
            lblKlaida.Text = "";

            try
            {
                if (cmbMiegoKokybe.SelectedItem == null)
                {
                    lblKlaida.Text = "Pasirinkite miego kokybę.";
                    tabControl1.SelectedTab = tabMiegas;
                    return;
                }

                if (cmbDienosTipas.SelectedItem == null)
                {
                    lblKlaida.Text = "Pasirinkite dienos tipą.";
                    tabControl1.SelectedTab = tabDiena;
                    return;
                }

                int miegoTrukmeMin = SkaiciuotiMiegoTrukmeMin();

                if (miegoTrukmeMin <= 0)
                {
                    lblKlaida.Text = "Neteisingai įvesti miego laikai.";
                    tabControl1.SelectedTab = tabMiegas;
                    return;
                }

                int pageidaujamaTrukmeMin = KonvertuotiTrukmeIMinutes(numPageidaujamaVal, numPageidaujamaMin);
                int minimaliTrukmeMin;
                int maksimaliTrukmeMin;

                if (chkNaudotiMinMaxTikslus.Checked)
                {
                    minimaliTrukmeMin = KonvertuotiTrukmeIMinutes(numMinimaliVal, numMinimaliMin);
                    maksimaliTrukmeMin = KonvertuotiTrukmeIMinutes(numMaksimaliVal, numMaksimaliMin);

                    if (minimaliTrukmeMin > pageidaujamaTrukmeMin)
                    {
                        lblKlaida.Text = "Minimali miego trukmė negali būti didesnė už pageidaujamą.";
                        tabControl1.SelectedTab = tabAplinkaTikslas;
                        return;
                    }

                    if (pageidaujamaTrukmeMin > maksimaliTrukmeMin)
                    {
                        lblKlaida.Text = "Pageidaujama miego trukmė negali būti didesnė už maksimalią.";
                        tabControl1.SelectedTab = tabAplinkaTikslas;
                        return;
                    }
                }
                else
                {
                    minimaliTrukmeMin = Math.Max(240, pageidaujamaTrukmeMin - 60);
                    maksimaliTrukmeMin = Math.Min(720, pageidaujamaTrukmeMin + 60);
                }

                Pasirinkimas pasirinktaKokybe = (Pasirinkimas)cmbMiegoKokybe.SelectedItem;
                Pasirinkimas pasirinktasDienosTipas = (Pasirinkimas)cmbDienosTipas.SelectedItem;

                TimeSpan? paskutinioKofeinoLaikas = null;

                if (numKofeinas.Value > 0)
                {
                    paskutinioKofeinoLaikas = dtpPaskutinioKofeinoLaikas.Value.TimeOfDay;
                }

                MiegoIrasas irasas = new MiegoIrasas
                {
                    NaudotojoId = naudotojoId,
                    Data = dtpData.Value.Date,
                    UzmigimoLaikas = dtpUzmigimoLaikas.Value.TimeOfDay,
                    PrabudimoLaikas = dtpPrabudimoLaikas.Value.TimeOfDay,
                    MiegoTrukmeMin = miegoTrukmeMin,
                    NaktiniuPrabudimuSk = Convert.ToInt32(numPrabudimai.Value),
                    UzmigimoTrukmeMin = Convert.ToInt32(numUzmigimoTrukme.Value),
                    MiegoKokybesId = pasirinktaKokybe.Id
                };

                decimal darboValandos = KonvertuotiTrukmeIValandas(numDarboValandosVal, numDarboValandosMin);
                int ekranoLaikasMin = KonvertuotiTrukmeIMinutes(numEkranoLaikasVal, numEkranoLaikasMin);
                int ekranaiPriesMiegaMin = KonvertuotiTrukmeIMinutes(numEkranoPriesMiegaVal, numEkranoPriesMiegaMin);
                int fizinisAktyvumasMin = KonvertuotiTrukmeIMinutes(numFizinisAktyvumasVal, numFizinisAktyvumasMin);
                int laukePraleistaMin = KonvertuotiTrukmeIMinutes(numLaukePraleistaVal, numLaukePraleistaMin);
                int dienosMiegasMin = KonvertuotiTrukmeIMinutes(numDienosMiegasVal, numDienosMiegasMin);

                miegoRepository.PridetiPilnaDienosIrasa(
                    irasas,

                    pasirinktasDienosTipas.Id,
                    darboValandos,
                    ekranoLaikasMin,
                    ekranaiPriesMiegaMin,
                    fizinisAktyvumasMin,
                    laukePraleistaMin,
                    dienosMiegasMin,

                    dtpPaskutinioValgioLaikas.Value.TimeOfDay,
                    chkSunkusMaistasVakare.Checked,
                    Convert.ToInt32(numKofeinas.Value),
                    paskutinioKofeinoLaikas,
                    Convert.ToInt32(numAlkoholis.Value),
                    numVanduo.Value,

                    Convert.ToInt32(numStresas.Value),
                    Convert.ToInt32(numNerimas.Value),
                    Convert.ToInt32(numNuotaika.Value),
                    Convert.ToInt32(numEmocinisNuovargis.Value),

                    Convert.ToInt32(numSirdiesRitmas.Value),
                    chkLigaSimptomai.Checked,
                    chkRukymoStatusas.Checked,
                    chkVartotiVaistai.Checked,
                    Convert.ToInt32(numSkausmoLygis.Value),
                    Convert.ToInt32(numNuovargioLygis.Value),

                    numTemperatura.Value,
                    Convert.ToInt32(numTriuksmas.Value),
                    Convert.ToInt32(numSviesa.Value),
                    Convert.ToInt32(numOroDregme.Value),
                    chkKambarioVedinimas.Checked,
                    Convert.ToInt32(numLovosPatogumas.Value),

                    pageidaujamaTrukmeMin,
                    minimaliTrukmeMin,
                    maksimaliTrukmeMin
                );

                MessageBox.Show("Įrašas sėkmingai išsaugotas.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblKlaida.Text = "Nepavyko išsaugoti įrašo.";
                MessageBox.Show(ex.Message);
            }
        }

        private class Pasirinkimas
        {
            public int Id { get; set; }
            public string Pavadinimas { get; set; }

            public Pasirinkimas(int id, string pavadinimas)
            {
                Id = id;
                Pavadinimas = pavadinimas;
            }

            public override string ToString()
            {
                return Pavadinimas;
            }
        }
    }
}
