namespace MiegoPrognozavimoSistema.Forms
{
    partial class NaujasMiegoIrasasForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel leftPanel;
        private Panel contentPanel;
        private Panel bottomPanel;
        private Label lblSideTitle;
        private Label lblSideSubtitle;
        private Label lblPavadinimas;
        private Label lblInfoTekstas;
        private Button btnIssaugoti;
        private Label lblKlaida;

        private TabControl tabControl1;
        private TabPage tabMiegas;
        private TabPage tabDiena;
        private TabPage tabMityba;
        private TabPage tabStresasSveikata;
        private TabPage tabAplinkaTikslas;

        // Miegas
        private DateTimePicker dtpData;
        private DateTimePicker dtpUzmigimoLaikas;
        private DateTimePicker dtpPrabudimoLaikas;
        private NumericUpDown numPrabudimai;
        private NumericUpDown numUzmigimoTrukme;
        private ComboBox cmbMiegoKokybe;

        // Diena
        private ComboBox cmbDienosTipas;
        private NumericUpDown numDarboValandosVal;
        private NumericUpDown numDarboValandosMin;
        private NumericUpDown numEkranoLaikasVal;
        private NumericUpDown numEkranoLaikasMin;
        private NumericUpDown numEkranoPriesMiegaVal;
        private NumericUpDown numEkranoPriesMiegaMin;
        private NumericUpDown numFizinisAktyvumasVal;
        private NumericUpDown numFizinisAktyvumasMin;
        private NumericUpDown numLaukePraleistaVal;
        private NumericUpDown numLaukePraleistaMin;
        private NumericUpDown numDienosMiegasVal;
        private NumericUpDown numDienosMiegasMin;

        // Mityba
        private DateTimePicker dtpPaskutinioValgioLaikas;
        private CheckBox chkSunkusMaistasVakare;
        private NumericUpDown numKofeinas;
        private DateTimePicker dtpPaskutinioKofeinoLaikas;
        private NumericUpDown numAlkoholis;
        private NumericUpDown numVanduo;

        // Stresas ir sveikata
        private NumericUpDown numStresas;
        private NumericUpDown numNerimas;
        private NumericUpDown numNuotaika;
        private NumericUpDown numEmocinisNuovargis;
        private NumericUpDown numSirdiesRitmas;
        private CheckBox chkLigaSimptomai;
        private CheckBox chkRukymoStatusas;
        private CheckBox chkVartotiVaistai;
        private NumericUpDown numSkausmoLygis;
        private NumericUpDown numNuovargioLygis;

        // Aplinka ir tikslas
        private NumericUpDown numTemperatura;
        private NumericUpDown numTriuksmas;
        private NumericUpDown numSviesa;
        private NumericUpDown numOroDregme;
        private CheckBox chkKambarioVedinimas;
        private NumericUpDown numLovosPatogumas;
        private NumericUpDown numPageidaujamaVal;
        private NumericUpDown numPageidaujamaMin;
        private CheckBox chkNaudotiMinMaxTikslus;
        private NumericUpDown numMinimaliVal;
        private NumericUpDown numMinimaliMin;
        private NumericUpDown numMaksimaliVal;
        private NumericUpDown numMaksimaliMin;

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
            leftPanel = new Panel();
            contentPanel = new Panel();
            bottomPanel = new Panel();
            lblSideTitle = new Label();
            lblSideSubtitle = new Label();
            lblPavadinimas = new Label();
            lblInfoTekstas = new Label();
            lblKlaida = new Label();
            btnIssaugoti = new Button();
            tabControl1 = new TabControl();
            tabMiegas = new TabPage();
            tabDiena = new TabPage();
            tabMityba = new TabPage();
            tabStresasSveikata = new TabPage();
            tabAplinkaTikslas = new TabPage();

            dtpData = new DateTimePicker();
            dtpUzmigimoLaikas = new DateTimePicker();
            dtpPrabudimoLaikas = new DateTimePicker();
            numPrabudimai = new NumericUpDown();
            numUzmigimoTrukme = new NumericUpDown();
            cmbMiegoKokybe = new ComboBox();

