namespace OgrenciOS
{
    partial class OdevEkleForm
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
            this.dersEtiketi = new System.Windows.Forms.Label();
            this.dersKutusu = new System.Windows.Forms.ComboBox();
            this.aciklamaEtiketi = new System.Windows.Forms.Label();
            this.aciklamaKutusu = new System.Windows.Forms.TextBox();
            this.teslimEtiketi = new System.Windows.Forms.Label();
            this.tarihSecici = new System.Windows.Forms.DateTimePicker();
            this.saatSecici = new System.Windows.Forms.DateTimePicker();
            this.zorlukGrubu = new System.Windows.Forms.GroupBox();
            this.zorRadyo = new System.Windows.Forms.RadioButton();
            this.ortaRadyo = new System.Windows.Forms.RadioButton();
            this.kolayRadyo = new System.Windows.Forms.RadioButton();
            this.hatirlatmaGrubu = new System.Windows.Forms.GroupBox();
            this.saatteBirEtiketi = new System.Windows.Forms.Label();
            this.aralikKutusu = new System.Windows.Forms.NumericUpDown();
            this.herGunSaati = new System.Windows.Forms.DateTimePicker();
            this.yokRadyo = new System.Windows.Forms.RadioButton();
            this.herNSaatRadyo = new System.Windows.Forms.RadioButton();
            this.herGunRadyo = new System.Windows.Forms.RadioButton();
            this.aksamRadyo = new System.Windows.Forms.RadioButton();
            this.kaydetDugmesi = new System.Windows.Forms.Button();
            this.iptalDugmesi = new System.Windows.Forms.Button();
            this.hataSaglayici = new System.Windows.Forms.ErrorProvider(this.components);
            this.zorlukGrubu.SuspendLayout();
            this.hatirlatmaGrubu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.aralikKutusu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hataSaglayici)).BeginInit();
            this.SuspendLayout();
            //
            // dersEtiketi
            //
            this.dersEtiketi.AutoSize = true;
            this.dersEtiketi.Location = new System.Drawing.Point(20, 20);
            this.dersEtiketi.Name = "dersEtiketi";
            this.dersEtiketi.Size = new System.Drawing.Size(34, 19);
            this.dersEtiketi.TabIndex = 0;
            this.dersEtiketi.Text = "Ders";
            //
            // dersKutusu
            //
            this.dersKutusu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dersKutusu.Location = new System.Drawing.Point(130, 16);
            this.dersKutusu.Name = "dersKutusu";
            this.dersKutusu.Size = new System.Drawing.Size(290, 25);
            this.dersKutusu.TabIndex = 1;
            //
            // aciklamaEtiketi
            //
            this.aciklamaEtiketi.AutoSize = true;
            this.aciklamaEtiketi.Location = new System.Drawing.Point(20, 60);
            this.aciklamaEtiketi.Name = "aciklamaEtiketi";
            this.aciklamaEtiketi.Size = new System.Drawing.Size(40, 19);
            this.aciklamaEtiketi.TabIndex = 2;
            this.aciklamaEtiketi.Text = "Ödev";
            //
            // aciklamaKutusu
            //
            this.aciklamaKutusu.Location = new System.Drawing.Point(130, 56);
            this.aciklamaKutusu.MaxLength = 200;
            this.aciklamaKutusu.Name = "aciklamaKutusu";
            this.aciklamaKutusu.Size = new System.Drawing.Size(290, 25);
            this.aciklamaKutusu.TabIndex = 3;
            //
            // teslimEtiketi
            //
            this.teslimEtiketi.AutoSize = true;
            this.teslimEtiketi.Location = new System.Drawing.Point(20, 100);
            this.teslimEtiketi.Name = "teslimEtiketi";
            this.teslimEtiketi.Size = new System.Drawing.Size(73, 19);
            this.teslimEtiketi.TabIndex = 4;
            this.teslimEtiketi.Text = "Son teslim";
            //
            // tarihSecici
            //
            this.tarihSecici.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.tarihSecici.Location = new System.Drawing.Point(130, 96);
            this.tarihSecici.Name = "tarihSecici";
            this.tarihSecici.Size = new System.Drawing.Size(200, 25);
            this.tarihSecici.TabIndex = 5;
            //
            // saatSecici
            //
            this.saatSecici.CustomFormat = "HH:mm";
            this.saatSecici.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.saatSecici.Location = new System.Drawing.Point(340, 96);
            this.saatSecici.Name = "saatSecici";
            this.saatSecici.ShowUpDown = true;
            this.saatSecici.Size = new System.Drawing.Size(80, 25);
            this.saatSecici.TabIndex = 6;
            //
            // zorlukGrubu
            //
            this.zorlukGrubu.Controls.Add(this.zorRadyo);
            this.zorlukGrubu.Controls.Add(this.ortaRadyo);
            this.zorlukGrubu.Controls.Add(this.kolayRadyo);
            this.zorlukGrubu.Location = new System.Drawing.Point(20, 136);
            this.zorlukGrubu.Name = "zorlukGrubu";
            this.zorlukGrubu.Size = new System.Drawing.Size(400, 56);
            this.zorlukGrubu.TabIndex = 7;
            this.zorlukGrubu.TabStop = false;
            this.zorlukGrubu.Text = "Zorluk";
            //
            // kolayRadyo
            //
            this.kolayRadyo.AutoSize = true;
            this.kolayRadyo.Location = new System.Drawing.Point(16, 24);
            this.kolayRadyo.Name = "kolayRadyo";
            this.kolayRadyo.TabIndex = 0;
            this.kolayRadyo.Text = "Kolay";
            //
            // ortaRadyo
            //
            this.ortaRadyo.AutoSize = true;
            this.ortaRadyo.Checked = true;
            this.ortaRadyo.Location = new System.Drawing.Point(140, 24);
            this.ortaRadyo.Name = "ortaRadyo";
            this.ortaRadyo.TabIndex = 1;
            this.ortaRadyo.TabStop = true;
            this.ortaRadyo.Text = "Orta";
            //
            // zorRadyo
            //
            this.zorRadyo.AutoSize = true;
            this.zorRadyo.Location = new System.Drawing.Point(264, 24);
            this.zorRadyo.Name = "zorRadyo";
            this.zorRadyo.TabIndex = 2;
            this.zorRadyo.Text = "Zor";
            //
            // hatirlatmaGrubu
            //
            this.hatirlatmaGrubu.Controls.Add(this.saatteBirEtiketi);
            this.hatirlatmaGrubu.Controls.Add(this.aralikKutusu);
            this.hatirlatmaGrubu.Controls.Add(this.herGunSaati);
            this.hatirlatmaGrubu.Controls.Add(this.yokRadyo);
            this.hatirlatmaGrubu.Controls.Add(this.herNSaatRadyo);
            this.hatirlatmaGrubu.Controls.Add(this.herGunRadyo);
            this.hatirlatmaGrubu.Controls.Add(this.aksamRadyo);
            this.hatirlatmaGrubu.Location = new System.Drawing.Point(20, 204);
            this.hatirlatmaGrubu.Name = "hatirlatmaGrubu";
            this.hatirlatmaGrubu.Size = new System.Drawing.Size(400, 150);
            this.hatirlatmaGrubu.TabIndex = 8;
            this.hatirlatmaGrubu.TabStop = false;
            this.hatirlatmaGrubu.Text = "Hatırlatma";
            //
            // aksamRadyo
            //
            this.aksamRadyo.AutoSize = true;
            this.aksamRadyo.Checked = true;
            this.aksamRadyo.Location = new System.Drawing.Point(16, 24);
            this.aksamRadyo.Name = "aksamRadyo";
            this.aksamRadyo.TabIndex = 0;
            this.aksamRadyo.TabStop = true;
            this.aksamRadyo.Text = "Teslimden önceki akşam";
            this.aksamRadyo.CheckedChanged += new System.EventHandler(this.hatirlatma_CheckedChanged);
            //
            // herGunRadyo
            //
            this.herGunRadyo.AutoSize = true;
            this.herGunRadyo.Location = new System.Drawing.Point(16, 54);
            this.herGunRadyo.Name = "herGunRadyo";
            this.herGunRadyo.TabIndex = 1;
            this.herGunRadyo.Text = "Her gün saat";
            this.herGunRadyo.CheckedChanged += new System.EventHandler(this.hatirlatma_CheckedChanged);
            //
            // herGunSaati
            //
            this.herGunSaati.CustomFormat = "HH:mm";
            this.herGunSaati.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.herGunSaati.Location = new System.Drawing.Point(140, 52);
            this.herGunSaati.Name = "herGunSaati";
            this.herGunSaati.ShowUpDown = true;
            this.herGunSaati.Size = new System.Drawing.Size(80, 25);
            this.herGunSaati.TabIndex = 2;
            //
            // herNSaatRadyo
            //
            this.herNSaatRadyo.AutoSize = true;
            this.herNSaatRadyo.Location = new System.Drawing.Point(16, 84);
            this.herNSaatRadyo.Name = "herNSaatRadyo";
            this.herNSaatRadyo.TabIndex = 3;
            this.herNSaatRadyo.Text = "Her";
            this.herNSaatRadyo.CheckedChanged += new System.EventHandler(this.hatirlatma_CheckedChanged);
            //
            // aralikKutusu
            //
            this.aralikKutusu.Location = new System.Drawing.Point(140, 82);
            this.aralikKutusu.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
            this.aralikKutusu.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.aralikKutusu.Name = "aralikKutusu";
            this.aralikKutusu.Size = new System.Drawing.Size(80, 25);
            this.aralikKutusu.TabIndex = 4;
            this.aralikKutusu.Value = new decimal(new int[] { 2, 0, 0, 0 });
            //
            // saatteBirEtiketi
            //
            this.saatteBirEtiketi.AutoSize = true;
            this.saatteBirEtiketi.Location = new System.Drawing.Point(226, 86);
            this.saatteBirEtiketi.Name = "saatteBirEtiketi";
            this.saatteBirEtiketi.TabIndex = 5;
            this.saatteBirEtiketi.Text = "saatte bir";
            //
            // yokRadyo
            //
            this.yokRadyo.AutoSize = true;
            this.yokRadyo.Location = new System.Drawing.Point(16, 114);
            this.yokRadyo.Name = "yokRadyo";
            this.yokRadyo.TabIndex = 6;
            this.yokRadyo.Text = "Hatırlatma yok";
            this.yokRadyo.CheckedChanged += new System.EventHandler(this.hatirlatma_CheckedChanged);
            //
            // kaydetDugmesi
            //
            this.kaydetDugmesi.Location = new System.Drawing.Point(250, 372);
            this.kaydetDugmesi.Name = "kaydetDugmesi";
            this.kaydetDugmesi.Size = new System.Drawing.Size(170, 36);
            this.kaydetDugmesi.TabIndex = 9;
            this.kaydetDugmesi.Text = "Ödevi kaydet";
            this.kaydetDugmesi.Click += new System.EventHandler(this.kaydetDugmesi_Click);
            //
            // iptalDugmesi
            //
            this.iptalDugmesi.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.iptalDugmesi.Location = new System.Drawing.Point(130, 372);
            this.iptalDugmesi.Name = "iptalDugmesi";
            this.iptalDugmesi.Size = new System.Drawing.Size(110, 36);
            this.iptalDugmesi.TabIndex = 10;
            this.iptalDugmesi.Tag = "sabit";
            this.iptalDugmesi.Text = "Vazgeç";
            //
            // hataSaglayici
            //
            this.hataSaglayici.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.hataSaglayici.ContainerControl = this;
            //
            // OdevEkleForm
            //
            this.AcceptButton = this.kaydetDugmesi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.iptalDugmesi;
            this.ClientSize = new System.Drawing.Size(450, 428);
            this.Controls.Add(this.iptalDugmesi);
            this.Controls.Add(this.kaydetDugmesi);
            this.Controls.Add(this.hatirlatmaGrubu);
            this.Controls.Add(this.zorlukGrubu);
            this.Controls.Add(this.saatSecici);
            this.Controls.Add(this.tarihSecici);
            this.Controls.Add(this.teslimEtiketi);
            this.Controls.Add(this.aciklamaKutusu);
            this.Controls.Add(this.aciklamaEtiketi);
            this.Controls.Add(this.dersKutusu);
            this.Controls.Add(this.dersEtiketi);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OdevEkleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni ödev";
            this.zorlukGrubu.ResumeLayout(false);
            this.zorlukGrubu.PerformLayout();
            this.hatirlatmaGrubu.ResumeLayout(false);
            this.hatirlatmaGrubu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.aralikKutusu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hataSaglayici)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label dersEtiketi;
        private System.Windows.Forms.ComboBox dersKutusu;
        private System.Windows.Forms.Label aciklamaEtiketi;
        private System.Windows.Forms.TextBox aciklamaKutusu;
        private System.Windows.Forms.Label teslimEtiketi;
        private System.Windows.Forms.DateTimePicker tarihSecici;
        private System.Windows.Forms.DateTimePicker saatSecici;
        private System.Windows.Forms.GroupBox zorlukGrubu;
        private System.Windows.Forms.RadioButton zorRadyo;
        private System.Windows.Forms.RadioButton ortaRadyo;
        private System.Windows.Forms.RadioButton kolayRadyo;
        private System.Windows.Forms.GroupBox hatirlatmaGrubu;
        private System.Windows.Forms.Label saatteBirEtiketi;
        private System.Windows.Forms.NumericUpDown aralikKutusu;
        private System.Windows.Forms.DateTimePicker herGunSaati;
        private System.Windows.Forms.RadioButton yokRadyo;
        private System.Windows.Forms.RadioButton herNSaatRadyo;
        private System.Windows.Forms.RadioButton herGunRadyo;
        private System.Windows.Forms.RadioButton aksamRadyo;
        private System.Windows.Forms.Button kaydetDugmesi;
        private System.Windows.Forms.Button iptalDugmesi;
        private System.Windows.Forms.ErrorProvider hataSaglayici;
    }
}
