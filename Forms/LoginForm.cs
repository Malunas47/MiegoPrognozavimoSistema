using System;
using System.Windows.Forms;
using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Services;

namespace MiegoPrognozavimoSistema.Forms
{
    public partial class LoginForm : Form
    {
        private readonly PrisijungimoService prisijungimoService;

        public LoginForm()
        {
            InitializeComponent();
            prisijungimoService = new PrisijungimoService();
            lblKlaida.Text = "";
        }

        private void btnPrisijungti_Click(object sender, EventArgs e)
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
                Naudotojas? naudotojas = prisijungimoService.Prisijungti(vardas, pavarde);

                if (naudotojas == null)
                {
                    lblKlaida.Text = "Toks naudotojas nerastas.";
                    return;
                }

                MainForm mainForm = new MainForm(naudotojas);
                mainForm.Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                lblKlaida.Text = "Nepavyko prisijungti prie duomenų bazės.";
                MessageBox.Show(ex.Message);
            }
        }

        private void linkRegistracija_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegistracijaForm registracijaForm = new RegistracijaForm();
            registracijaForm.ShowDialog();
        }
    }
}
