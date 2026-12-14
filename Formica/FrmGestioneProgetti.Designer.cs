namespace Formica
{
    partial class FrmGestioneProgetti
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGestioneProgetti));
            label1 = new Label();
            dtgDatiProgetti = new DataGridView();
            IdProgetto = new DataGridViewTextBoxColumn();
            FileProgetto = new DataGridViewTextBoxColumn();
            NomeAttivita = new DataGridViewTextBoxColumn();
            Descrizione = new DataGridViewTextBoxColumn();
            DataApertura = new DataGridViewTextBoxColumn();
            DataChiusura = new DataGridViewTextBoxColumn();
            Note = new DataGridViewTextBoxColumn();
            NomeFile = new DataGridViewTextBoxColumn();
            FileAllegato = new DataGridViewTextBoxColumn();
            CmsMenu = new ContextMenuStrip(components);
            mniModifica = new ToolStripMenuItem();
            mniElimina = new ToolStripMenuItem();
            BtnInserisci = new Button();
            label2 = new Label();
            TxtNomeProgetto = new TextBox();
            BtnChiudi = new Button();
            label3 = new Label();
            TxtNote = new TextBox();
            TxtDescrizione = new TextBox();
            label4 = new Label();
            label5 = new Label();
            dtpApertura = new DateTimePicker();
            dtpTermine = new DateTimePicker();
            label6 = new Label();
            BtnAnnulla = new Button();
            BtnSalva = new Button();
            BtnCercaFile = new Button();
            TxtPercorsoFile = new TextBox();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dtgDatiProgetti).BeginInit();
            CmsMenu.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = SystemColors.Highlight;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1168, 22);
            label1.TabIndex = 4;
            label1.Text = "Formica - Gestione dei progetti";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // dtgDatiProgetti
            // 
            dtgDatiProgetti.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgDatiProgetti.Columns.AddRange(new DataGridViewColumn[] { IdProgetto, FileProgetto, NomeAttivita, Descrizione, DataApertura, DataChiusura, Note, NomeFile, FileAllegato });
            dtgDatiProgetti.Dock = DockStyle.Top;
            dtgDatiProgetti.Location = new Point(0, 22);
            dtgDatiProgetti.Name = "dtgDatiProgetti";
            dtgDatiProgetti.Size = new Size(1168, 462);
            dtgDatiProgetti.TabIndex = 1;
            dtgDatiProgetti.CellContentClick += dtgDatiProgetti_CellContentClick;
            dtgDatiProgetti.CellMouseDown += dtgDatiProgetti_CellMouseDown;
            // 
            // IdProgetto
            // 
            IdProgetto.DataPropertyName = "IdProgetto";
            IdProgetto.HeaderText = "IdProgetto";
            IdProgetto.Name = "IdProgetto";
            IdProgetto.Visible = false;
            // 
            // FileProgetto
            // 
            FileProgetto.DataPropertyName = "FileProgetto";
            FileProgetto.HeaderText = "FileProgetto";
            FileProgetto.Name = "FileProgetto";
            FileProgetto.Visible = false;
            // 
            // NomeAttivita
            // 
            NomeAttivita.DataPropertyName = "Nome";
            NomeAttivita.HeaderText = "Nome Attività";
            NomeAttivita.Name = "NomeAttivita";
            // 
            // Descrizione
            // 
            Descrizione.DataPropertyName = "Descrizione";
            Descrizione.HeaderText = "Descrizione";
            Descrizione.Name = "Descrizione";
            // 
            // DataApertura
            // 
            DataApertura.DataPropertyName = "DataApertura";
            DataApertura.HeaderText = "Aperto";
            DataApertura.Name = "DataApertura";
            // 
            // DataChiusura
            // 
            DataChiusura.DataPropertyName = "DataChiusura";
            DataChiusura.HeaderText = "Chiuso";
            DataChiusura.Name = "DataChiusura";
            // 
            // Note
            // 
            Note.DataPropertyName = "Note";
            Note.HeaderText = "Note";
            Note.Name = "Note";
            // 
            // NomeFile
            // 
            NomeFile.DataPropertyName = "NomeFile";
            NomeFile.HeaderText = "Nome File";
            NomeFile.Name = "NomeFile";
            // 
            // FileAllegato
            // 
            FileAllegato.DataPropertyName = "FileAllegato";
            FileAllegato.HeaderText = "File";
            FileAllegato.Name = "FileAllegato";
            // 
            // CmsMenu
            // 
            CmsMenu.Items.AddRange(new ToolStripItem[] { mniModifica, mniElimina });
            CmsMenu.Name = "contextMenuStrip1";
            CmsMenu.Size = new Size(122, 48);
            // 
            // mniModifica
            // 
            mniModifica.Image = Properties.Resources.modifica_uxwing;
            mniModifica.Name = "mniModifica";
            mniModifica.Size = new Size(121, 22);
            mniModifica.Text = "Modifica";
            mniModifica.Click += mniModifica_Click;
            // 
            // mniElimina
            // 
            mniElimina.Image = Properties.Resources.elimina;
            mniElimina.Name = "mniElimina";
            mniElimina.Size = new Size(121, 22);
            mniElimina.Text = "Elimina";
            mniElimina.Click += mniElimina_Click;
            // 
            // BtnInserisci
            // 
            BtnInserisci.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BtnInserisci.Image = Properties.Resources.inserisci;
            BtnInserisci.ImageAlign = ContentAlignment.MiddleLeft;
            BtnInserisci.Location = new Point(12, 654);
            BtnInserisci.Name = "BtnInserisci";
            BtnInserisci.Size = new Size(75, 23);
            BtnInserisci.TabIndex = 7;
            BtnInserisci.Text = "Inserisci";
            BtnInserisci.TextAlign = ContentAlignment.MiddleRight;
            BtnInserisci.UseVisualStyleBackColor = true;
            BtnInserisci.Click += BtnInserisci_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 498);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 7;
            label2.Text = "Nome Progetto:";
            // 
            // TxtNomeProgetto
            // 
            TxtNomeProgetto.Location = new Point(12, 516);
            TxtNomeProgetto.MaxLength = 200;
            TxtNomeProgetto.Name = "TxtNomeProgetto";
            TxtNomeProgetto.Size = new Size(424, 23);
            TxtNomeProgetto.TabIndex = 2;
            TxtNomeProgetto.Enter += txt_Enter;
            TxtNomeProgetto.Leave += txt_Leave;
            // 
            // BtnChiudi
            // 
            BtnChiudi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnChiudi.Image = Properties.Resources.Chiudi_uxwing;
            BtnChiudi.ImageAlign = ContentAlignment.MiddleLeft;
            BtnChiudi.Location = new Point(1083, 654);
            BtnChiudi.Name = "BtnChiudi";
            BtnChiudi.Size = new Size(73, 23);
            BtnChiudi.TabIndex = 10;
            BtnChiudi.Text = "Chiudi";
            BtnChiudi.TextAlign = ContentAlignment.MiddleRight;
            BtnChiudi.UseVisualStyleBackColor = true;
            BtnChiudi.Click += BtnChiudi_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(676, 497);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 10;
            label3.Text = "Note:";
            // 
            // TxtNote
            // 
            TxtNote.Location = new Point(676, 515);
            TxtNote.MaxLength = 2000;
            TxtNote.Multiline = true;
            TxtNote.Name = "TxtNote";
            TxtNote.Size = new Size(435, 69);
            TxtNote.TabIndex = 6;
            TxtNote.Enter += txt_Enter;
            TxtNote.Leave += txt_Leave;
            // 
            // TxtDescrizione
            // 
            TxtDescrizione.Location = new Point(12, 561);
            TxtDescrizione.MaxLength = 200;
            TxtDescrizione.Name = "TxtDescrizione";
            TxtDescrizione.Size = new Size(424, 23);
            TxtDescrizione.TabIndex = 3;
            TxtDescrizione.Enter += txt_Enter;
            TxtDescrizione.Leave += txt_Leave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 543);
            label4.Name = "label4";
            label4.Size = new Size(70, 15);
            label4.TabIndex = 12;
            label4.Text = "Descrizione:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(449, 496);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 14;
            label5.Text = "Apertura:";
            // 
            // dtpApertura
            // 
            dtpApertura.Format = DateTimePickerFormat.Short;
            dtpApertura.Location = new Point(453, 516);
            dtpApertura.MaxDate = new DateTime(2099, 12, 31, 0, 0, 0, 0);
            dtpApertura.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            dtpApertura.Name = "dtpApertura";
            dtpApertura.Size = new Size(200, 23);
            dtpApertura.TabIndex = 4;
            // 
            // dtpTermine
            // 
            dtpTermine.Checked = false;
            dtpTermine.Format = DateTimePickerFormat.Short;
            dtpTermine.Location = new Point(453, 561);
            dtpTermine.MaxDate = new DateTime(2099, 12, 31, 0, 0, 0, 0);
            dtpTermine.MinDate = new DateTime(1980, 1, 1, 0, 0, 0, 0);
            dtpTermine.Name = "dtpTermine";
            dtpTermine.ShowCheckBox = true;
            dtpTermine.Size = new Size(200, 23);
            dtpTermine.TabIndex = 5;
            dtpTermine.Value = new DateTime(2099, 12, 31, 0, 0, 0, 0);
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(449, 541);
            label6.Name = "label6";
            label6.Size = new Size(53, 15);
            label6.TabIndex = 16;
            label6.Text = "Termine:";
            // 
            // BtnAnnulla
            // 
            BtnAnnulla.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BtnAnnulla.Image = Properties.Resources.Annulla;
            BtnAnnulla.ImageAlign = ContentAlignment.MiddleLeft;
            BtnAnnulla.Location = new Point(174, 654);
            BtnAnnulla.Name = "BtnAnnulla";
            BtnAnnulla.Size = new Size(75, 23);
            BtnAnnulla.TabIndex = 8;
            BtnAnnulla.Text = "Annulla";
            BtnAnnulla.TextAlign = ContentAlignment.MiddleRight;
            BtnAnnulla.UseVisualStyleBackColor = true;
            BtnAnnulla.Visible = false;
            BtnAnnulla.Click += BtnAnnulla_Click;
            // 
            // BtnSalva
            // 
            BtnSalva.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BtnSalva.Image = Properties.Resources.Salva;
            BtnSalva.ImageAlign = ContentAlignment.MiddleLeft;
            BtnSalva.Location = new Point(93, 654);
            BtnSalva.Name = "BtnSalva";
            BtnSalva.Size = new Size(75, 23);
            BtnSalva.TabIndex = 9;
            BtnSalva.Text = "Salva";
            BtnSalva.UseVisualStyleBackColor = true;
            BtnSalva.Visible = false;
            BtnSalva.Click += BtnSalva_Click;
            // 
            // BtnCercaFile
            // 
            BtnCercaFile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BtnCercaFile.Location = new Point(567, 609);
            BtnCercaFile.Name = "BtnCercaFile";
            BtnCercaFile.Size = new Size(30, 29);
            BtnCercaFile.TabIndex = 19;
            BtnCercaFile.Text = "...";
            BtnCercaFile.TextAlign = ContentAlignment.TopLeft;
            BtnCercaFile.UseVisualStyleBackColor = true;
            BtnCercaFile.Click += BtnCercaFile_Click;
            // 
            // TxtPercorsoFile
            // 
            TxtPercorsoFile.Location = new Point(12, 612);
            TxtPercorsoFile.Name = "TxtPercorsoFile";
            TxtPercorsoFile.ReadOnly = true;
            TxtPercorsoFile.Size = new Size(555, 23);
            TxtPercorsoFile.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 594);
            label7.Name = "label7";
            label7.Size = new Size(134, 15);
            label7.TabIndex = 17;
            label7.Text = "Percorso e nome del file";
            // 
            // FrmGestioneProgetti
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1168, 689);
            Controls.Add(BtnCercaFile);
            Controls.Add(TxtPercorsoFile);
            Controls.Add(label7);
            Controls.Add(BtnSalva);
            Controls.Add(BtnAnnulla);
            Controls.Add(dtpTermine);
            Controls.Add(label6);
            Controls.Add(dtpApertura);
            Controls.Add(label5);
            Controls.Add(TxtDescrizione);
            Controls.Add(label4);
            Controls.Add(TxtNote);
            Controls.Add(label3);
            Controls.Add(BtnChiudi);
            Controls.Add(TxtNomeProgetto);
            Controls.Add(label2);
            Controls.Add(BtnInserisci);
            Controls.Add(dtgDatiProgetti);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmGestioneProgetti";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestione Progetti";
            Load += FrmGestioneProgetti_Load;
            ((System.ComponentModel.ISupportInitialize)dtgDatiProgetti).EndInit();
            CmsMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dtgDatiProgetti;
        private Button BtnInserisci;
        private Label label2;
        private TextBox TxtNomeProgetto;
        private Button BtnChiudi;
        private Label label3;
        private TextBox TxtNote;
        private TextBox TxtDescrizione;
        private Label label4;
        private Label label5;
        private DateTimePicker dtpApertura;
        private DateTimePicker dtpTermine;
        private Label label6;
        private Button BtnAnnulla;
        private Button BtnSalva;
        private ContextMenuStrip CmsMenu;
        private ToolStripMenuItem mniModifica;
        private ToolStripMenuItem mniElimina;
        private Button BtnCercaFile;
        private TextBox TxtPercorsoFile;
        private Label label7;
        private DataGridViewTextBoxColumn IdProgetto;
        private DataGridViewTextBoxColumn FileProgetto;
        private DataGridViewTextBoxColumn NomeAttivita;
        private DataGridViewTextBoxColumn Descrizione;
        private DataGridViewTextBoxColumn DataApertura;
        private DataGridViewTextBoxColumn DataChiusura;
        private DataGridViewTextBoxColumn Note;
        private DataGridViewTextBoxColumn NomeFile;
        private DataGridViewTextBoxColumn FileAllegato;
    }
}