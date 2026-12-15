using System;
using System.Windows.Forms;
using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Repositories;

namespace MiegoPrognozavimoSistema.Forms
{
    public partial class RegistracijaForm : Form
    {
        private readonly NaudotojasRepository naudotojasRepository;

        public RegistracijaForm()
        {
            InitializeComponent();
            naudotojasRepository = new NaudotojasRepository();

            lblKlaida.Text = "";
            cmbLytis.SelectedIndex = 0;
            cmbDarboRezimas.SelectedIndex = 0;
        }

        private void btnRegistruotis_Click(object sender, EventArgs e)
        {
            lblKlaida.Text = "";

            string vardas = txtVardas.Text.Trim();
            string pavarde = txtPavarde.Text.Trim();

            if (vardas == "" || pavarde == "")
            {
                lblKlaida.Text = "Įveskite vardą ir pavardę.";
                return;
            }

            try
            {
                bool egzistuoja = naudotojasRepository.ArNaudotojasEgzistuoja(vardas, pavarde);

                if (egzistuoja)
                {
                    lblKlaida.Text = "Toks naudotojas jau egzistuoja.";
                    return;
                }

                Naudotojas naujasNaudotojas = new Naudotojas
                {
                    Vardas = vardas,
                    Pavarde = pavarde,
                    Lytis = cmbLytis.Text,
                    GimimoData = dtpGimimoData.Value.Date,
                    UgisCm = Convert.ToInt32(numUgis.Value),
                    SvorisKg = numSvoris.Value,
                    DarboRezimasId = GautiDarboRezimoId()
                };

                naudotojasRepository.PridetiNaudotoja(naujasNaudotojas);

                MessageBox.Show("Registracija sėkminga. Dabar galite prisijungti.");
                Close();
            }
            catch (Exception ex)
            {
                lblKlaida.Text = "Registracija nepavyko.";
                MessageBox.Show(ex.Message);
            }
        }

        private int GautiDarboRezimoId()
        {
            if (cmbDarboRezimas.Text == "Dieninis")
                return 1;

            if (cmbDarboRezimas.Text == "Pamaininis")
                return 2;

            if (cmbDarboRezimas.Text == "Naktinis")
                return 3;

            if (cmbDarboRezimas.Text == "Lankstus")
                return 4;

            return 5;
        }
    }
}
