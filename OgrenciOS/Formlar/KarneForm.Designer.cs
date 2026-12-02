namespace OgrenciOS
{
    partial class KarneForm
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
            this.girisPaneli = new System.Windows.Forms.Panel();
            this.durumEtiketi = new System.Windows.Forms.Label();
            this.eokulDugmesi = new System.Windows.Forms.Button();
            this.silDugmesi = new System.Windows.Forms.Button();
            this.duzenleDugmesi = new System.Windows.Forms.Button();
            this.kaydetDugmesi = new System.Windows.Forms.Button();
            this.notKutusu = new System.Windows.Forms.TextBox();
            this.notEtiketi = new System.Windows.Forms.Label();
            this.turPaneli = new System.Windows.Forms.Panel();
            this.p2Radyo = new System.Windows.Forms.RadioButton();
            this.p1Radyo = new System.Windows.Forms.RadioButton();
            this.y2Radyo = new System.Windows.Forms.RadioButton();
            this.y1Radyo = new System.Windows.Forms.RadioButton();
            this.turEtiketi = new System.Windows.Forms.Label();
            this.donemPaneli = new System.Windows.Forms.Panel();
            this.donem2Radyo = new System.Windows.Forms.RadioButton();
            this.donem1Radyo = new System.Windows.Forms.RadioButton();
            this.krediKutusu = new System.Windows.Forms.NumericUpDown();
            this.krediEtiketi = new System.Windows.Forms.Label();
            this.dersKutusu = new System.Windows.Forms.ComboBox();
            this.dersEtiketi = new System.Windows.Forms.Label();
            this.tablo = new System.Windows.Forms.DataGridView();
            this.bosEtiketi = new System.Windows.Forms.Label();
            this.ozetPaneli = new System.Windows.Forms.Panel();
            this.uyariEtiketi = new System.Windows.Forms.Label();
            this.sinifEtiketi = new System.Windows.Forms.Label();
            this.gerekenEtiketi = new System.Windows.Forms.Label();
            this.hedefDonemKutusu = new System.Windows.Forms.ComboBox();
            this.hedefKutusu = new System.Windows.Forms.ComboBox();
            this.hedefEtiketi = new System.Windows.Forms.Label();
            this.ozetEtiketi = new System.Windows.Forms.Label();
            this.hataSaglayici = new System.Windows.Forms.ErrorProvider(this.components);
            this.girisPaneli.SuspendLayout();
            this.turPaneli.SuspendLayout();
            this.donemPaneli.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.krediKutusu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.ozetPaneli.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hataSaglayici)).BeginInit();
            this.SuspendLayout();
            //
            // girisPaneli
            //
            this.girisPaneli.Controls.Add(this.durumEtiketi);
            this.girisPaneli.Controls.Add(this.eokulDugmesi);
            this.girisPaneli.Controls.Add(this.silDugmesi);
            this.girisPaneli.Controls.Add(this.duzenleDugmesi);
            this.girisPaneli.Controls.Add(this.kaydetDugmesi);
            this.girisPaneli.Controls.Add(this.notKutusu);
            this.girisPaneli.Controls.Add(this.notEtiketi);
            this.girisPaneli.Controls.Add(this.turPaneli);
            this.girisPaneli.Controls.Add(this.turEtiketi);
            this.girisPaneli.Controls.Add(this.donemPaneli);
            this.girisPaneli.Controls.Add(this.krediKutusu);
            this.girisPaneli.Controls.Add(this.krediEtiketi);
            this.girisPaneli.Controls.Add(this.dersKutusu);
            this.girisPaneli.Controls.Add(this.dersEtiketi);
            this.girisPaneli.Dock = System.Windows.Forms.DockStyle.Top;
            this.girisPaneli.Location = new System.Drawing.Point(0, 0);
            this.girisPaneli.Name = "girisPaneli";
            this.girisPaneli.Size = new System.Drawing.Size(1000, 128);
            this.girisPaneli.TabIndex = 0;
            //
            // dersEtiketi
            //
            this.dersEtiketi.AutoSize = true;
            this.dersEtiketi.Location = new System.Drawing.Point(16, 20);
            this.dersEtiketi.Name = "dersEtiketi";
            this.dersEtiketi.TabIndex = 0;
            this.dersEtiketi.Text = "Ders";
            //
            // dersKutusu
            //
            this.dersKutusu.Location = new System.Drawing.Point(70, 16);
            this.dersKutusu.Name = "dersKutusu";
            this.dersKutusu.Size = new System.Drawing.Size(230, 25);
            this.dersKutusu.TabIndex = 1;
            this.dersKutusu.SelectedIndexChanged += new System.EventHandler(this.dersKutusu_SelectedIndexChanged);
            //
            // krediEtiketi
            //
            this.krediEtiketi.AutoSize = true;
            this.krediEtiketi.Location = new System.Drawing.Point(320, 20);
            this.krediEtiketi.Name = "krediEtiketi";
            this.krediEtiketi.TabIndex = 2;
            this.krediEtiketi.Text = "Kredi";
            //
            // krediKutusu
            //
            this.krediKutusu.AccessibleName = "Kredi (haftalık ders saati)";
            this.krediKutusu.Location = new System.Drawing.Point(368, 16);
            this.krediKutusu.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            this.krediKutusu.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.krediKutusu.Name = "krediKutusu";
            this.krediKutusu.Size = new System.Drawing.Size(60, 25);
            this.krediKutusu.TabIndex = 3;
            this.krediKutusu.Value = new decimal(new int[] { 4, 0, 0, 0 });
            //
            // donemPaneli
            //
            this.donemPaneli.Controls.Add(this.donem2Radyo);
            this.donemPaneli.Controls.Add(this.donem1Radyo);
            this.donemPaneli.Location = new System.Drawing.Point(450, 12);
            this.donemPaneli.Name = "donemPaneli";
            this.donemPaneli.Size = new System.Drawing.Size(240, 32);
            this.donemPaneli.TabIndex = 4;
            //
            // donem1Radyo
            //
            this.donem1Radyo.AutoSize = true;
            this.donem1Radyo.Checked = true;
            this.donem1Radyo.Location = new System.Drawing.Point(4, 6);
            this.donem1Radyo.Name = "donem1Radyo";
            this.donem1Radyo.TabIndex = 0;
            this.donem1Radyo.TabStop = true;
            this.donem1Radyo.Text = "1. Dönem";
            this.donem1Radyo.CheckedChanged += new System.EventHandler(this.secim_Degisti);
            //
            // donem2Radyo
            //
            this.donem2Radyo.AutoSize = true;
            this.donem2Radyo.Location = new System.Drawing.Point(110, 6);
            this.donem2Radyo.Name = "donem2Radyo";
            this.donem2Radyo.TabIndex = 1;
            this.donem2Radyo.Text = "2. Dönem";
            this.donem2Radyo.CheckedChanged += new System.EventHandler(this.secim_Degisti);
            //
            // turEtiketi
            //
            this.turEtiketi.AutoSize = true;
            this.turEtiketi.Location = new System.Drawing.Point(16, 62);
            this.turEtiketi.Name = "turEtiketi";
            this.turEtiketi.TabIndex = 5;
            this.turEtiketi.Text = "Hangi not?";
            //
            // turPaneli
            //
            this.turPaneli.Controls.Add(this.p2Radyo);
            this.turPaneli.Controls.Add(this.p1Radyo);
            this.turPaneli.Controls.Add(this.y2Radyo);
            this.turPaneli.Controls.Add(this.y1Radyo);
            this.turPaneli.Location = new System.Drawing.Point(100, 54);
            this.turPaneli.Name = "turPaneli";
            this.turPaneli.Size = new System.Drawing.Size(330, 32);
            this.turPaneli.TabIndex = 6;
            //
            // y1Radyo
            //
            this.y1Radyo.AutoSize = true;
            this.y1Radyo.Checked = true;
            this.y1Radyo.Location = new System.Drawing.Point(4, 6);
            this.y1Radyo.Name = "y1Radyo";
            this.y1Radyo.TabIndex = 0;
            this.y1Radyo.TabStop = true;
            this.y1Radyo.Text = "1. Yazılı";
            this.y1Radyo.CheckedChanged += new System.EventHandler(this.secim_Degisti);
            //
            // y2Radyo
            //
            this.y2Radyo.AutoSize = true;
            this.y2Radyo.Location = new System.Drawing.Point(84, 6);
            this.y2Radyo.Name = "y2Radyo";
            this.y2Radyo.TabIndex = 1;
            this.y2Radyo.Text = "2. Yazılı";
            this.y2Radyo.CheckedChanged += new System.EventHandler(this.secim_Degisti);
            //
            // p1Radyo
            //
            this.p1Radyo.AutoSize = true;
            this.p1Radyo.Location = new System.Drawing.Point(164, 6);
            this.p1Radyo.Name = "p1Radyo";
            this.p1Radyo.TabIndex = 2;
            this.p1Radyo.Text = "1. Perf.";
            this.p1Radyo.CheckedChanged += new System.EventHandler(this.secim_Degisti);
            //
            // p2Radyo
            //
            this.p2Radyo.AutoSize = true;
            this.p2Radyo.Location = new System.Drawing.Point(244, 6);
            this.p2Radyo.Name = "p2Radyo";
            this.p2Radyo.TabIndex = 3;
            this.p2Radyo.Text = "2. Perf.";
            this.p2Radyo.CheckedChanged += new System.EventHandler(this.secim_Degisti);
            //
            // notEtiketi
            //
            this.notEtiketi.AutoSize = true;
            this.notEtiketi.Location = new System.Drawing.Point(450, 62);
            this.notEtiketi.Name = "notEtiketi";
            this.notEtiketi.TabIndex = 7;
            this.notEtiketi.Text = "Notun";
            //
            // notKutusu
            //
            this.notKutusu.Location = new System.Drawing.Point(504, 58);
            this.notKutusu.MaxLength = 3;
            this.notKutusu.Name = "notKutusu";
            this.notKutusu.Size = new System.Drawing.Size(60, 25);
            this.notKutusu.TabIndex = 8;
            //
            // kaydetDugmesi
            //
            this.kaydetDugmesi.Location = new System.Drawing.Point(590, 54);
            this.kaydetDugmesi.Name = "kaydetDugmesi";
            this.kaydetDugmesi.Size = new System.Drawing.Size(120, 34);
            this.kaydetDugmesi.TabIndex = 9;
            this.kaydetDugmesi.Text = "Notu kaydet";
            this.kaydetDugmesi.Click += new System.EventHandler(this.kaydetDugmesi_Click);
            //
            // duzenleDugmesi
            //
            this.duzenleDugmesi.Location = new System.Drawing.Point(718, 54);
            this.duzenleDugmesi.Name = "duzenleDugmesi";
            this.duzenleDugmesi.Size = new System.Drawing.Size(100, 34);
            this.duzenleDugmesi.TabIndex = 10;
            this.duzenleDugmesi.Text = "Düzenle";
            this.duzenleDugmesi.Click += new System.EventHandler(this.duzenleDugmesi_Click);
            //
            // silDugmesi
            //
            this.silDugmesi.Location = new System.Drawing.Point(826, 54);
            this.silDugmesi.Name = "silDugmesi";
            this.silDugmesi.Size = new System.Drawing.Size(100, 34);
            this.silDugmesi.TabIndex = 11;
            this.silDugmesi.Tag = "sabit";
            this.silDugmesi.Text = "Dersi sil";
            this.silDugmesi.Click += new System.EventHandler(this.silDugmesi_Click);
            //
            // eokulDugmesi
            //
            this.eokulDugmesi.Location = new System.Drawing.Point(790, 10);
            this.eokulDugmesi.Name = "eokulDugmesi";
            this.eokulDugmesi.Size = new System.Drawing.Size(136, 34);
            this.eokulDugmesi.TabIndex = 12;
            this.eokulDugmesi.Text = "e-Okul\'u aç ↗";
            this.eokulDugmesi.Click += new System.EventHandler(this.eokulDugmesi_Click);
            //
            // durumEtiketi
            //
            this.durumEtiketi.Location = new System.Drawing.Point(16, 96);
            this.durumEtiketi.Name = "durumEtiketi";
            this.durumEtiketi.Size = new System.Drawing.Size(900, 24);
            this.durumEtiketi.TabIndex = 13;
            //
            // tablo
            //
            this.tablo.AllowUserToAddRows = false;
            this.tablo.AllowUserToDeleteRows = false;
            this.tablo.AllowUserToResizeRows = false;
            this.tablo.ColumnHeadersHeight = 36;
            this.tablo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablo.Location = new System.Drawing.Point(0, 128);
            this.tablo.MultiSelect = false;
            this.tablo.Name = "tablo";
            this.tablo.ReadOnly = true;
            this.tablo.RowHeadersVisible = false;
            this.tablo.RowTemplate.Height = 32;
            this.tablo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablo.Size = new System.Drawing.Size(1000, 340);
            this.tablo.TabIndex = 1;
            this.tablo.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tablo_CellDoubleClick);
            //
            // bosEtiketi
            //
            this.bosEtiketi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bosEtiketi.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.bosEtiketi.Location = new System.Drawing.Point(0, 128);
            this.bosEtiketi.Name = "bosEtiketi";
            this.bosEtiketi.Size = new System.Drawing.Size(1000, 340);
            this.bosEtiketi.TabIndex = 2;
            this.bosEtiketi.Text = "Henüz ders yok. Yukarıya ders adını ve kredisini yazıp \"Notu kaydet\"e bas.";
            this.bosEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bosEtiketi.Visible = false;
            //
            // ozetPaneli
            //
            this.ozetPaneli.Controls.Add(this.uyariEtiketi);
            this.ozetPaneli.Controls.Add(this.sinifEtiketi);
            this.ozetPaneli.Controls.Add(this.gerekenEtiketi);
            this.ozetPaneli.Controls.Add(this.hedefDonemKutusu);
            this.ozetPaneli.Controls.Add(this.hedefKutusu);
            this.ozetPaneli.Controls.Add(this.hedefEtiketi);
            this.ozetPaneli.Controls.Add(this.ozetEtiketi);
            this.ozetPaneli.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ozetPaneli.Location = new System.Drawing.Point(0, 468);
            this.ozetPaneli.Name = "ozetPaneli";
            this.ozetPaneli.Size = new System.Drawing.Size(1000, 152);
            this.ozetPaneli.TabIndex = 3;
            //
            // ozetEtiketi
            //
            this.ozetEtiketi.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.ozetEtiketi.Location = new System.Drawing.Point(16, 10);
            this.ozetEtiketi.Name = "ozetEtiketi";
            this.ozetEtiketi.Size = new System.Drawing.Size(960, 26);
            this.ozetEtiketi.TabIndex = 0;
            //
            // hedefEtiketi
            //
            this.hedefEtiketi.AutoSize = true;
            this.hedefEtiketi.Location = new System.Drawing.Point(16, 48);
            this.hedefEtiketi.Name = "hedefEtiketi";
            this.hedefEtiketi.TabIndex = 1;
            this.hedefEtiketi.Text = "Hedef";
            //
            // hedefKutusu
            //
            this.hedefKutusu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.hedefKutusu.Items.AddRange(new object[] { "Teşekkür", "Takdir" });
            this.hedefKutusu.Location = new System.Drawing.Point(70, 44);
            this.hedefKutusu.Name = "hedefKutusu";
            this.hedefKutusu.Size = new System.Drawing.Size(110, 25);
            this.hedefKutusu.TabIndex = 2;
            this.hedefKutusu.SelectedIndexChanged += new System.EventHandler(this.hedef_Degisti);
            //
            // hedefDonemKutusu
            //
            this.hedefDonemKutusu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.hedefDonemKutusu.Items.AddRange(new object[] { "1. Dönem", "2. Dönem" });
            this.hedefDonemKutusu.Location = new System.Drawing.Point(190, 44);
            this.hedefDonemKutusu.Name = "hedefDonemKutusu";
            this.hedefDonemKutusu.Size = new System.Drawing.Size(110, 25);
            this.hedefDonemKutusu.TabIndex = 3;
            this.hedefDonemKutusu.SelectedIndexChanged += new System.EventHandler(this.hedef_Degisti);
            //
            // gerekenEtiketi
            //
            this.gerekenEtiketi.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.gerekenEtiketi.Location = new System.Drawing.Point(314, 44);
            this.gerekenEtiketi.Name = "gerekenEtiketi";
            this.gerekenEtiketi.Size = new System.Drawing.Size(660, 26);
            this.gerekenEtiketi.TabIndex = 4;
            //
            // sinifEtiketi
            //
            this.sinifEtiketi.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.sinifEtiketi.Location = new System.Drawing.Point(16, 82);
            this.sinifEtiketi.Name = "sinifEtiketi";
            this.sinifEtiketi.Size = new System.Drawing.Size(960, 26);
            this.sinifEtiketi.TabIndex = 5;
            this.sinifEtiketi.Tag = "sabit";
            //
            // uyariEtiketi
            //
            this.uyariEtiketi.Location = new System.Drawing.Point(16, 116);
            this.uyariEtiketi.Name = "uyariEtiketi";
            this.uyariEtiketi.Size = new System.Drawing.Size(960, 24);
            this.uyariEtiketi.TabIndex = 6;
            this.uyariEtiketi.Tag = "sabit";
            this.uyariEtiketi.Text = "⚠ Takdir/teşekkür için davranış ve devamsızlık şartı da var, program bunu bilemez.";
            //
            // hataSaglayici
            //
            this.hataSaglayici.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.hataSaglayici.ContainerControl = this;
            //
            // KarneForm
            //
            this.AcceptButton = this.kaydetDugmesi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.tablo);
            this.Controls.Add(this.bosEtiketi);
            this.Controls.Add(this.girisPaneli);
            this.Controls.Add(this.ozetPaneli);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.Name = "KarneForm";
            this.Text = "Karne Hesaplayıcı";
            this.Load += new System.EventHandler(this.KarneForm_Load);
            this.girisPaneli.ResumeLayout(false);
            this.girisPaneli.PerformLayout();
            this.turPaneli.ResumeLayout(false);
            this.turPaneli.PerformLayout();
            this.donemPaneli.ResumeLayout(false);
            this.donemPaneli.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.krediKutusu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            this.ozetPaneli.ResumeLayout(false);
            this.ozetPaneli.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hataSaglayici)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel girisPaneli;
        private System.Windows.Forms.Label durumEtiketi;
        private System.Windows.Forms.Button eokulDugmesi;
        private System.Windows.Forms.Button silDugmesi;
        private System.Windows.Forms.Button duzenleDugmesi;
        private System.Windows.Forms.Button kaydetDugmesi;
        private System.Windows.Forms.TextBox notKutusu;
        private System.Windows.Forms.Label notEtiketi;
        private System.Windows.Forms.Panel turPaneli;
        private System.Windows.Forms.RadioButton p2Radyo;
        private System.Windows.Forms.RadioButton p1Radyo;
        private System.Windows.Forms.RadioButton y2Radyo;
        private System.Windows.Forms.RadioButton y1Radyo;
        private System.Windows.Forms.Label turEtiketi;
        private System.Windows.Forms.Panel donemPaneli;
        private System.Windows.Forms.RadioButton donem2Radyo;
        private System.Windows.Forms.RadioButton donem1Radyo;
        private System.Windows.Forms.NumericUpDown krediKutusu;
        private System.Windows.Forms.Label krediEtiketi;
        private System.Windows.Forms.ComboBox dersKutusu;
        private System.Windows.Forms.Label dersEtiketi;
        private System.Windows.Forms.DataGridView tablo;
        private System.Windows.Forms.Label bosEtiketi;
        private System.Windows.Forms.Panel ozetPaneli;
        private System.Windows.Forms.Label uyariEtiketi;
        private System.Windows.Forms.Label sinifEtiketi;
        private System.Windows.Forms.Label gerekenEtiketi;
        private System.Windows.Forms.ComboBox hedefDonemKutusu;
        private System.Windows.Forms.ComboBox hedefKutusu;
        private System.Windows.Forms.Label hedefEtiketi;
        private System.Windows.Forms.Label ozetEtiketi;
        private System.Windows.Forms.ErrorProvider hataSaglayici;
    }
}