            cmbDienosTipas = new ComboBox();
            numDarboValandosVal = new NumericUpDown();
            numDarboValandosMin = new NumericUpDown();
            numEkranoLaikasVal = new NumericUpDown();
            numEkranoLaikasMin = new NumericUpDown();
            numEkranoPriesMiegaVal = new NumericUpDown();
            numEkranoPriesMiegaMin = new NumericUpDown();
            numFizinisAktyvumasVal = new NumericUpDown();
            numFizinisAktyvumasMin = new NumericUpDown();
            numLaukePraleistaVal = new NumericUpDown();
            numLaukePraleistaMin = new NumericUpDown();
            numDienosMiegasVal = new NumericUpDown();
            numDienosMiegasMin = new NumericUpDown();

            dtpPaskutinioValgioLaikas = new DateTimePicker();
            chkSunkusMaistasVakare = new CheckBox();
            numKofeinas = new NumericUpDown();
            dtpPaskutinioKofeinoLaikas = new DateTimePicker();
            numAlkoholis = new NumericUpDown();
            numVanduo = new NumericUpDown();

            numStresas = new NumericUpDown();
            numNerimas = new NumericUpDown();
            numNuotaika = new NumericUpDown();
            numEmocinisNuovargis = new NumericUpDown();
            numSirdiesRitmas = new NumericUpDown();
            chkLigaSimptomai = new CheckBox();
            chkRukymoStatusas = new CheckBox();
            chkVartotiVaistai = new CheckBox();
            numSkausmoLygis = new NumericUpDown();
            numNuovargioLygis = new NumericUpDown();

            numTemperatura = new NumericUpDown();
            numTriuksmas = new NumericUpDown();
            numSviesa = new NumericUpDown();
            numOroDregme = new NumericUpDown();
            chkKambarioVedinimas = new CheckBox();
            numLovosPatogumas = new NumericUpDown();
            numPageidaujamaVal = new NumericUpDown();
            numPageidaujamaMin = new NumericUpDown();
            chkNaudotiMinMaxTikslus = new CheckBox();
            numMinimaliVal = new NumericUpDown();
            numMinimaliMin = new NumericUpDown();
            numMaksimaliVal = new NumericUpDown();
            numMaksimaliMin = new NumericUpDown();

            SuspendLayout();

