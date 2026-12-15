namespace MiegoPrognozavimoSistema.Forms
{
    partial class LoginForm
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
        private TextBox txtVardas;
        private TextBox txtPavarde;
        private Button btnPrisijungti;
        private Label lblKlaida;
        private LinkLabel linkRegistracija;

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
            txtVardas = new TextBox();
            txtPavarde = new TextBox();
            btnPrisijungti = new Button();
            lblKlaida = new Label();
            linkRegistracija = new LinkLabel();
            panelKaire.SuspendLayout();
            panelKortele.SuspendLayout();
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
            panelKaire.Size = new Size(260, 500);
            panelKaire.TabIndex = 0;
            // 
            // lblSistema
            // 
            lblSistema.AutoSize = false;
            lblSistema.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSistema.ForeColor = Color.White;
            lblSistema.Location = new Point(28, 80);
            lblSistema.Name = "lblSistema";
            lblSistema.Size = new Size(205, 100);
            lblSistema.TabIndex = 0;
            lblSistema.Text = "Miego trukmės\nprognozavimo\nsistema";
            // 
            // lblSistemaAprasymas
            // 
            lblSistemaAprasymas.AutoSize = false;
            lblSistemaAprasymas.Font = new Font("Segoe UI", 10F);
            lblSistemaAprasymas.ForeColor = Color.White;
            lblSistemaAprasymas.Location = new Point(30, 210);
            lblSistemaAprasymas.Name = "lblSistemaAprasymas";
            lblSistemaAprasymas.Size = new Size(200, 100);
            lblSistemaAprasymas.TabIndex = 1;
            lblSistemaAprasymas.Text = "Prisijunkite, įveskite dienos ir miego duomenis, gaukite prognozę bei rekomendaciją.";
            // 
            // panelKortele
            // 
            panelKortele.BackColor = Color.White;
            panelKortele.Controls.Add(linkRegistracija);
            panelKortele.Controls.Add(lblKlaida);
            panelKortele.Controls.Add(btnPrisijungti);
            panelKortele.Controls.Add(txtPavarde);
            panelKortele.Controls.Add(txtVardas);
            panelKortele.Controls.Add(lblPavarde);
            panelKortele.Controls.Add(lblVardas);
            panelKortele.Controls.Add(lblPaaiskinimas);
            panelKortele.Controls.Add(lblPavadinimas);
            panelKortele.Location = new Point(320, 65);
            panelKortele.Name = "panelKortele";
            panelKortele.Size = new Size(430, 365);
            panelKortele.TabIndex = 1;
            // 
            // lblPavadinimas
            // 
            lblPavadinimas.AutoSize = true;
            lblPavadinimas.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblPavadinimas.ForeColor = Color.FromArgb(30, 30, 30);
            lblPavadinimas.Location = new Point(45, 35);
            lblPavadinimas.Name = "lblPavadinimas";
            lblPavadinimas.Size = new Size(158, 32);
            lblPavadinimas.TabIndex = 0;
            lblPavadinimas.Text = "Prisijungimas";
            // 
            // lblPaaiskinimas
            // 
            lblPaaiskinimas.AutoSize = true;
            lblPaaiskinimas.Font = new Font("Segoe UI", 10F);
            lblPaaiskinimas.ForeColor = Color.Gray;
            lblPaaiskinimas.Location = new Point(48, 75);
            lblPaaiskinimas.Name = "lblPaaiskinimas";
            lblPaaiskinimas.Size = new Size(270, 19);
            lblPaaiskinimas.TabIndex = 1;
            lblPaaiskinimas.Text = "Įveskite vardą ir pavardę, kad prisijungtumėte.";
            // 
            // lblVardas
            // 
            lblVardas.AutoSize = true;
            lblVardas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVardas.ForeColor = Color.FromArgb(40, 40, 40);
            lblVardas.Location = new Point(50, 125);
            lblVardas.Name = "lblVardas";
            lblVardas.Size = new Size(56, 19);
            lblVardas.TabIndex = 2;
            lblVardas.Text = "Vardas";
            // 
            // lblPavarde
            // 
            lblPavarde.AutoSize = true;
            lblPavarde.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPavarde.ForeColor = Color.FromArgb(40, 40, 40);
            lblPavarde.Location = new Point(50, 190);
            lblPavarde.Name = "lblPavarde";
            lblPavarde.Size = new Size(63, 19);
            lblPavarde.TabIndex = 3;
            lblPavarde.Text = "Pavardė";
            // 
            // txtVardas
            // 
            txtVardas.BorderStyle = BorderStyle.FixedSingle;
            txtVardas.Font = new Font("Segoe UI", 11F);
            txtVardas.Location = new Point(50, 150);
            txtVardas.Name = "txtVardas";
            txtVardas.Size = new Size(330, 27);
            txtVardas.TabIndex = 4;
            // 
            // txtPavarde
            // 
            txtPavarde.BorderStyle = BorderStyle.FixedSingle;
            txtPavarde.Font = new Font("Segoe UI", 11F);
            txtPavarde.Location = new Point(50, 215);
            txtPavarde.Name = "txtPavarde";
            txtPavarde.Size = new Size(330, 27);
            txtPavarde.TabIndex = 5;
            // 
            // btnPrisijungti
            // 
            btnPrisijungti.BackColor = Color.FromArgb(0, 145, 234);
            btnPrisijungti.FlatAppearance.BorderSize = 0;
            btnPrisijungti.FlatStyle = FlatStyle.Flat;
            btnPrisijungti.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPrisijungti.ForeColor = Color.White;
            btnPrisijungti.Location = new Point(50, 270);
            btnPrisijungti.Name = "btnPrisijungti";
            btnPrisijungti.Size = new Size(330, 38);
            btnPrisijungti.TabIndex = 6;
            btnPrisijungti.Text = "Prisijungti";
            btnPrisijungti.UseVisualStyleBackColor = false;
            btnPrisijungti.Click += btnPrisijungti_Click;
            // 
            // lblKlaida
            // 
            lblKlaida.AutoSize = false;
            lblKlaida.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKlaida.ForeColor = Color.FromArgb(210, 30, 30);
            lblKlaida.Location = new Point(50, 315);
            lblKlaida.Name = "lblKlaida";
            lblKlaida.Size = new Size(330, 20);
            lblKlaida.TabIndex = 7;
            lblKlaida.Text = "Klaida";
            lblKlaida.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // linkRegistracija
            // 
            linkRegistracija.AutoSize = true;
            linkRegistracija.Font = new Font("Segoe UI", 9.5F);
            linkRegistracija.LinkColor = Color.FromArgb(0, 145, 234);
            linkRegistracija.Location = new Point(94, 338);
            linkRegistracija.Name = "linkRegistracija";
            linkRegistracija.Size = new Size(244, 17);
            linkRegistracija.TabIndex = 8;
            linkRegistracija.TabStop = true;
            linkRegistracija.Text = "Neturite paskyros? Registruokitės čia";
            linkRegistracija.LinkClicked += linkRegistracija_LinkClicked;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(800, 500);
            Controls.Add(panelKortele);
            Controls.Add(panelKaire);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Prisijungimas";
            panelKaire.ResumeLayout(false);
            panelKortele.ResumeLayout(false);
            panelKortele.PerformLayout();
            ResumeLayout(false);
        }
    }
}
