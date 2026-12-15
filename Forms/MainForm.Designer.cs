namespace MiegoPrognozavimoSistema.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelMenu;
        private Label lblNaudotojas;
        private Button btnNaujasIrasas;
        private Button btnManoMiegoIrasai;
        private Panel panelDatos;
        private Label lblDatosPavadinimas;
        private ListBox listBoxDatos;
        private Label lblInfo;
        private TabControl tabControlDetales;
        private TabPage tabSantrauka;
        private TabPage tabMiegas;
        private TabPage tabDiena;
        private TabPage tabMityba;
        private TabPage tabStresasSveikata;
        private TabPage tabAplinkaTikslas;
        private TabPage tabPrognoze;
        private TabPage tabRekomendacija;

        private Label lblSantraukaData;
        private Label lblSantraukaFaktiskai;
        private Label lblSantraukaPrognoze;
        private Label lblSantraukaPaklaida;
        private TextBox txtSantraukaRekomendacija;

        private Label lblMiegasUzmigimo;
        private Label lblMiegasPrabudimo;
        private Label lblMiegasTrukme;
        private Label lblMiegasPrabudimai;
        private Label lblMiegasUzmigimoTrukme;
        private Label lblMiegasKokybe;

        private Label lblDienaTipas;
        private Label lblDienaDarbas;
        private Label lblDienaEkranai;
        private Label lblDienaEkranaiPriesMiega;
        private Label lblDienaFizinisAktyvumas;
        private Label lblDienaLauke;
        private Label lblDienaDienosMiegas;

        private Label lblMitybaValgioLaikas;
        private Label lblMitybaSunkusMaistas;
        private Label lblMitybaKofeinas;
        private Label lblMitybaKofeinoLaikas;
        private Label lblMitybaAlkoholis;
        private Label lblMitybaVanduo;

        private Label lblStresasLygis;
        private Label lblStresasNerimas;
        private Label lblStresasNuotaika;
        private Label lblStresasEmocinisNuovargis;
        private Label lblSveikataSirdiesRitmas;
        private Label lblSveikataLiga;
        private Label lblSveikataRuko;
        private Label lblSveikataVaistai;
        private Label lblSveikataSkausmas;
        private Label lblSveikataNuovargis;

        private Label lblAplinkaTemperatura;
        private Label lblAplinkaTriuksmas;
        private Label lblAplinkaSviesa;
        private Label lblAplinkaDregme;
        private Label lblAplinkaVedinimas;
        private Label lblAplinkaLova;
        private Label lblTikslasPageidaujama;
        private Label lblTikslasMinimali;
        private Label lblTikslasMaksimali;

        private Label lblPrognozePrognozuojama;
        private Label lblPrognozeFaktine;
        private Label lblPrognozePaklaida;
        private Label lblPrognozeSukurimoLaikas;

        private Label lblRekomendacijaTipas;
        private Label lblRekomendacijaData;
        private TextBox txtRekomendacijaTekstas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelMenu = new Panel();
            lblNaudotojas = new Label();
            btnNaujasIrasas = new Button();
            btnManoMiegoIrasai = new Button();
            panelDatos = new Panel();
            lblDatosPavadinimas = new Label();
            listBoxDatos = new ListBox();
            lblInfo = new Label();
            tabControlDetales = new TabControl();
            tabSantrauka = new TabPage();
            tabMiegas = new TabPage();
            tabDiena = new TabPage();
            tabMityba = new TabPage();
            tabStresasSveikata = new TabPage();
            tabAplinkaTikslas = new TabPage();
            tabPrognoze = new TabPage();
            tabRekomendacija = new TabPage();
            lblSantraukaData = new Label();
            lblSantraukaFaktiskai = new Label();
            lblSantraukaPrognoze = new Label();
            lblSantraukaPaklaida = new Label();
            txtSantraukaRekomendacija = new TextBox();
            lblMiegasUzmigimo = new Label();
            lblMiegasPrabudimo = new Label();
            lblMiegasTrukme = new Label();
            lblMiegasPrabudimai = new Label();
            lblMiegasUzmigimoTrukme = new Label();
            lblMiegasKokybe = new Label();
            lblDienaTipas = new Label();
            lblDienaDarbas = new Label();
            lblDienaEkranai = new Label();
            lblDienaEkranaiPriesMiega = new Label();
            lblDienaFizinisAktyvumas = new Label();
            lblDienaLauke = new Label();
            lblDienaDienosMiegas = new Label();
            lblMitybaValgioLaikas = new Label();
            lblMitybaSunkusMaistas = new Label();
            lblMitybaKofeinas = new Label();
            lblMitybaKofeinoLaikas = new Label();
            lblMitybaAlkoholis = new Label();
            lblMitybaVanduo = new Label();
            lblStresasLygis = new Label();
            lblStresasNerimas = new Label();
            lblStresasNuotaika = new Label();
            lblStresasEmocinisNuovargis = new Label();
            lblSveikataSirdiesRitmas = new Label();
            lblSveikataLiga = new Label();
            lblSveikataRuko = new Label();
            lblSveikataVaistai = new Label();
            lblSveikataSkausmas = new Label();
            lblSveikataNuovargis = new Label();
            lblAplinkaTemperatura = new Label();
            lblAplinkaTriuksmas = new Label();
            lblAplinkaSviesa = new Label();
            lblAplinkaDregme = new Label();
            lblAplinkaVedinimas = new Label();
            lblAplinkaLova = new Label();
            lblTikslasPageidaujama = new Label();
            lblTikslasMinimali = new Label();
            lblTikslasMaksimali = new Label();
            lblPrognozePrognozuojama = new Label();
            lblPrognozeFaktine = new Label();
            lblPrognozePaklaida = new Label();
            lblPrognozeSukurimoLaikas = new Label();
            lblRekomendacijaTipas = new Label();
            lblRekomendacijaData = new Label();
            txtRekomendacijaTekstas = new TextBox();
            panelMenu.SuspendLayout();
            panelDatos.SuspendLayout();
            tabControlDetales.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(0, 145, 234);
            panelMenu.Controls.Add(lblNaudotojas);
            panelMenu.Controls.Add(btnNaujasIrasas);
            panelMenu.Controls.Add(btnManoMiegoIrasai);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(190, 680);
            panelMenu.TabIndex = 0;
            // 
            // lblNaudotojas
            // 
            lblNaudotojas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNaudotojas.ForeColor = Color.White;
            lblNaudotojas.Location = new Point(15, 30);
            lblNaudotojas.Name = "lblNaudotojas";
            lblNaudotojas.Size = new Size(160, 55);
            lblNaudotojas.TabIndex = 0;
            lblNaudotojas.Text = "Vardas Pavardė";
            // 
            // btnNaujasIrasas
            // 
            btnNaujasIrasas.BackColor = Color.FromArgb(0, 150, 245);
            btnNaujasIrasas.FlatAppearance.BorderSize = 0;
            btnNaujasIrasas.FlatStyle = FlatStyle.Flat;
            btnNaujasIrasas.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNaujasIrasas.ForeColor = Color.White;
            btnNaujasIrasas.Location = new Point(0, 110);
            btnNaujasIrasas.Name = "btnNaujasIrasas";
            btnNaujasIrasas.Size = new Size(190, 55);
            btnNaujasIrasas.TabIndex = 1;
            btnNaujasIrasas.Text = "+ Naujas įrašas";
            btnNaujasIrasas.UseVisualStyleBackColor = false;
            btnNaujasIrasas.Click += btnNaujasIrasas_Click;
            // 
            // btnManoMiegoIrasai
            // 
            btnManoMiegoIrasai.BackColor = Color.FromArgb(0, 150, 245);
            btnManoMiegoIrasai.FlatAppearance.BorderSize = 0;
            btnManoMiegoIrasai.FlatStyle = FlatStyle.Flat;
            btnManoMiegoIrasai.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnManoMiegoIrasai.ForeColor = Color.White;
            btnManoMiegoIrasai.Location = new Point(0, 165);
            btnManoMiegoIrasai.Name = "btnManoMiegoIrasai";
            btnManoMiegoIrasai.Size = new Size(190, 55);
            btnManoMiegoIrasai.TabIndex = 2;
            btnManoMiegoIrasai.Text = "Mano įrašai";
            btnManoMiegoIrasai.UseVisualStyleBackColor = false;
            btnManoMiegoIrasai.Click += btnManoMiegoIrasai_Click;
            // 
            // panelDatos
            // 
            panelDatos.BackColor = Color.FromArgb(230, 230, 230);
            panelDatos.Controls.Add(lblDatosPavadinimas);
            panelDatos.Controls.Add(listBoxDatos);
            panelDatos.Location = new Point(220, 90);
            panelDatos.Name = "panelDatos";
            panelDatos.Size = new Size(230, 540);
            panelDatos.TabIndex = 2;
            // 
            // lblDatosPavadinimas
            // 
            lblDatosPavadinimas.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDatosPavadinimas.Location = new Point(15, 15);
            lblDatosPavadinimas.Name = "lblDatosPavadinimas";
            lblDatosPavadinimas.Size = new Size(200, 35);
            lblDatosPavadinimas.TabIndex = 0;
            lblDatosPavadinimas.Text = "Data";
            lblDatosPavadinimas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // listBoxDatos
            // 
            listBoxDatos.BorderStyle = BorderStyle.None;
            listBoxDatos.Font = new Font("Segoe UI", 12F);
            listBoxDatos.ItemHeight = 21;
            listBoxDatos.Location = new Point(0, 60);
            listBoxDatos.Name = "listBoxDatos";
            listBoxDatos.Size = new Size(230, 441);
            listBoxDatos.TabIndex = 1;
            listBoxDatos.SelectedIndexChanged += listBoxDatos_SelectedIndexChanged;
            // 
            // lblInfo
            // 
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.ForeColor = Color.DimGray;
            lblInfo.Location = new Point(220, 640);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(1000, 25);
            lblInfo.TabIndex = 1;
            // 
            // tabControlDetales
            // 
            tabControlDetales.Controls.Add(tabSantrauka);
            tabControlDetales.Controls.Add(tabMiegas);
            tabControlDetales.Controls.Add(tabDiena);
            tabControlDetales.Controls.Add(tabMityba);
            tabControlDetales.Controls.Add(tabStresasSveikata);
            tabControlDetales.Controls.Add(tabAplinkaTikslas);
            tabControlDetales.Controls.Add(tabPrognoze);
            tabControlDetales.Controls.Add(tabRekomendacija);
            tabControlDetales.Font = new Font("Segoe UI", 11F);
            tabControlDetales.Location = new Point(485, 90);
            tabControlDetales.Name = "tabControlDetales";
            tabControlDetales.SelectedIndex = 0;
            tabControlDetales.Size = new Size(760, 540);
            tabControlDetales.TabIndex = 0;
            // 
            // tabSantrauka
            // 
            tabSantrauka.Location = new Point(4, 29);
            tabSantrauka.Name = "tabSantrauka";
            tabSantrauka.Size = new Size(752, 507);
            tabSantrauka.TabIndex = 0;
            tabSantrauka.Text = "Santrauka";
            // 
            // tabMiegas
            // 
            tabMiegas.Location = new Point(4, 29);
            tabMiegas.Name = "tabMiegas";
            tabMiegas.Size = new Size(752, 507);
            tabMiegas.TabIndex = 1;
            tabMiegas.Text = "Miegas";
            // 
            // tabDiena
            // 
            tabDiena.Location = new Point(4, 29);
            tabDiena.Name = "tabDiena";
            tabDiena.Size = new Size(752, 507);
            tabDiena.TabIndex = 2;
            tabDiena.Text = "Diena";
            // 
            // tabMityba
            // 
            tabMityba.Location = new Point(4, 29);
            tabMityba.Name = "tabMityba";
            tabMityba.Size = new Size(752, 507);
            tabMityba.TabIndex = 3;
            tabMityba.Text = "Mityba";
            // 
            // tabStresasSveikata
            // 
            tabStresasSveikata.Location = new Point(4, 29);
            tabStresasSveikata.Name = "tabStresasSveikata";
            tabStresasSveikata.Size = new Size(752, 507);
            tabStresasSveikata.TabIndex = 4;
            tabStresasSveikata.Text = "Stresas ir sveikata";
            // 
            // tabAplinkaTikslas
            // 
            tabAplinkaTikslas.Location = new Point(4, 29);
            tabAplinkaTikslas.Name = "tabAplinkaTikslas";
            tabAplinkaTikslas.Size = new Size(752, 507);
            tabAplinkaTikslas.TabIndex = 5;
            tabAplinkaTikslas.Text = "Aplinka ir tikslas";
            // 
            // tabPrognoze
            // 
            tabPrognoze.Location = new Point(4, 29);
            tabPrognoze.Name = "tabPrognoze";
            tabPrognoze.Size = new Size(752, 507);
            tabPrognoze.TabIndex = 6;
            tabPrognoze.Text = "Prognozė";
            // 
            // tabRekomendacija
            // 
            tabRekomendacija.Location = new Point(4, 29);
            tabRekomendacija.Name = "tabRekomendacija";
            tabRekomendacija.Size = new Size(752, 507);
            tabRekomendacija.TabIndex = 7;
            tabRekomendacija.Text = "Rekomendacija";
            // 
            // lblSantraukaData
            // 
            lblSantraukaData.Location = new Point(0, 0);
            lblSantraukaData.Name = "lblSantraukaData";
            lblSantraukaData.Size = new Size(100, 23);
            lblSantraukaData.TabIndex = 0;
            // 
            // lblSantraukaFaktiskai
            // 
            lblSantraukaFaktiskai.Location = new Point(0, 0);
            lblSantraukaFaktiskai.Name = "lblSantraukaFaktiskai";
            lblSantraukaFaktiskai.Size = new Size(100, 23);
            lblSantraukaFaktiskai.TabIndex = 0;
            // 
            // lblSantraukaPrognoze
            // 
            lblSantraukaPrognoze.Location = new Point(0, 0);
            lblSantraukaPrognoze.Name = "lblSantraukaPrognoze";
            lblSantraukaPrognoze.Size = new Size(100, 23);
            lblSantraukaPrognoze.TabIndex = 0;
            // 
            // lblSantraukaPaklaida
            // 
            lblSantraukaPaklaida.Location = new Point(0, 0);
            lblSantraukaPaklaida.Name = "lblSantraukaPaklaida";
            lblSantraukaPaklaida.Size = new Size(100, 23);
            lblSantraukaPaklaida.TabIndex = 0;
            // 
            // txtSantraukaRekomendacija
            // 
            txtSantraukaRekomendacija.Location = new Point(0, 0);
            txtSantraukaRekomendacija.Name = "txtSantraukaRekomendacija";
            txtSantraukaRekomendacija.Size = new Size(100, 23);
            txtSantraukaRekomendacija.TabIndex = 0;
            // 
            // lblMiegasUzmigimo
            // 
            lblMiegasUzmigimo.Location = new Point(0, 0);
            lblMiegasUzmigimo.Name = "lblMiegasUzmigimo";
            lblMiegasUzmigimo.Size = new Size(100, 23);
            lblMiegasUzmigimo.TabIndex = 0;
            // 
            // lblMiegasPrabudimo
            // 
            lblMiegasPrabudimo.Location = new Point(0, 0);
            lblMiegasPrabudimo.Name = "lblMiegasPrabudimo";
            lblMiegasPrabudimo.Size = new Size(100, 23);
            lblMiegasPrabudimo.TabIndex = 0;
            // 
            // lblMiegasTrukme
            // 
            lblMiegasTrukme.Location = new Point(0, 0);
            lblMiegasTrukme.Name = "lblMiegasTrukme";
            lblMiegasTrukme.Size = new Size(100, 23);
            lblMiegasTrukme.TabIndex = 0;
            // 
            // lblMiegasPrabudimai
            // 
            lblMiegasPrabudimai.Location = new Point(0, 0);
            lblMiegasPrabudimai.Name = "lblMiegasPrabudimai";
            lblMiegasPrabudimai.Size = new Size(100, 23);
            lblMiegasPrabudimai.TabIndex = 0;
            // 
            // lblMiegasUzmigimoTrukme
            // 
            lblMiegasUzmigimoTrukme.Location = new Point(0, 0);
            lblMiegasUzmigimoTrukme.Name = "lblMiegasUzmigimoTrukme";
            lblMiegasUzmigimoTrukme.Size = new Size(100, 23);
            lblMiegasUzmigimoTrukme.TabIndex = 0;
            // 
            // lblMiegasKokybe
            // 
            lblMiegasKokybe.Location = new Point(0, 0);
            lblMiegasKokybe.Name = "lblMiegasKokybe";
            lblMiegasKokybe.Size = new Size(100, 23);
            lblMiegasKokybe.TabIndex = 0;
            // 
            // lblDienaTipas
            // 
            lblDienaTipas.Location = new Point(0, 0);
            lblDienaTipas.Name = "lblDienaTipas";
            lblDienaTipas.Size = new Size(100, 23);
            lblDienaTipas.TabIndex = 0;
            // 
            // lblDienaDarbas
            // 
            lblDienaDarbas.Location = new Point(0, 0);
            lblDienaDarbas.Name = "lblDienaDarbas";
            lblDienaDarbas.Size = new Size(100, 23);
            lblDienaDarbas.TabIndex = 0;
            // 
            // lblDienaEkranai
            // 
            lblDienaEkranai.Location = new Point(0, 0);
            lblDienaEkranai.Name = "lblDienaEkranai";
            lblDienaEkranai.Size = new Size(100, 23);
            lblDienaEkranai.TabIndex = 0;
            // 
            // lblDienaEkranaiPriesMiega
            // 
            lblDienaEkranaiPriesMiega.Location = new Point(0, 0);
            lblDienaEkranaiPriesMiega.Name = "lblDienaEkranaiPriesMiega";
            lblDienaEkranaiPriesMiega.Size = new Size(100, 23);
            lblDienaEkranaiPriesMiega.TabIndex = 0;
            // 
            // lblDienaFizinisAktyvumas
            // 
            lblDienaFizinisAktyvumas.Location = new Point(0, 0);
            lblDienaFizinisAktyvumas.Name = "lblDienaFizinisAktyvumas";
            lblDienaFizinisAktyvumas.Size = new Size(100, 23);
            lblDienaFizinisAktyvumas.TabIndex = 0;
            // 
            // lblDienaLauke
            // 
            lblDienaLauke.Location = new Point(0, 0);
            lblDienaLauke.Name = "lblDienaLauke";
            lblDienaLauke.Size = new Size(100, 23);
            lblDienaLauke.TabIndex = 0;
            // 
            // lblDienaDienosMiegas
            // 
            lblDienaDienosMiegas.Location = new Point(0, 0);
            lblDienaDienosMiegas.Name = "lblDienaDienosMiegas";
            lblDienaDienosMiegas.Size = new Size(100, 23);
            lblDienaDienosMiegas.TabIndex = 0;
            // 
            // lblMitybaValgioLaikas
            // 
            lblMitybaValgioLaikas.Location = new Point(0, 0);
            lblMitybaValgioLaikas.Name = "lblMitybaValgioLaikas";
            lblMitybaValgioLaikas.Size = new Size(100, 23);
            lblMitybaValgioLaikas.TabIndex = 0;
            // 
            // lblMitybaSunkusMaistas
            // 
            lblMitybaSunkusMaistas.Location = new Point(0, 0);
            lblMitybaSunkusMaistas.Name = "lblMitybaSunkusMaistas";
            lblMitybaSunkusMaistas.Size = new Size(100, 23);
            lblMitybaSunkusMaistas.TabIndex = 0;
            // 
            // lblMitybaKofeinas
            // 
            lblMitybaKofeinas.Location = new Point(0, 0);
            lblMitybaKofeinas.Name = "lblMitybaKofeinas";
            lblMitybaKofeinas.Size = new Size(100, 23);
            lblMitybaKofeinas.TabIndex = 0;
            // 
            // lblMitybaKofeinoLaikas
            // 
            lblMitybaKofeinoLaikas.Location = new Point(0, 0);
            lblMitybaKofeinoLaikas.Name = "lblMitybaKofeinoLaikas";
            lblMitybaKofeinoLaikas.Size = new Size(100, 23);
            lblMitybaKofeinoLaikas.TabIndex = 0;
            // 
            // lblMitybaAlkoholis
            // 
            lblMitybaAlkoholis.Location = new Point(0, 0);
            lblMitybaAlkoholis.Name = "lblMitybaAlkoholis";
            lblMitybaAlkoholis.Size = new Size(100, 23);
            lblMitybaAlkoholis.TabIndex = 0;
            // 
            // lblMitybaVanduo
            // 
            lblMitybaVanduo.Location = new Point(0, 0);
            lblMitybaVanduo.Name = "lblMitybaVanduo";
            lblMitybaVanduo.Size = new Size(100, 23);
            lblMitybaVanduo.TabIndex = 0;
            // 
            // lblStresasLygis
            // 
            lblStresasLygis.Location = new Point(0, 0);
            lblStresasLygis.Name = "lblStresasLygis";
            lblStresasLygis.Size = new Size(100, 23);
            lblStresasLygis.TabIndex = 0;
            // 
            // lblStresasNerimas
            // 
            lblStresasNerimas.Location = new Point(0, 0);
            lblStresasNerimas.Name = "lblStresasNerimas";
            lblStresasNerimas.Size = new Size(100, 23);
            lblStresasNerimas.TabIndex = 0;
            // 
            // lblStresasNuotaika
            // 
            lblStresasNuotaika.Location = new Point(0, 0);
            lblStresasNuotaika.Name = "lblStresasNuotaika";
            lblStresasNuotaika.Size = new Size(100, 23);
            lblStresasNuotaika.TabIndex = 0;
            // 
            // lblStresasEmocinisNuovargis
            // 
            lblStresasEmocinisNuovargis.Location = new Point(0, 0);
            lblStresasEmocinisNuovargis.Name = "lblStresasEmocinisNuovargis";
            lblStresasEmocinisNuovargis.Size = new Size(100, 23);
            lblStresasEmocinisNuovargis.TabIndex = 0;
            // 
            // lblSveikataSirdiesRitmas
            // 
            lblSveikataSirdiesRitmas.Location = new Point(0, 0);
            lblSveikataSirdiesRitmas.Name = "lblSveikataSirdiesRitmas";
            lblSveikataSirdiesRitmas.Size = new Size(100, 23);
            lblSveikataSirdiesRitmas.TabIndex = 0;
            // 
            // lblSveikataLiga
            // 
            lblSveikataLiga.Location = new Point(0, 0);
            lblSveikataLiga.Name = "lblSveikataLiga";
            lblSveikataLiga.Size = new Size(100, 23);
            lblSveikataLiga.TabIndex = 0;
            // 
            // lblSveikataRuko
            // 
            lblSveikataRuko.Location = new Point(0, 0);
            lblSveikataRuko.Name = "lblSveikataRuko";
            lblSveikataRuko.Size = new Size(100, 23);
            lblSveikataRuko.TabIndex = 0;
            // 
            // lblSveikataVaistai
            // 
            lblSveikataVaistai.Location = new Point(0, 0);
            lblSveikataVaistai.Name = "lblSveikataVaistai";
            lblSveikataVaistai.Size = new Size(100, 23);
            lblSveikataVaistai.TabIndex = 0;
            // 
            // lblSveikataSkausmas
            // 
            lblSveikataSkausmas.Location = new Point(0, 0);
            lblSveikataSkausmas.Name = "lblSveikataSkausmas";
            lblSveikataSkausmas.Size = new Size(100, 23);
            lblSveikataSkausmas.TabIndex = 0;
            // 
            // lblSveikataNuovargis
            // 
            lblSveikataNuovargis.Location = new Point(0, 0);
            lblSveikataNuovargis.Name = "lblSveikataNuovargis";
            lblSveikataNuovargis.Size = new Size(100, 23);
            lblSveikataNuovargis.TabIndex = 0;
            // 
            // lblAplinkaTemperatura
            // 
            lblAplinkaTemperatura.Location = new Point(0, 0);
            lblAplinkaTemperatura.Name = "lblAplinkaTemperatura";
            lblAplinkaTemperatura.Size = new Size(100, 23);
            lblAplinkaTemperatura.TabIndex = 0;
            // 
            // lblAplinkaTriuksmas
            // 
            lblAplinkaTriuksmas.Location = new Point(0, 0);
            lblAplinkaTriuksmas.Name = "lblAplinkaTriuksmas";
            lblAplinkaTriuksmas.Size = new Size(100, 23);
            lblAplinkaTriuksmas.TabIndex = 0;
            // 
            // lblAplinkaSviesa
            // 
            lblAplinkaSviesa.Location = new Point(0, 0);
            lblAplinkaSviesa.Name = "lblAplinkaSviesa";
            lblAplinkaSviesa.Size = new Size(100, 23);
            lblAplinkaSviesa.TabIndex = 0;
            // 
            // lblAplinkaDregme
            // 
            lblAplinkaDregme.Location = new Point(0, 0);
            lblAplinkaDregme.Name = "lblAplinkaDregme";
            lblAplinkaDregme.Size = new Size(100, 23);
            lblAplinkaDregme.TabIndex = 0;
            // 
            // lblAplinkaVedinimas
            // 
            lblAplinkaVedinimas.Location = new Point(0, 0);
            lblAplinkaVedinimas.Name = "lblAplinkaVedinimas";
            lblAplinkaVedinimas.Size = new Size(100, 23);
            lblAplinkaVedinimas.TabIndex = 0;
            // 
            // lblAplinkaLova
            // 
            lblAplinkaLova.Location = new Point(0, 0);
            lblAplinkaLova.Name = "lblAplinkaLova";
            lblAplinkaLova.Size = new Size(100, 23);
            lblAplinkaLova.TabIndex = 0;
            // 
            // lblTikslasPageidaujama
            // 
            lblTikslasPageidaujama.Location = new Point(0, 0);
            lblTikslasPageidaujama.Name = "lblTikslasPageidaujama";
            lblTikslasPageidaujama.Size = new Size(100, 23);
            lblTikslasPageidaujama.TabIndex = 0;
            // 
            // lblTikslasMinimali
            // 
            lblTikslasMinimali.Location = new Point(0, 0);
            lblTikslasMinimali.Name = "lblTikslasMinimali";
            lblTikslasMinimali.Size = new Size(100, 23);
            lblTikslasMinimali.TabIndex = 0;
            // 
            // lblTikslasMaksimali
            // 
            lblTikslasMaksimali.Location = new Point(0, 0);
            lblTikslasMaksimali.Name = "lblTikslasMaksimali";
            lblTikslasMaksimali.Size = new Size(100, 23);
            lblTikslasMaksimali.TabIndex = 0;
            // 
            // lblPrognozePrognozuojama
            // 
            lblPrognozePrognozuojama.Location = new Point(0, 0);
            lblPrognozePrognozuojama.Name = "lblPrognozePrognozuojama";
            lblPrognozePrognozuojama.Size = new Size(100, 23);
            lblPrognozePrognozuojama.TabIndex = 0;
            // 
            // lblPrognozeFaktine
            // 
            lblPrognozeFaktine.Location = new Point(0, 0);
            lblPrognozeFaktine.Name = "lblPrognozeFaktine";
            lblPrognozeFaktine.Size = new Size(100, 23);
            lblPrognozeFaktine.TabIndex = 0;
            // 
            // lblPrognozePaklaida
            // 
            lblPrognozePaklaida.Location = new Point(0, 0);
            lblPrognozePaklaida.Name = "lblPrognozePaklaida";
            lblPrognozePaklaida.Size = new Size(100, 23);
            lblPrognozePaklaida.TabIndex = 0;
            // 
            // lblPrognozeSukurimoLaikas
            // 
            lblPrognozeSukurimoLaikas.Location = new Point(0, 0);
            lblPrognozeSukurimoLaikas.Name = "lblPrognozeSukurimoLaikas";
            lblPrognozeSukurimoLaikas.Size = new Size(100, 23);
            lblPrognozeSukurimoLaikas.TabIndex = 0;
            // 
            // lblRekomendacijaTipas
            // 
            lblRekomendacijaTipas.Location = new Point(0, 0);
            lblRekomendacijaTipas.Name = "lblRekomendacijaTipas";
            lblRekomendacijaTipas.Size = new Size(100, 23);
            lblRekomendacijaTipas.TabIndex = 0;
            // 
            // lblRekomendacijaData
            // 
            lblRekomendacijaData.Location = new Point(0, 0);
            lblRekomendacijaData.Name = "lblRekomendacijaData";
            lblRekomendacijaData.Size = new Size(100, 23);
            lblRekomendacijaData.TabIndex = 0;
            // 
            // txtRekomendacijaTekstas
            // 
            txtRekomendacijaTekstas.Location = new Point(0, 0);
            txtRekomendacijaTekstas.Name = "txtRekomendacijaTekstas";
            txtRekomendacijaTekstas.Size = new Size(100, 23);
            txtRekomendacijaTekstas.TabIndex = 0;
            // 
            SukurtiSantraukaTab();
            SukurtiMiegasTab();
            SukurtiDienaTab();
            SukurtiMitybaTab();
            SukurtiStresasSveikataTab();
            SukurtiAplinkaTikslasTab();
            SukurtiPrognozeTab();
            SukurtiRekomendacijaTab();

            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(1280, 680);
            Controls.Add(tabControlDetales);
            Controls.Add(lblInfo);
            Controls.Add(panelDatos);
            Controls.Add(panelMenu);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Miego trukmės prognozavimo sistema";
            panelMenu.ResumeLayout(false);
            panelDatos.ResumeLayout(false);
            tabControlDetales.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void SukurtiSantraukaTab()
        {
            AddTitle(tabSantrauka, "Pasirinktos dienos santrauka", 25, 25);
            AddPairFixed(tabSantrauka, "Data:", lblSantraukaData, 35, 80, 80, 120, 200);
            AddCard(tabSantrauka, "Faktiškai miegota", lblSantraukaFaktiskai, 35, 130);
            AddCard(tabSantrauka, "Prognozuota miego trukmė", lblSantraukaPrognoze, 270, 130);
            AddCard(tabSantrauka, "Paklaida", lblSantraukaPaklaida, 505, 130);
            AddStaticLabel(tabSantrauka, "Pagrindinė rekomendacija:", 35, 285, true);
            ConfigureTextBox(txtSantraukaRekomendacija, 35, 320, 680, 130);
            tabSantrauka.Controls.Add(txtSantraukaRekomendacija);
        }

        private void SukurtiMiegasTab()
        {
            AddTitle(tabMiegas, "Miego duomenys", 25, 25);
            AddPair(tabMiegas, "Užmigimo laikas:", lblMiegasUzmigimo, 35, 80);
            AddPair(tabMiegas, "Prabudimo laikas:", lblMiegasPrabudimo, 35, 120);
            AddPair(tabMiegas, "Miego trukmė:", lblMiegasTrukme, 35, 160);
            AddPair(tabMiegas, "Naktiniai prabudimai:", lblMiegasPrabudimai, 35, 200);
            AddPair(tabMiegas, "Užmigimo trukmė:", lblMiegasUzmigimoTrukme, 35, 240);
            AddPair(tabMiegas, "Miego kokybė:", lblMiegasKokybe, 35, 280);
        }

        private void SukurtiDienaTab()
        {
            AddTitle(tabDiena, "Dienos duomenys", 25, 25);
            AddPair(tabDiena, "Dienos tipas:", lblDienaTipas, 35, 80);
            AddPair(tabDiena, "Darbo / mokymosi laikas:", lblDienaDarbas, 35, 120);
            AddPair(tabDiena, "Bendras ekrano laikas:", lblDienaEkranai, 35, 160);
            AddPair(tabDiena, "Ekranai prieš miegą:", lblDienaEkranaiPriesMiega, 35, 200);
            AddPair(tabDiena, "Fizinis aktyvumas:", lblDienaFizinisAktyvumas, 35, 240);
            AddPair(tabDiena, "Lauke praleista:", lblDienaLauke, 35, 280);
            AddPair(tabDiena, "Dienos miegas:", lblDienaDienosMiegas, 35, 320);
        }

        private void SukurtiMitybaTab()
        {
            AddTitle(tabMityba, "Mitybos duomenys", 25, 25);
            AddPair(tabMityba, "Paskutinio valgio laikas:", lblMitybaValgioLaikas, 35, 80);
            AddPair(tabMityba, "Sunkus / riebus maistas vakare:", lblMitybaSunkusMaistas, 35, 120);
            AddPair(tabMityba, "Kofeino kiekis:", lblMitybaKofeinas, 35, 160);
            AddPair(tabMityba, "Paskutinio kofeino laikas:", lblMitybaKofeinoLaikas, 35, 200);
            AddPair(tabMityba, "Alkoholio kiekis:", lblMitybaAlkoholis, 35, 240);
            AddPair(tabMityba, "Vandens kiekis:", lblMitybaVanduo, 35, 280);
        }

        private void SukurtiStresasSveikataTab()
        {
            AddTitle(tabStresasSveikata, "Streso ir sveikatos duomenys", 25, 25);

            AddSectionTitle(tabStresasSveikata, "Streso duomenys", 35, 70);
            AddPairFixed(tabStresasSveikata, "Streso lygis:", lblStresasLygis, 35, 110, 230, 285, 220);
            AddPairFixed(tabStresasSveikata, "Nerimo lygis:", lblStresasNerimas, 35, 150, 230, 285, 220);
            AddPairFixed(tabStresasSveikata, "Nuotaikos lygis:", lblStresasNuotaika, 35, 190, 230, 285, 220);
            AddPairFixed(tabStresasSveikata, "Emocinis nuovargis:", lblStresasEmocinisNuovargis, 35, 230, 230, 285, 220);

            AddSectionTitle(tabStresasSveikata, "Sveikatos duomenys", 400, 70);
            AddPairFixed(tabStresasSveikata, "Širdies ritmas:", lblSveikataSirdiesRitmas, 400, 110, 170, 585, 140);
            AddPairFixed(tabStresasSveikata, "Ligos simptomai:", lblSveikataLiga, 400, 150, 170, 585, 140);
            AddPairFixed(tabStresasSveikata, "Rūkymo statusas:", lblSveikataRuko, 400, 190, 170, 585, 140);
            AddPairFixed(tabStresasSveikata, "Vartojo vaistus:", lblSveikataVaistai, 400, 230, 170, 585, 140);
            AddPairFixed(tabStresasSveikata, "Skausmo lygis:", lblSveikataSkausmas, 400, 270, 170, 585, 140);
            AddPairFixed(tabStresasSveikata, "Nuovargio lygis:", lblSveikataNuovargis, 400, 310, 170, 585, 140);
        }


        private void SukurtiAplinkaTikslasTab()
        {
            AddTitle(tabAplinkaTikslas, "Aplinka ir miego tikslas", 25, 25);

            AddSectionTitle(tabAplinkaTikslas, "Aplinkos duomenys", 35, 70);
            AddPairFixed(tabAplinkaTikslas, "Temperatūra:", lblAplinkaTemperatura, 35, 110, 220, 280, 190);
            AddPairFixed(tabAplinkaTikslas, "Triukšmo lygis:", lblAplinkaTriuksmas, 35, 150, 220, 280, 190);
            AddPairFixed(tabAplinkaTikslas, "Šviesos lygis:", lblAplinkaSviesa, 35, 190, 220, 280, 190);
            AddPairFixed(tabAplinkaTikslas, "Oro drėgmė:", lblAplinkaDregme, 35, 230, 220, 280, 190);
            AddPairFixed(tabAplinkaTikslas, "Kambarys vėdintas:", lblAplinkaVedinimas, 35, 270, 220, 280, 190);
            AddPairFixed(tabAplinkaTikslas, "Lovos patogumas:", lblAplinkaLova, 35, 310, 220, 280, 190);

            AddSectionTitle(tabAplinkaTikslas, "Miego tikslas", 400, 70);
            AddPairFixed(tabAplinkaTikslas, "Pageidaujama trukmė:", lblTikslasPageidaujama, 400, 110, 190, 610, 130);
            AddPairFixed(tabAplinkaTikslas, "Minimali trukmė:", lblTikslasMinimali, 400, 150, 190, 610, 130);
            AddPairFixed(tabAplinkaTikslas, "Maksimali trukmė:", lblTikslasMaksimali, 400, 190, 190, 610, 130);
        }


        private void SukurtiPrognozeTab()
        {
            AddTitle(tabPrognoze, "Prognozės duomenys", 25, 25);
            AddPair(tabPrognoze, "Prognozuojama miego trukmė:", lblPrognozePrognozuojama, 35, 80);
            AddPair(tabPrognoze, "Faktinė miego trukmė:", lblPrognozeFaktine, 35, 120);
            AddPair(tabPrognoze, "Paklaida:", lblPrognozePaklaida, 35, 160);
            AddPair(tabPrognoze, "Prognozės sukūrimo laikas:", lblPrognozeSukurimoLaikas, 35, 200);
        }

        private void SukurtiRekomendacijaTab()
        {
            AddTitle(tabRekomendacija, "Rekomendacija", 25, 25);
            AddPair(tabRekomendacija, "Rekomendacijos tipas:", lblRekomendacijaTipas, 35, 80);
            AddPair(tabRekomendacija, "Sukūrimo data:", lblRekomendacijaData, 35, 120);
            AddStaticLabel(tabRekomendacija, "Rekomendacijos tekstas:", 35, 170, true);
            ConfigureTextBox(txtRekomendacijaTekstas, 35, 205, 680, 220);
            tabRekomendacija.Controls.Add(txtRekomendacijaTekstas);
        }

        private void AddTitle(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(40, 40, 40);
            label.Location = new Point(x, y);
            label.Size = new Size(650, 35);
            parent.Controls.Add(label);
        }

        private void AddPair(Control parent, string caption, Label valueLabel, int x, int y)
        {
            Label captionLabel = new Label();
            captionLabel.Text = caption;
            captionLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            captionLabel.ForeColor = Color.FromArgb(40, 40, 40);
            captionLabel.Location = new Point(x, y);
            captionLabel.Size = new Size(230, 28);
            captionLabel.TextAlign = ContentAlignment.MiddleLeft;
            parent.Controls.Add(captionLabel);

            int valueX = x + 250;
            int valueWidth = Math.Max(160, parent.Width - valueX - 30);

            valueLabel.Font = new Font("Segoe UI", 11F);
            valueLabel.ForeColor = Color.FromArgb(30, 30, 30);
            valueLabel.Location = new Point(valueX, y);
            valueLabel.Size = new Size(valueWidth, 32);
            valueLabel.TextAlign = ContentAlignment.MiddleLeft;
            valueLabel.Text = "-";
            valueLabel.AutoEllipsis = false;
            parent.Controls.Add(valueLabel);
            valueLabel.BringToFront();
        }


        private void AddPairFixed(Control parent, string caption, Label valueLabel, int captionX, int y, int captionWidth, int valueX, int valueWidth)
        {
            Label captionLabel = new Label();
            captionLabel.Text = caption;
            captionLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            captionLabel.ForeColor = Color.FromArgb(40, 40, 40);
            captionLabel.Location = new Point(captionX, y);
            captionLabel.Size = new Size(captionWidth, 28);
            captionLabel.TextAlign = ContentAlignment.MiddleLeft;
            parent.Controls.Add(captionLabel);
            captionLabel.BringToFront();

            valueLabel.Font = new Font("Segoe UI", 11F);
            valueLabel.ForeColor = Color.FromArgb(30, 30, 30);
            valueLabel.Location = new Point(valueX, y);
            valueLabel.Size = new Size(valueWidth, 32);
            valueLabel.TextAlign = ContentAlignment.MiddleLeft;
            valueLabel.Text = "-";
            valueLabel.AutoEllipsis = false;
            parent.Controls.Add(valueLabel);
            valueLabel.BringToFront();
        }


        private void AddSectionTitle(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(0, 120, 215);
            label.Location = new Point(x, y);
            label.Size = new Size(260, 28);
            parent.Controls.Add(label);
        }

        private void AddStaticLabel(Control parent, string text, int x, int y, bool bold)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 11F, bold ? FontStyle.Bold : FontStyle.Regular);
            label.ForeColor = Color.FromArgb(40, 40, 40);
            label.Location = new Point(x, y);
            label.Size = new Size(260, 28);
            parent.Controls.Add(label);
        }

        private void AddCard(Control parent, string title, Label valueLabel, int x, int y)
        {
            Panel panel = new Panel();
            panel.BackColor = Color.FromArgb(235, 235, 235);
            panel.Location = new Point(x, y);
            panel.Size = new Size(210, 115);

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            titleLabel.ForeColor = Color.DimGray;
            titleLabel.Location = new Point(15, 15);
            titleLabel.Size = new Size(180, 25);

            valueLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            valueLabel.ForeColor = Color.FromArgb(0, 120, 200);
            valueLabel.Location = new Point(15, 55);
            valueLabel.Size = new Size(180, 40);
            valueLabel.Text = "-";

            panel.Controls.Add(titleLabel);
            panel.Controls.Add(valueLabel);
            parent.Controls.Add(panel);
        }

        private void ConfigureTextBox(TextBox textBox, int x, int y, int width, int height)
        {
            textBox.Location = new Point(x, y);
            textBox.Size = new Size(width, height);
            textBox.Multiline = true;
            textBox.ReadOnly = true;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = new Font("Segoe UI", 11F);
            textBox.BackColor = Color.White;
            textBox.ScrollBars = ScrollBars.Vertical;
        }
    }
}
