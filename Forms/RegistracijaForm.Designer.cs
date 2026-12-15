namespace MiegoPrognozavimoSistema.Forms
{
    partial class RegistracijaForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelKaire;
        private Panel panelKortele;

        private Label lblSistema;
        private Label lblSistemaAprasymas;
        private Label lblPavadinimas;
        private Label lblPaaiskinimas;

        private Label lblVardas;
        private Label lblPavarde;
        private Label lblLytis;
        private Label lblGimimoData;
        private Label lblUgis;
        private Label lblSvoris;
        private Label lblDarboRezimas;

        private TextBox txtVardas;
        private TextBox txtPavarde;
        private ComboBox cmbLytis;
        private DateTimePicker dtpGimimoData;
        private NumericUpDown numUgis;
        private NumericUpDown numSvoris;
        private ComboBox cmbDarboRezimas;

        private Button btnRegistruotis;
        private Label lblKlaida;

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
            panelKaire = new Panel();
            lblSistema = new Label();
            lblSistemaAprasymas = new Label();
            panelKortele = new Panel();
            lblPavadinimas = new Label();
            lblPaaiskinimas = new Label();
            lblVardas = new Label();
            lblPavarde = new Label();
            lblLytis = new Label();
            lblGimimoData = new Label();
            lblUgis = new Label();
            lblSvoris = new Label();
            lblDarboRezimas = new Label();
            txtVardas = new TextBox();
            txtPavarde = new TextBox();
            cmbLytis = new ComboBox();
            dtpGimimoData = new DateTimePicker();
            numUgis = new NumericUpDown();
            numSvoris = new NumericUpDown();
            cmbDarboRezimas = new ComboBox();
            btnRegistruotis = new Button();
            lblKlaida = new Label();
            panelKaire.SuspendLayout();
            panelKortele.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUgis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSvoris).BeginInit();
            SuspendLayout();
            // 
            // panelKaire
            // 
            panelKaire.BackColor = Color.FromArgb(0, 145, 234);
            panelKaire.Controls.Add(lblSistemaAprasymas);
            panelKaire.Controls.Add(lblSistema);
            panelKaire.Dock = DockStyle.Left;
            panelKaire.Location = new Point(0, 0);
            panelKaire.Name = "panelKaire";
            panelKaire.Size = new Size(260, 610);
            panelKaire.TabIndex = 0;
            // 
            // lblSistema
            // 
            lblSistema.AutoSize = false;
            lblSistema.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSistema.ForeColor = Color.White;
            lblSistema.Location = new Point(28, 80);
            lblSistema.Name = "lblSistema";
            lblSistema.Size = new Size(205, 105);
            lblSistema.TabIndex = 0;
            lblSistema.Text = "Naujo\nnaudotojo\nregistracija";
            // 
            // lblSistemaAprasymas
            // 
            lblSistemaAprasymas.AutoSize = false;
            lblSistemaAprasymas.Font = new Font("Segoe UI", 10F);
            lblSistemaAprasymas.ForeColor = Color.White;
            lblSistemaAprasymas.Location = new Point(30, 215);
            lblSistemaAprasymas.Name = "lblSistemaAprasymas";
            lblSistemaAprasymas.Size = new Size(205, 125);
            lblSistemaAprasymas.TabIndex = 1;
            lblSistemaAprasymas.Text = "Susikurkite paskyrą, kad galėtumėte pildyti dienos ir miego duomenis bei gauti prognozes.";
            // 
            // panelKortele
            // 
            panelKortele.BackColor = Color.White;
            panelKortele.Controls.Add(lblKlaida);
            panelKortele.Controls.Add(btnRegistruotis);
            panelKortele.Controls.Add(cmbDarboRezimas);
            panelKortele.Controls.Add(numSvoris);
            panelKortele.Controls.Add(numUgis);
            panelKortele.Controls.Add(dtpGimimoData);
            panelKortele.Controls.Add(cmbLytis);
            panelKortele.Controls.Add(txtPavarde);
            panelKortele.Controls.Add(txtVardas);
            panelKortele.Controls.Add(lblDarboRezimas);
            panelKortele.Controls.Add(lblSvoris);
            panelKortele.Controls.Add(lblUgis);
            panelKortele.Controls.Add(lblGimimoData);
            panelKortele.Controls.Add(lblLytis);
            panelKortele.Controls.Add(lblPavarde);
            panelKortele.Controls.Add(lblVardas);
            panelKortele.Controls.Add(lblPaaiskinimas);
            panelKortele.Controls.Add(lblPavadinimas);
            panelKortele.Location = new Point(320, 45);
            panelKortele.Name = "panelKortele";
            panelKortele.Size = new Size(470, 520);
            panelKortele.TabIndex = 1;
            // 
            // lblPavadinimas
            // 
            lblPavadinimas.AutoSize = true;
            lblPavadinimas.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblPavadinimas.ForeColor = Color.FromArgb(30, 30, 30);
            lblPavadinimas.Location = new Point(45, 28);
            lblPavadinimas.Name = "lblPavadinimas";
            lblPavadinimas.Size = new Size(151, 32);
            lblPavadinimas.TabIndex = 0;
            lblPavadinimas.Text = "Registracija";
            // 
            // lblPaaiskinimas
            // 
            lblPaaiskinimas.AutoSize = false;
            lblPaaiskinimas.Font = new Font("Segoe UI", 10F);
            lblPaaiskinimas.ForeColor = Color.Gray;
            lblPaaiskinimas.Location = new Point(48, 68);
            lblPaaiskinimas.Name = "lblPaaiskinimas";
            lblPaaiskinimas.Size = new Size(360, 42);
            lblPaaiskinimas.TabIndex = 1;
            lblPaaiskinimas.Text = "Įveskite pagrindinius naudotojo duomenis. Vėliau galėsite prisijungti pagal vardą ir pavardę.";
            // 
            // lblVardas
            // 
            lblVardas.AutoSize = true;
            lblVardas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVardas.ForeColor = Color.FromArgb(40, 40, 40);
            lblVardas.Location = new Point(50, 122);
            lblVardas.Name = "lblVardas";
            lblVardas.Size = new Size(56, 19);
            lblVardas.TabIndex = 2;
            lblVardas.Text = "Vardas";
            // 
            // txtVardas
            // 
            txtVardas.BorderStyle = BorderStyle.FixedSingle;
            txtVardas.Font = new Font("Segoe UI", 11F);
            txtVardas.Location = new Point(210, 118);
            txtVardas.Name = "txtVardas";
            txtVardas.Size = new Size(210, 27);
            txtVardas.TabIndex = 3;
            // 
            // lblPavarde
            // 
            lblPavarde.AutoSize = true;
            lblPavarde.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPavarde.ForeColor = Color.FromArgb(40, 40, 40);
            lblPavarde.Location = new Point(50, 162);
            lblPavarde.Name = "lblPavarde";
            lblPavarde.Size = new Size(63, 19);
            lblPavarde.TabIndex = 4;
            lblPavarde.Text = "Pavardė";
            // 
            // txtPavarde
            // 
            txtPavarde.BorderStyle = BorderStyle.FixedSingle;
            txtPavarde.Font = new Font("Segoe UI", 11F);
            txtPavarde.Location = new Point(210, 158);
            txtPavarde.Name = "txtPavarde";
            txtPavarde.Size = new Size(210, 27);
            txtPavarde.TabIndex = 5;
            // 
            // lblLytis
            // 
            lblLytis.AutoSize = true;
            lblLytis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLytis.ForeColor = Color.FromArgb(40, 40, 40);
            lblLytis.Location = new Point(50, 202);
            lblLytis.Name = "lblLytis";
            lblLytis.Size = new Size(39, 19);
            lblLytis.TabIndex = 6;
            lblLytis.Text = "Lytis";
            // 
            // cmbLytis
            // 
            cmbLytis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLytis.Font = new Font("Segoe UI", 10F);
            cmbLytis.FormattingEnabled = true;
            cmbLytis.Items.AddRange(new object[] { "Vyras", "Moteris" });
            cmbLytis.Location = new Point(210, 198);
            cmbLytis.Name = "cmbLytis";
            cmbLytis.Size = new Size(210, 25);
            cmbLytis.TabIndex = 7;
            // 
            // lblGimimoData
            // 
            lblGimimoData.AutoSize = true;
            lblGimimoData.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGimimoData.ForeColor = Color.FromArgb(40, 40, 40);
            lblGimimoData.Location = new Point(50, 242);
            lblGimimoData.Name = "lblGimimoData";
            lblGimimoData.Size = new Size(95, 19);
            lblGimimoData.TabIndex = 8;
            lblGimimoData.Text = "Gimimo data";
            // 
            // dtpGimimoData
            // 
            dtpGimimoData.Font = new Font("Segoe UI", 10F);
            dtpGimimoData.Format = DateTimePickerFormat.Short;
            dtpGimimoData.Location = new Point(210, 238);
            dtpGimimoData.Name = "dtpGimimoData";
            dtpGimimoData.Size = new Size(210, 25);
            dtpGimimoData.TabIndex = 9;
            dtpGimimoData.Value = new DateTime(2000, 1, 1);
            // 
            // lblUgis
            // 
            lblUgis.AutoSize = true;
            lblUgis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUgis.ForeColor = Color.FromArgb(40, 40, 40);
            lblUgis.Location = new Point(50, 282);
            lblUgis.Name = "lblUgis";
            lblUgis.Size = new Size(62, 19);
            lblUgis.TabIndex = 10;
            lblUgis.Text = "Ūgis cm";
            // 
            // numUgis
            // 
            numUgis.Font = new Font("Segoe UI", 10F);
            numUgis.Location = new Point(210, 278);
            numUgis.Maximum = new decimal(new int[] { 230, 0, 0, 0 });
            numUgis.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numUgis.Name = "numUgis";
            numUgis.Size = new Size(210, 25);
            numUgis.TabIndex = 11;
            numUgis.Value = new decimal(new int[] { 175, 0, 0, 0 });
            // 
            // lblSvoris
            // 
            lblSvoris.AutoSize = true;
            lblSvoris.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSvoris.ForeColor = Color.FromArgb(40, 40, 40);
            lblSvoris.Location = new Point(50, 322);
            lblSvoris.Name = "lblSvoris";
            lblSvoris.Size = new Size(68, 19);
            lblSvoris.TabIndex = 12;
            lblSvoris.Text = "Svoris kg";
            // 
            // numSvoris
            // 
            numSvoris.DecimalPlaces = 1;
            numSvoris.Font = new Font("Segoe UI", 10F);
            numSvoris.Location = new Point(210, 318);
            numSvoris.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numSvoris.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            numSvoris.Name = "numSvoris";
            numSvoris.Size = new Size(210, 25);
            numSvoris.TabIndex = 13;
            numSvoris.Value = new decimal(new int[] { 70, 0, 0, 0 });
            // 
            // lblDarboRezimas
            // 
            lblDarboRezimas.AutoSize = true;
            lblDarboRezimas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDarboRezimas.ForeColor = Color.FromArgb(40, 40, 40);
            lblDarboRezimas.Location = new Point(50, 362);
            lblDarboRezimas.Name = "lblDarboRezimas";
            lblDarboRezimas.Size = new Size(111, 19);
            lblDarboRezimas.TabIndex = 14;
            lblDarboRezimas.Text = "Darbo režimas";
            // 
            // cmbDarboRezimas
            // 
            cmbDarboRezimas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDarboRezimas.Font = new Font("Segoe UI", 10F);
            cmbDarboRezimas.FormattingEnabled = true;
            cmbDarboRezimas.Items.AddRange(new object[] { "Dieninis", "Pamaininis", "Naktinis", "Lankstus", "Nenurodytas" });
            cmbDarboRezimas.Location = new Point(210, 358);
            cmbDarboRezimas.Name = "cmbDarboRezimas";
            cmbDarboRezimas.Size = new Size(210, 25);
            cmbDarboRezimas.TabIndex = 15;
            // 
            // btnRegistruotis
            // 
            btnRegistruotis.BackColor = Color.FromArgb(0, 145, 234);
            btnRegistruotis.FlatAppearance.BorderSize = 0;
            btnRegistruotis.FlatStyle = FlatStyle.Flat;
            btnRegistruotis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistruotis.ForeColor = Color.White;
            btnRegistruotis.Location = new Point(50, 410);
            btnRegistruotis.Name = "btnRegistruotis";
            btnRegistruotis.Size = new Size(370, 38);
            btnRegistruotis.TabIndex = 16;
            btnRegistruotis.Text = "Registruotis";
            btnRegistruotis.UseVisualStyleBackColor = false;
            btnRegistruotis.Click += btnRegistruotis_Click;
            // 
            // lblKlaida
            // 
            lblKlaida.AutoSize = false;
            lblKlaida.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKlaida.ForeColor = Color.FromArgb(210, 30, 30);
            lblKlaida.Location = new Point(50, 460);
            lblKlaida.Name = "lblKlaida";
            lblKlaida.Size = new Size(370, 25);
            lblKlaida.TabIndex = 17;
            lblKlaida.Text = "Klaida";
            lblKlaida.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RegistracijaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(840, 610);
            Controls.Add(panelKortele);
            Controls.Add(panelKaire);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RegistracijaForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registracija";
            panelKaire.ResumeLayout(false);
            panelKortele.ResumeLayout(false);
            panelKortele.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUgis).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSvoris).EndInit();
            ResumeLayout(false);
        }
    }
}
