namespace Formica
{
    partial class FrmAgenda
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAgenda));
            BtnChiudi = new Button();
            label1 = new Label();
            dtgDatiAgenda = new DataGridView();
            IdAgenda = new DataGridViewTextBoxColumn();
            Note = new DataGridViewTextBoxColumn();
            DataEvento = new DataGridViewTextBoxColumn();
            Giorno = new Label();
            label3 = new Label();
            dtpData = new DateTimePicker();
            TxtNote = new TextBox();
            BtnInserisci = new Button();
            BtnSalva = new Button();
            BtnAnnulla = new Button();
            CmsMenu = new ContextMenuStrip(components);
            mniElimina = new ToolStripMenuItem();
            MniModifica = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dtgDatiAgenda).BeginInit();
            CmsMenu.SuspendLayout();
            SuspendLayout();
            // 
            // BtnChiudi
            // 
            BtnChiudi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnChiudi.Image = Properties.Resources.Chiudi_uxwing;
            BtnChiudi.ImageAlign = ContentAlignment.MiddleLeft;
            BtnChiudi.Location = new Point(739, 594);
            BtnChiudi.Name = "BtnChiudi";
            BtnChiudi.Size = new Size(75, 23);
            BtnChiudi.TabIndex = 6;
            BtnChiudi.Text = "Chiudi";
            BtnChiudi.TextAlign = ContentAlignment.MiddleRight;
            BtnChiudi.UseVisualStyleBackColor = true;
            BtnChiudi.Click += BtnChiudi_Click;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.Highlight;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(826, 22);
            label1.TabIndex = 6;
            label1.Text = "Formica - Gestione Agenda";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // dtgDatiAgenda
            // 
            dtgDatiAgenda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgDatiAgenda.Columns.AddRange(new DataGridViewColumn[] { IdAgenda, Note, DataEvento });
            dtgDatiAgenda.Dock = DockStyle.Top;
            dtgDatiAgenda.Location = new Point(0, 22);
            dtgDatiAgenda.Name = "dtgDatiAgenda";
            dtgDatiAgenda.Size = new Size(826, 341);
            dtgDatiAgenda.TabIndex = 7;
            dtgDatiAgenda.CellMouseDown += dtgDatiAgenda_CellMouseDown;
            // 
            // IdAgenda
            // 
            IdAgenda.DataPropertyName = "IdAgenda";
            IdAgenda.HeaderText = "IdAgenda";
            IdAgenda.Name = "IdAgenda";
            IdAgenda.Visible = false;
            // 
            // Note
            // 
            Note.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Note.DataPropertyName = "Note";
            Note.HeaderText = "Note";
            Note.Name = "Note";
            Note.Width = 300;
            // 
            // DataEvento
            // 
            DataEvento.DataPropertyName = "DataEvento";
            DataEvento.HeaderText = "Data";
            DataEvento.Name = "DataEvento";
            DataEvento.Width = 150;
            // 
            // Giorno
            // 
            Giorno.AutoSize = true;
            Giorno.Location = new Point(415, 373);
            Giorno.Name = "Giorno";
            Giorno.Size = new Size(34, 15);
            Giorno.TabIndex = 8;
            Giorno.Text = "Data:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 373);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 9;
            label3.Text = "Note:";
            // 
            // dtpData
            // 
            dtpData.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpData.Format = DateTimePickerFormat.Custom;
            dtpData.Location = new Point(419, 393);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(362, 23);
            dtpData.TabIndex = 2;
            // 
            // TxtNote
            // 
            TxtNote.Location = new Point(0, 393);
            TxtNote.MaxLength = 2000;
            TxtNote.Multiline = true;
            TxtNote.Name = "TxtNote";
            TxtNote.Size = new Size(413, 108);
            TxtNote.TabIndex = 1;
            TxtNote.Enter += txt_Enter;
            TxtNote.Leave += txt_Leave;
            // 
            // BtnInserisci
            // 
            BtnInserisci.Image = Properties.Resources.inserisci;
            BtnInserisci.ImageAlign = ContentAlignment.MiddleLeft;
            BtnInserisci.Location = new Point(14, 591);
            BtnInserisci.Name = "BtnInserisci";
            BtnInserisci.Size = new Size(75, 23);
            BtnInserisci.TabIndex = 3;
            BtnInserisci.Text = "Nuovo";
            BtnInserisci.TextAlign = ContentAlignment.MiddleRight;
            BtnInserisci.UseVisualStyleBackColor = true;
            BtnInserisci.Click += BtnInserisci_Click;
            // 
            // BtnSalva
            // 
            BtnSalva.Image = Properties.Resources.Salva;
            BtnSalva.ImageAlign = ContentAlignment.MiddleLeft;
            BtnSalva.Location = new Point(95, 591);
            BtnSalva.Name = "BtnSalva";
            BtnSalva.Size = new Size(75, 23);
            BtnSalva.TabIndex = 4;
            BtnSalva.Text = "Salva";
            BtnSalva.UseVisualStyleBackColor = true;
            BtnSalva.Visible = false;
            BtnSalva.Click += BtnSalva_Click;
            // 
            // BtnAnnulla
            // 
            BtnAnnulla.Image = Properties.Resources.Annulla;
            BtnAnnulla.ImageAlign = ContentAlignment.MiddleLeft;
            BtnAnnulla.Location = new Point(176, 591);
            BtnAnnulla.Name = "BtnAnnulla";
            BtnAnnulla.Size = new Size(75, 23);
            BtnAnnulla.TabIndex = 5;
            BtnAnnulla.Text = "Annulla";
            BtnAnnulla.TextAlign = ContentAlignment.MiddleRight;
            BtnAnnulla.UseVisualStyleBackColor = true;
            BtnAnnulla.Visible = false;
            BtnAnnulla.Click += BtnAnnulla_Click;
            // 
            // CmsMenu
            // 
            CmsMenu.Items.AddRange(new ToolStripItem[] { mniElimina, MniModifica });
            CmsMenu.Name = "cmsMenu";
            CmsMenu.Size = new Size(122, 48);
            // 
            // mniElimina
            // 
            mniElimina.Image = Properties.Resources.elimina;
            mniElimina.Name = "mniElimina";
            mniElimina.Size = new Size(121, 22);
            mniElimina.Text = "Elimina";
            mniElimina.Click += mniElimina_Click;
            // 
            // MniModifica
            // 
            MniModifica.Image = Properties.Resources.modifica_uxwing;
            MniModifica.Name = "MniModifica";
            MniModifica.Size = new Size(121, 22);
            MniModifica.Text = "Modifica";
            MniModifica.Click += MniModifica_Click;
            // 
            // FrmAgenda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(826, 629);
            Controls.Add(BtnAnnulla);
            Controls.Add(BtnSalva);
            Controls.Add(BtnInserisci);
            Controls.Add(TxtNote);
            Controls.Add(dtpData);
            Controls.Add(label3);
            Controls.Add(Giorno);
            Controls.Add(dtgDatiAgenda);
            Controls.Add(label1);
            Controls.Add(BtnChiudi);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAgenda";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestione Agenda";
            Load += FrmAgenda_Load;
            ((System.ComponentModel.ISupportInitialize)dtgDatiAgenda).EndInit();
            CmsMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnChiudi;
        private Label label1;
        private DataGridView dtgDatiAgenda;
        private Label Giorno;
        private Label label3;
        private DateTimePicker dtpData;
        private TextBox TxtNote;
        private Button BtnInserisci;
        private Button BtnSalva;
        private Button BtnAnnulla;
        private ContextMenuStrip CmsMenu;
        private ToolStripMenuItem mniElimina;
        private ToolStripMenuItem MniModifica;
        private DataGridViewTextBoxColumn IdAgenda;
        private DataGridViewTextBoxColumn Note;
        private DataGridViewTextBoxColumn DataEvento;
    }
}