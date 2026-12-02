namespace OgrenciOS
{
    partial class OdevlerForm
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
            this.components = new System.ComponentModel.Container();
            this.ustPanel = new System.Windows.Forms.Panel();
            this.ekleDugmesi = new System.Windows.Forms.Button();
            this.dersFiltresi = new System.Windows.Forms.ComboBox();
            this.gecikenRadyo = new System.Windows.Forms.RadioButton();
            this.tamamlananRadyo = new System.Windows.Forms.RadioButton();
            this.bekleyenRadyo = new System.Windows.Forms.RadioButton();
            this.tumuRadyo = new System.Windows.Forms.RadioButton();
            this.bilgiPaneli = new System.Windows.Forms.Panel();
            this.sayiEtiketi = new System.Windows.Forms.Label();
            this.seriBilgisi = new System.Windows.Forms.Label();
            this.tablo = new System.Windows.Forms.DataGridView();
            this.dersSutunu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.odevSutunu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teslimSutunu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kalanSutunu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.zorlukSutunu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bosPanel = new System.Windows.Forms.Panel();
            this.bosDugmesi = new System.Windows.Forms.Button();
            this.bosEtiketi = new System.Windows.Forms.Label();
            this.altPanel = new System.Windows.Forms.Panel();
            this.silDugmesi = new System.Windows.Forms.Button();
            this.bahaneDugmesi = new System.Windows.Forms.Button();
            this.tamamlaDugmesi = new System.Windows.Forms.Button();
            this.duzenleDugmesi = new System.Windows.Forms.Button();
            this.seritPaneli = new System.Windows.Forms.Panel();
            this.geriAlBaglantisi = new System.Windows.Forms.LinkLabel();
            this.seritEtiketi = new System.Windows.Forms.Label();
            this.seritZamanlayici = new System.Windows.Forms.Timer(this.components);
            this.konfetiZamanlayici = new System.Windows.Forms.Timer(this.components);
            this.ustPanel.SuspendLayout();
            this.bilgiPaneli.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.bosPanel.SuspendLayout();
            this.altPanel.SuspendLayout();
            this.seritPaneli.SuspendLayout();
            this.SuspendLayout();
            //
            // ustPanel
            //
            this.ustPanel.Controls.Add(this.ekleDugmesi);
            this.ustPanel.Controls.Add(this.dersFiltresi);
            this.ustPanel.Controls.Add(this.gecikenRadyo);
            this.ustPanel.Controls.Add(this.tamamlananRadyo);
            this.ustPanel.Controls.Add(this.bekleyenRadyo);
            this.ustPanel.Controls.Add(this.tumuRadyo);
            this.ustPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ustPanel.Location = new System.Drawing.Point(0, 0);
            this.ustPanel.Name = "ustPanel";
            this.ustPanel.Padding = new System.Windows.Forms.Padding(12);
            this.ustPanel.Size = new System.Drawing.Size(880, 60);
            this.ustPanel.TabIndex = 0;
            //
            // tumuRadyo
            //
            this.tumuRadyo.AutoSize = true;
            this.tumuRadyo.Location = new System.Drawing.Point(16, 18);
            this.tumuRadyo.Name = "tumuRadyo";
            this.tumuRadyo.TabIndex = 0;
            this.tumuRadyo.Text = "Tümü";
            this.tumuRadyo.CheckedChanged += new System.EventHandler(this.filtre_Degisti);
            //
            // bekleyenRadyo
            //
            this.bekleyenRadyo.AutoSize = true;
            this.bekleyenRadyo.Checked = true;
            this.bekleyenRadyo.Location = new System.Drawing.Point(90, 18);
            this.bekleyenRadyo.Name = "bekleyenRadyo";
            this.bekleyenRadyo.TabIndex = 1;
            this.bekleyenRadyo.TabStop = true;
            this.bekleyenRadyo.Text = "Bekleyen";
            this.bekleyenRadyo.CheckedChanged += new System.EventHandler(this.filtre_Degisti);
            //
            // tamamlananRadyo
            //
            this.tamamlananRadyo.AutoSize = true;
            this.tamamlananRadyo.Location = new System.Drawing.Point(186, 18);
            this.tamamlananRadyo.Name = "tamamlananRadyo";
            this.tamamlananRadyo.TabIndex = 2;
            this.tamamlananRadyo.Text = "Tamamlanan";
            this.tamamlananRadyo.CheckedChanged += new System.EventHandler(this.filtre_Degisti);
            //
            // gecikenRadyo
            //
            this.gecikenRadyo.AutoSize = true;
            this.gecikenRadyo.Location = new System.Drawing.Point(306, 18);
            this.gecikenRadyo.Name = "gecikenRadyo";
            this.gecikenRadyo.TabIndex = 3;
            this.gecikenRadyo.Text = "Geciken";
            this.gecikenRadyo.CheckedChanged += new System.EventHandler(this.filtre_Degisti);
            //
            // dersFiltresi
            //
            this.dersFiltresi.AccessibleName = "Ders filtresi";
            this.dersFiltresi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dersFiltresi.Location = new System.Drawing.Point(400, 16);
            this.dersFiltresi.Name = "dersFiltresi";
            this.dersFiltresi.Size = new System.Drawing.Size(200, 25);
            this.dersFiltresi.TabIndex = 4;
            this.dersFiltresi.SelectedIndexChanged += new System.EventHandler(this.filtre_Degisti);
            //
            // ekleDugmesi
            //
            this.ekleDugmesi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ekleDugmesi.Location = new System.Drawing.Point(714, 12);
            this.ekleDugmesi.Name = "ekleDugmesi";
            this.ekleDugmesi.Size = new System.Drawing.Size(150, 36);
            this.ekleDugmesi.TabIndex = 5;
            this.ekleDugmesi.Text = "+ Ödev ekle";
            this.ekleDugmesi.Click += new System.EventHandler(this.ekleDugmesi_Click);
            //
            // bilgiPaneli
            //
            this.bilgiPaneli.Controls.Add(this.sayiEtiketi);
            this.bilgiPaneli.Controls.Add(this.seriBilgisi);
            this.bilgiPaneli.Dock = System.Windows.Forms.DockStyle.Top;
            this.bilgiPaneli.Location = new System.Drawing.Point(0, 60);
            this.bilgiPaneli.Name = "bilgiPaneli";
            this.bilgiPaneli.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.bilgiPaneli.Size = new System.Drawing.Size(880, 30);
            this.bilgiPaneli.TabIndex = 1;
            //
            // seriBilgisi
            //
            this.seriBilgisi.Dock = System.Windows.Forms.DockStyle.Left;
            this.seriBilgisi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.seriBilgisi.Location = new System.Drawing.Point(16, 0);
            this.seriBilgisi.Name = "seriBilgisi";
            this.seriBilgisi.Size = new System.Drawing.Size(300, 30);
            this.seriBilgisi.TabIndex = 0;
            this.seriBilgisi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // sayiEtiketi
            //
            this.sayiEtiketi.Dock = System.Windows.Forms.DockStyle.Right;
            this.sayiEtiketi.Location = new System.Drawing.Point(564, 0);
            this.sayiEtiketi.Name = "sayiEtiketi";
            this.sayiEtiketi.Size = new System.Drawing.Size(300, 30);
            this.sayiEtiketi.TabIndex = 1;
            this.sayiEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // tablo
            //
            this.tablo.AllowUserToAddRows = false;
            this.tablo.AllowUserToDeleteRows = false;
            this.tablo.AllowUserToResizeRows = false;
            this.tablo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablo.ColumnHeadersHeight = 36;
            this.tablo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dersSutunu,
            this.odevSutunu,
            this.teslimSutunu,
            this.kalanSutunu,
            this.zorlukSutunu});
            this.tablo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablo.Location = new System.Drawing.Point(0, 90);
            this.tablo.MultiSelect = false;
            this.tablo.Name = "tablo";
            this.tablo.ReadOnly = true;
            this.tablo.RowHeadersVisible = false;
            this.tablo.RowTemplate.Height = 34;
            this.tablo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablo.Size = new System.Drawing.Size(880, 334);
            this.tablo.TabIndex = 2;
            this.tablo.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tablo_CellDoubleClick);
            this.tablo.SelectionChanged += new System.EventHandler(this.tablo_SelectionChanged);
            //
            // dersSutunu
            //
            this.dersSutunu.FillWeight = 18F;
            this.dersSutunu.HeaderText = "Ders";
            this.dersSutunu.Name = "dersSutunu";
            this.dersSutunu.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // odevSutunu
            //
            this.odevSutunu.FillWeight = 40F;
            this.odevSutunu.HeaderText = "Ödev";
            this.odevSutunu.Name = "odevSutunu";
            this.odevSutunu.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // teslimSutunu
            //
            this.teslimSutunu.FillWeight = 18F;
            this.teslimSutunu.HeaderText = "Son teslim ▲";
            this.teslimSutunu.Name = "teslimSutunu";
            this.teslimSutunu.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // kalanSutunu
            //
            this.kalanSutunu.FillWeight = 16F;
            this.kalanSutunu.HeaderText = "Kalan";
            this.kalanSutunu.Name = "kalanSutunu";
            this.kalanSutunu.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // zorlukSutunu
            //
            this.zorlukSutunu.FillWeight = 8F;
            this.zorlukSutunu.HeaderText = "Zorluk";
            this.zorlukSutunu.Name = "zorlukSutunu";
            this.zorlukSutunu.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // bosPanel
            //
            this.bosPanel.Controls.Add(this.bosDugmesi);
            this.bosPanel.Controls.Add(this.bosEtiketi);
            this.bosPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bosPanel.Location = new System.Drawing.Point(0, 90);
            this.bosPanel.Name = "bosPanel";
            this.bosPanel.Size = new System.Drawing.Size(880, 334);
            this.bosPanel.TabIndex = 3;
            this.bosPanel.Visible = false;
            //
            // bosEtiketi
            //
            this.bosEtiketi.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.bosEtiketi.Location = new System.Drawing.Point(0, 100);
            this.bosEtiketi.Name = "bosEtiketi";
            this.bosEtiketi.Size = new System.Drawing.Size(880, 40);
            this.bosEtiketi.TabIndex = 0;
            this.bosEtiketi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.bosEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // bosDugmesi
            //
            this.bosDugmesi.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.bosDugmesi.Location = new System.Drawing.Point(345, 150);
            this.bosDugmesi.Name = "bosDugmesi";
            this.bosDugmesi.Size = new System.Drawing.Size(190, 38);
            this.bosDugmesi.TabIndex = 1;
            this.bosDugmesi.Click += new System.EventHandler(this.bosDugmesi_Click);
            //
            // altPanel
            //
            this.altPanel.Controls.Add(this.silDugmesi);
            this.altPanel.Controls.Add(this.bahaneDugmesi);
            this.altPanel.Controls.Add(this.tamamlaDugmesi);
            this.altPanel.Controls.Add(this.duzenleDugmesi);
            this.altPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.altPanel.Location = new System.Drawing.Point(0, 424);
            this.altPanel.Name = "altPanel";
            this.altPanel.Size = new System.Drawing.Size(880, 60);
            this.altPanel.TabIndex = 4;
            //
            // duzenleDugmesi
            //
            this.duzenleDugmesi.Location = new System.Drawing.Point(16, 12);
            this.duzenleDugmesi.Name = "duzenleDugmesi";
            this.duzenleDugmesi.Size = new System.Drawing.Size(120, 36);
            this.duzenleDugmesi.TabIndex = 0;
            this.duzenleDugmesi.Text = "Düzenle";
            this.duzenleDugmesi.Click += new System.EventHandler(this.duzenleDugmesi_Click);
            //
            // tamamlaDugmesi
            //
            this.tamamlaDugmesi.Location = new System.Drawing.Point(146, 12);
            this.tamamlaDugmesi.Name = "tamamlaDugmesi";
            this.tamamlaDugmesi.Size = new System.Drawing.Size(170, 36);
            this.tamamlaDugmesi.TabIndex = 1;
            this.tamamlaDugmesi.Text = "✔ Tamamlandı";
            this.tamamlaDugmesi.Click += new System.EventHandler(this.tamamlaDugmesi_Click);
            //
            // bahaneDugmesi
            //
            this.bahaneDugmesi.Location = new System.Drawing.Point(326, 12);
            this.bahaneDugmesi.Name = "bahaneDugmesi";
            this.bahaneDugmesi.Size = new System.Drawing.Size(150, 36);
            this.bahaneDugmesi.TabIndex = 2;
            this.bahaneDugmesi.Text = "🙈 Bahane bul";
            this.bahaneDugmesi.Click += new System.EventHandler(this.bahaneDugmesi_Click);
            //
            // silDugmesi
            //
            this.silDugmesi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.silDugmesi.Location = new System.Drawing.Point(744, 12);
            this.silDugmesi.Name = "silDugmesi";
            this.silDugmesi.Size = new System.Drawing.Size(120, 36);
            this.silDugmesi.TabIndex = 3;
            this.silDugmesi.Tag = "sabit";
            this.silDugmesi.Text = "Sil";
            this.silDugmesi.Click += new System.EventHandler(this.silDugmesi_Click);
            //
            // seritPaneli
            //
            this.seritPaneli.Controls.Add(this.geriAlBaglantisi);
            this.seritPaneli.Controls.Add(this.seritEtiketi);
            this.seritPaneli.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.seritPaneli.Location = new System.Drawing.Point(0, 484);
            this.seritPaneli.Name = "seritPaneli";
            this.seritPaneli.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.seritPaneli.Size = new System.Drawing.Size(880, 36);
            this.seritPaneli.TabIndex = 5;
            this.seritPaneli.Tag = "sabit";
            this.seritPaneli.Visible = false;
            //
            // seritEtiketi
            //
            this.seritEtiketi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seritEtiketi.Location = new System.Drawing.Point(16, 0);
            this.seritEtiketi.Name = "seritEtiketi";
            this.seritEtiketi.Size = new System.Drawing.Size(768, 36);
            this.seritEtiketi.TabIndex = 0;
            this.seritEtiketi.Tag = "sabit";
            this.seritEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // geriAlBaglantisi
            //
            this.geriAlBaglantisi.Dock = System.Windows.Forms.DockStyle.Right;
            this.geriAlBaglantisi.Location = new System.Drawing.Point(784, 0);
            this.geriAlBaglantisi.Name = "geriAlBaglantisi";
            this.geriAlBaglantisi.Size = new System.Drawing.Size(80, 36);
            this.geriAlBaglantisi.TabIndex = 1;
            this.geriAlBaglantisi.TabStop = true;
            this.geriAlBaglantisi.Tag = "sabit";
            this.geriAlBaglantisi.Text = "Geri al";
            this.geriAlBaglantisi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.geriAlBaglantisi.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.geriAlBaglantisi_LinkClicked);
            //
            // seritZamanlayici
            //
            this.seritZamanlayici.Interval = 6000;
            this.seritZamanlayici.Tick += new System.EventHandler(this.seritZamanlayici_Tick);
            //
            // konfetiZamanlayici
            //
            this.konfetiZamanlayici.Interval = 30;
            this.konfetiZamanlayici.Tick += new System.EventHandler(this.konfetiZamanlayici_Tick);
            //
            // OdevlerForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 520);
            this.Controls.Add(this.tablo);
            this.Controls.Add(this.bosPanel);
            this.Controls.Add(this.bilgiPaneli);
            this.Controls.Add(this.ustPanel);
            this.Controls.Add(this.altPanel);
            this.Controls.Add(this.seritPaneli);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(760, 420);
            this.Name = "OdevlerForm";
            this.Text = "Ödevler";
            this.Load += new System.EventHandler(this.OdevlerForm_Load);
            this.ustPanel.ResumeLayout(false);
            this.ustPanel.PerformLayout();
            this.bilgiPaneli.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            this.bosPanel.ResumeLayout(false);
            this.altPanel.ResumeLayout(false);
            this.seritPaneli.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel ustPanel;
        private System.Windows.Forms.Button ekleDugmesi;
        private System.Windows.Forms.ComboBox dersFiltresi;
        private System.Windows.Forms.RadioButton gecikenRadyo;
        private System.Windows.Forms.RadioButton tamamlananRadyo;
        private System.Windows.Forms.RadioButton bekleyenRadyo;
        private System.Windows.Forms.RadioButton tumuRadyo;
        private System.Windows.Forms.Panel bilgiPaneli;
        private System.Windows.Forms.Label sayiEtiketi;
        private System.Windows.Forms.Label seriBilgisi;
        private System.Windows.Forms.DataGridView tablo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dersSutunu;
        private System.Windows.Forms.DataGridViewTextBoxColumn odevSutunu;
        private System.Windows.Forms.DataGridViewTextBoxColumn teslimSutunu;
        private System.Windows.Forms.DataGridViewTextBoxColumn kalanSutunu;
        private System.Windows.Forms.DataGridViewTextBoxColumn zorlukSutunu;
        private System.Windows.Forms.Panel bosPanel;
        private System.Windows.Forms.Button bosDugmesi;
        private System.Windows.Forms.Label bosEtiketi;
        private System.Windows.Forms.Panel altPanel;
        private System.Windows.Forms.Button silDugmesi;
        private System.Windows.Forms.Button bahaneDugmesi;
        private System.Windows.Forms.Button tamamlaDugmesi;
        private System.Windows.Forms.Button duzenleDugmesi;
        private System.Windows.Forms.Panel seritPaneli;
        private System.Windows.Forms.LinkLabel geriAlBaglantisi;
        private System.Windows.Forms.Label seritEtiketi;
        private System.Windows.Forms.Timer seritZamanlayici;
        private System.Windows.Forms.Timer konfetiZamanlayici;
    }
}