            BackColor = Color.FromArgb(245, 247, 251);
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 700);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "NaujasMiegoIrasasForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Naujas dienos ir miego įrašas";

            // Left panel
            leftPanel.BackColor = Color.FromArgb(28, 96, 171);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 260;
            Controls.Add(leftPanel);

            lblSideTitle.Text = "Miego IS";
            lblSideTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblSideTitle.ForeColor = Color.White;
            lblSideTitle.AutoSize = false;
            lblSideTitle.Size = new Size(210, 45);
            lblSideTitle.Location = new Point(28, 36);
            leftPanel.Controls.Add(lblSideTitle);

            lblSideSubtitle.Text = "Įveskite praėjusios dienos ir faktinio miego duomenis. Sistema pagal juos apskaičiuos prognozę ir rekomendaciją.";
            lblSideSubtitle.Font = new Font("Segoe UI", 10F);
            lblSideSubtitle.ForeColor = Color.FromArgb(220, 235, 255);
            lblSideSubtitle.AutoSize = false;
            lblSideSubtitle.Size = new Size(205, 120);
            lblSideSubtitle.Location = new Point(30, 100);
            leftPanel.Controls.Add(lblSideSubtitle);

            // Content panel
            contentPanel.BackColor = Color.White;
            contentPanel.Location = new Point(285, 28);
            contentPanel.Size = new Size(760, 592);
            contentPanel.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(contentPanel);

            lblPavadinimas.Text = "Naujas dienos ir miego įrašas";
            lblPavadinimas.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblPavadinimas.ForeColor = Color.FromArgb(30, 41, 59);
            lblPavadinimas.AutoSize = false;
            lblPavadinimas.Size = new Size(520, 38);
            lblPavadinimas.Location = new Point(28, 22);
            contentPanel.Controls.Add(lblPavadinimas);

            lblInfoTekstas.Text = "Užpildykite duomenis per skirtingus skirtukus. Laiko trukmės įvedamos valandomis ir minutėmis.";
            lblInfoTekstas.Font = new Font("Segoe UI", 9.5F);
            lblInfoTekstas.ForeColor = Color.FromArgb(100, 116, 139);
            lblInfoTekstas.AutoSize = false;
            lblInfoTekstas.Size = new Size(650, 25);
            lblInfoTekstas.Location = new Point(30, 61);
            contentPanel.Controls.Add(lblInfoTekstas);

            tabControl1.Location = new Point(28, 100);
            tabControl1.Size = new Size(700, 460);
            tabControl1.Font = new Font("Segoe UI", 9F);
            tabControl1.SelectedIndex = 0;
            contentPanel.Controls.Add(tabControl1);

            tabMiegas.Text = "Miegas";
            tabDiena.Text = "Diena";
            tabMityba.Text = "Mityba";
            tabStresasSveikata.Text = "Stresas ir sveikata";
            tabAplinkaTikslas.Text = "Aplinka ir tikslas";

            tabControl1.Controls.Add(tabMiegas);
            tabControl1.Controls.Add(tabDiena);
            tabControl1.Controls.Add(tabMityba);
            tabControl1.Controls.Add(tabStresasSveikata);
            tabControl1.Controls.Add(tabAplinkaTikslas);

            SetupTab(tabMiegas);
            SetupTab(tabDiena);
            SetupTab(tabMityba);
            SetupTab(tabStresasSveikata);
            SetupTab(tabAplinkaTikslas);

            // Miegas
            AddSection(tabMiegas, "Miego duomenys", 35, 25);
            AddLabel(tabMiegas, "Data:", 55, 75);
            SetupDatePicker(dtpData, 250, 70, false);
            tabMiegas.Controls.Add(dtpData);

            AddLabel(tabMiegas, "Užmigimo laikas:", 55, 118);
            SetupTimePicker(dtpUzmigimoLaikas, 250, 113, 0, 0);
            tabMiegas.Controls.Add(dtpUzmigimoLaikas);

            AddLabel(tabMiegas, "Prabudimo laikas:", 55, 161);
            SetupTimePicker(dtpPrabudimoLaikas, 250, 156, 8, 0);
            tabMiegas.Controls.Add(dtpPrabudimoLaikas);

            AddLabel(tabMiegas, "Naktiniai prabudimai:", 55, 204);
            SetupNumeric(numPrabudimai, 250, 199, 0, 20, 0);
            tabMiegas.Controls.Add(numPrabudimai);

            AddLabel(tabMiegas, "Užmigimo trukmė:", 55, 247);
            SetupNumeric(numUzmigimoTrukme, 250, 242, 0, 180, 15);
            tabMiegas.Controls.Add(numUzmigimoTrukme);
            AddSmallText(tabMiegas, "min.", 360, 247);

            AddLabel(tabMiegas, "Miego kokybė:", 55, 290);
            cmbMiegoKokybe.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMiegoKokybe.Location = new Point(250, 285);
            cmbMiegoKokybe.Size = new Size(220, 23);
            tabMiegas.Controls.Add(cmbMiegoKokybe);

            // Diena
            AddSection(tabDiena, "Dienos veikla", 35, 25);
            AddLabel(tabDiena, "Dienos tipas:", 55, 75);
            cmbDienosTipas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDienosTipas.Location = new Point(250, 70);
            cmbDienosTipas.Size = new Size(250, 23);
            cmbDienosTipas.SelectedIndexChanged += cmbDienosTipas_SelectedIndexChanged;
            tabDiena.Controls.Add(cmbDienosTipas);

            AddLabel(tabDiena, "Darbo / mokymosi laikas:", 55, 118);
            AddDuration(tabDiena, numDarboValandosVal, numDarboValandosMin, 250, 113, 0, 0, 0, 24);

            AddLabel(tabDiena, "Bendras ekrano laikas:", 55, 161);
            AddDuration(tabDiena, numEkranoLaikasVal, numEkranoLaikasMin, 250, 156, 0, 0, 0, 15);

            AddLabel(tabDiena, "Ekranai prieš miegą:", 55, 204);
            AddDuration(tabDiena, numEkranoPriesMiegaVal, numEkranoPriesMiegaMin, 250, 199, 0, 0, 0, 5);

            AddLabel(tabDiena, "Fizinis aktyvumas:", 55, 247);
            AddDuration(tabDiena, numFizinisAktyvumasVal, numFizinisAktyvumasMin, 250, 242, 0, 0, 0, 5);

            AddLabel(tabDiena, "Lauke praleista:", 55, 290);
            AddDuration(tabDiena, numLaukePraleistaVal, numLaukePraleistaMin, 250, 285, 0, 0, 0, 10);

            AddLabel(tabDiena, "Dienos miegas:", 55, 333);
            AddDuration(tabDiena, numDienosMiegasVal, numDienosMiegasMin, 250, 328, 0, 0, 0, 4);

            // Mityba
            AddSection(tabMityba, "Mitybos duomenys", 35, 25);
            AddLabel(tabMityba, "Paskutinio valgio laikas:", 55, 75);
            SetupTimePicker(dtpPaskutinioValgioLaikas, 250, 70, 18, 0);
            tabMityba.Controls.Add(dtpPaskutinioValgioLaikas);

            chkSunkusMaistasVakare.Text = "Valgiau sunkų / riebų maistą vakare";
            chkSunkusMaistasVakare.AutoSize = true;
            chkSunkusMaistasVakare.Location = new Point(250, 113);
            chkSunkusMaistasVakare.ForeColor = Color.FromArgb(51, 65, 85);
            tabMityba.Controls.Add(chkSunkusMaistasVakare);

            AddLabel(tabMityba, "Kofeino kiekis:", 55, 161);
            SetupNumeric(numKofeinas, 250, 156, 0, 500, 0);
            tabMityba.Controls.Add(numKofeinas);
            AddSmallText(tabMityba, "mg", 360, 161);

            AddLabel(tabMityba, "Paskutinio kofeino laikas:", 55, 204);
            SetupTimePicker(dtpPaskutinioKofeinoLaikas, 250, 199, 12, 0);
            tabMityba.Controls.Add(dtpPaskutinioKofeinoLaikas);

            AddLabel(tabMityba, "Alkoholio kiekis:", 55, 247);
            SetupNumeric(numAlkoholis, 250, 242, 0, 10, 0);
            tabMityba.Controls.Add(numAlkoholis);
            AddSmallText(tabMityba, "vnt.", 360, 247);

            AddLabel(tabMityba, "Vandens kiekis:", 55, 290);
            SetupDecimalNumeric(numVanduo, 250, 285, 0, 10, 1, 1);
            tabMityba.Controls.Add(numVanduo);
            AddSmallText(tabMityba, "l", 360, 290);

            // Stresas ir sveikata
            AddSection(tabStresasSveikata, "Streso duomenys", 35, 25);
            AddLabelFixed(tabStresasSveikata, "Streso lygis:", 55, 75, 160);
            SetupNumeric(numStresas, 225, 70, 1, 5, 3);
            tabStresasSveikata.Controls.Add(numStresas);
            AddSmallText(tabStresasSveikata, "1-5", 340, 75);

            AddLabelFixed(tabStresasSveikata, "Nerimo lygis:", 55, 118, 160);
            SetupNumeric(numNerimas, 225, 113, 1, 10, 5);
            tabStresasSveikata.Controls.Add(numNerimas);
            AddSmallText(tabStresasSveikata, "1-10", 340, 118);

            AddLabelFixed(tabStresasSveikata, "Nuotaikos lygis:", 55, 161, 160);
            SetupNumeric(numNuotaika, 225, 156, 1, 10, 5);
            tabStresasSveikata.Controls.Add(numNuotaika);
            AddSmallText(tabStresasSveikata, "1-10", 340, 161);

            AddLabelFixed(tabStresasSveikata, "Emocinis nuovargis:", 55, 204, 160);
            SetupNumeric(numEmocinisNuovargis, 225, 199, 1, 10, 5);
            tabStresasSveikata.Controls.Add(numEmocinisNuovargis);
            AddSmallText(tabStresasSveikata, "1-10", 340, 204);

            AddSection(tabStresasSveikata, "Sveikatos duomenys", 405, 25);
            AddLabelFixed(tabStresasSveikata, "Širdies ritmas:", 425, 75, 140);
            SetupNumeric(numSirdiesRitmas, 575, 70, 40, 160, 70);
            tabStresasSveikata.Controls.Add(numSirdiesRitmas);
            AddSmallText(tabStresasSveikata, "bpm", 690, 75);

            chkLigaSimptomai.Text = "Buvo ligos simptomų";
            SetupCheckBox(chkLigaSimptomai, 425, 118);
            tabStresasSveikata.Controls.Add(chkLigaSimptomai);

            chkRukymoStatusas.Text = "Rūko";
            SetupCheckBox(chkRukymoStatusas, 425, 161);
            tabStresasSveikata.Controls.Add(chkRukymoStatusas);

            chkVartotiVaistai.Text = "Vartojo vaistus";
            SetupCheckBox(chkVartotiVaistai, 425, 204);
            tabStresasSveikata.Controls.Add(chkVartotiVaistai);

            AddLabelFixed(tabStresasSveikata, "Skausmo lygis:", 425, 247, 140);
            SetupNumeric(numSkausmoLygis, 575, 242, 0, 10, 0);
            tabStresasSveikata.Controls.Add(numSkausmoLygis);

            AddLabelFixed(tabStresasSveikata, "Nuovargio lygis:", 425, 290, 140);
            SetupNumeric(numNuovargioLygis, 575, 285, 1, 10, 5);
            tabStresasSveikata.Controls.Add(numNuovargioLygis);

            // Aplinka ir tikslas
            AddSection(tabAplinkaTikslas, "Aplinkos duomenys", 35, 25);
            AddLabelFixed(tabAplinkaTikslas, "Temperatūra:", 55, 75, 160);
            SetupDecimalNumeric(numTemperatura, 225, 70, 10, 35, 20, 1);
            tabAplinkaTikslas.Controls.Add(numTemperatura);
            AddSmallText(tabAplinkaTikslas, "°C", 340, 75);

            AddLabelFixed(tabAplinkaTikslas, "Triukšmo lygis:", 55, 118, 160);
            SetupNumeric(numTriuksmas, 225, 113, 1, 10, 3);
            tabAplinkaTikslas.Controls.Add(numTriuksmas);
            AddSmallText(tabAplinkaTikslas, "1-10", 340, 118);

            AddLabelFixed(tabAplinkaTikslas, "Šviesos lygis:", 55, 161, 160);
            SetupNumeric(numSviesa, 225, 156, 1, 10, 2);
            tabAplinkaTikslas.Controls.Add(numSviesa);
            AddSmallText(tabAplinkaTikslas, "1-10", 340, 161);

            AddLabelFixed(tabAplinkaTikslas, "Oro drėgmė:", 55, 204, 160);
            SetupNumeric(numOroDregme, 225, 199, 20, 90, 45);
            tabAplinkaTikslas.Controls.Add(numOroDregme);
            AddSmallText(tabAplinkaTikslas, "%", 340, 204);

            chkKambarioVedinimas.Text = "Kambarys buvo vėdintas";
            chkKambarioVedinimas.Checked = true;
            SetupCheckBox(chkKambarioVedinimas, 225, 247);
            tabAplinkaTikslas.Controls.Add(chkKambarioVedinimas);

            AddLabelFixed(tabAplinkaTikslas, "Lovos patogumas:", 55, 290, 160);
            SetupNumeric(numLovosPatogumas, 225, 285, 1, 10, 7);
            tabAplinkaTikslas.Controls.Add(numLovosPatogumas);
            AddSmallText(tabAplinkaTikslas, "1-10", 340, 290);

            AddSection(tabAplinkaTikslas, "Miego tikslas", 405, 25);
            AddLabelFixed(tabAplinkaTikslas, "Pageidaujama:", 425, 75, 110);
            AddDuration(tabAplinkaTikslas, numPageidaujamaVal, numPageidaujamaMin, 540, 70, 8, 0, 1, 12);

            chkNaudotiMinMaxTikslus.Text = "Noriu nurodyti minimalią ir maksimalią trukmę";
            SetupCheckBox(chkNaudotiMinMaxTikslus, 425, 112);
            tabAplinkaTikslas.Controls.Add(chkNaudotiMinMaxTikslus);

            AddLabelFixed(tabAplinkaTikslas, "Minimali:", 425, 155, 110);
            AddDuration(tabAplinkaTikslas, numMinimaliVal, numMinimaliMin, 540, 150, 7, 0, 1, 12);

            AddLabelFixed(tabAplinkaTikslas, "Maksimali:", 425, 198, 110);
            AddDuration(tabAplinkaTikslas, numMaksimaliVal, numMaksimaliMin, 540, 193, 9, 0, 1, 12);

            // Bottom panel
            bottomPanel.BackColor = Color.FromArgb(245, 247, 251);
            bottomPanel.Location = new Point(285, 635);
            bottomPanel.Size = new Size(760, 45);
            Controls.Add(bottomPanel);

            lblKlaida.Text = "";
            lblKlaida.ForeColor = Color.FromArgb(220, 38, 38);
            lblKlaida.AutoSize = false;
            lblKlaida.Size = new Size(500, 30);
            lblKlaida.Location = new Point(0, 10);
            bottomPanel.Controls.Add(lblKlaida);

            btnIssaugoti.Text = "Išsaugoti įrašą";
            btnIssaugoti.Location = new Point(560, 0);
            btnIssaugoti.Size = new Size(190, 40);
            btnIssaugoti.BackColor = Color.FromArgb(28, 96, 171);
            btnIssaugoti.ForeColor = Color.White;
            btnIssaugoti.FlatStyle = FlatStyle.Flat;
            btnIssaugoti.FlatAppearance.BorderSize = 0;
            btnIssaugoti.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIssaugoti.Cursor = Cursors.Hand;
            btnIssaugoti.Click += btnIssaugoti_Click;
            bottomPanel.Controls.Add(btnIssaugoti);

            ResumeLayout(false);
        }

        private void SetupTab(TabPage tab)
        {
            tab.BackColor = Color.White;
            tab.Padding = new Padding(10);
        }

        private void AddSection(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(28, 96, 171);
            label.AutoSize = true;
            label.Location = new Point(x, y);
            parent.Controls.Add(label);
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            AddLabelFixed(parent, text, x, y, 185);
        }

        private void AddLabelFixed(Control parent, string text, int x, int y, int width)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(51, 65, 85);
            label.AutoSize = false;
            label.Size = new Size(width, 24);
            label.Location = new Point(x, y);
            parent.Controls.Add(label);
        }

        private void AddSmallText(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 9F);
            label.ForeColor = Color.FromArgb(100, 116, 139);
            label.AutoSize = true;
            label.Location = new Point(x, y);
            parent.Controls.Add(label);
        }

        private void SetupNumeric(NumericUpDown numeric, int x, int y, int min, int max, int value)
        {
            numeric.Location = new Point(x, y);
            numeric.Minimum = min;
            numeric.Maximum = max;
            numeric.Value = value;
            numeric.Size = new Size(105, 24);
            numeric.Font = new Font("Segoe UI", 9F);
        }

        private void SetupDecimalNumeric(NumericUpDown numeric, int x, int y, int min, int max, decimal value, int decimalPlaces)
        {
            numeric.Location = new Point(x, y);
            numeric.Minimum = min;
            numeric.Maximum = max;
            numeric.Value = value;
            numeric.DecimalPlaces = decimalPlaces;
            numeric.Size = new Size(105, 24);
            numeric.Font = new Font("Segoe UI", 9F);
        }

        private void AddDuration(Control parent, NumericUpDown hours, NumericUpDown minutes, int x, int y, int defaultHours, int defaultMinutes, int minHours, int maxHours)
        {
            SetupNumeric(hours, x, y, minHours, maxHours, defaultHours);
            hours.Size = new Size(55, 24);
            parent.Controls.Add(hours);
            AddSmallText(parent, "val.", x + 60, y + 4);

            SetupNumeric(minutes, x + 92, y, 0, 59, defaultMinutes);
            minutes.Size = new Size(55, 24);
            parent.Controls.Add(minutes);
            AddSmallText(parent, "min.", x + 152, y + 4);
        }

        private void SetupDatePicker(DateTimePicker picker, int x, int y, bool timeOnly)
        {
            picker.Location = new Point(x, y);
            picker.Size = new Size(220, 23);
            picker.Font = new Font("Segoe UI", 9F);
            picker.Format = DateTimePickerFormat.Short;
            picker.Value = DateTime.Today.AddDays(-1);
        }

        private void SetupTimePicker(DateTimePicker picker, int x, int y, int hour, int minute)
        {
            picker.CustomFormat = "HH:mm:ss";
            picker.Format = DateTimePickerFormat.Custom;
            picker.ShowUpDown = true;
            picker.Location = new Point(x, y);
            picker.Size = new Size(105, 24);
            picker.Font = new Font("Segoe UI", 9F);
            picker.Value = DateTime.Today.AddHours(hour).AddMinutes(minute);
        }

        private void SetupCheckBox(CheckBox checkBox, int x, int y)
        {
            checkBox.AutoSize = true;
            checkBox.Location = new Point(x, y);
            checkBox.ForeColor = Color.FromArgb(51, 65, 85);
            checkBox.Font = new Font("Segoe UI", 9F);
        }
    }
}
