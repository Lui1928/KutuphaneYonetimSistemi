namespace KutuphaneYonetimSistemi
{
    partial class Form1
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridViewKitaplar = new System.Windows.Forms.DataGridView();
            this.txtKitapAdi = new System.Windows.Forms.TextBox();
            this.txtYazar = new System.Windows.Forms.TextBox();
            this.btnKitapEkle = new System.Windows.Forms.Button();
            this.btnKitapSil = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnUyeEkle = new System.Windows.Forms.Button();
            this.txtUyeTelefon = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtUyeAdSoyad = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridViewUyeler = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnIadeAl = new System.Windows.Forms.Button();
            this.dataGridViewOdunc = new System.Windows.Forms.DataGridView();
            this.btnOduncVer = new System.Windows.Forms.Button();
            this.cmbKitaplar = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbUyeler = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKitaplar)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUyeler)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOdunc)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewKitaplar
            // 
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            this.dataGridViewKitaplar.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridViewKitaplar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewKitaplar.Location = new System.Drawing.Point(3, 3);
            this.dataGridViewKitaplar.Name = "dataGridViewKitaplar";
            this.dataGridViewKitaplar.RowHeadersWidth = 51;
            this.dataGridViewKitaplar.RowTemplate.Height = 24;
            this.dataGridViewKitaplar.Size = new System.Drawing.Size(632, 202);
            this.dataGridViewKitaplar.TabIndex = 0;
            // 
            // txtKitapAdi
            // 
            this.txtKitapAdi.Location = new System.Drawing.Point(89, 211);
            this.txtKitapAdi.Name = "txtKitapAdi";
            this.txtKitapAdi.Size = new System.Drawing.Size(100, 22);
            this.txtKitapAdi.TabIndex = 1;
            // 
            // txtYazar
            // 
            this.txtYazar.Location = new System.Drawing.Point(89, 257);
            this.txtYazar.Name = "txtYazar";
            this.txtYazar.Size = new System.Drawing.Size(100, 22);
            this.txtYazar.TabIndex = 2;
            // 
            // btnKitapEkle
            // 
            this.btnKitapEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKitapEkle.Location = new System.Drawing.Point(237, 208);
            this.btnKitapEkle.Name = "btnKitapEkle";
            this.btnKitapEkle.Size = new System.Drawing.Size(120, 34);
            this.btnKitapEkle.TabIndex = 3;
            this.btnKitapEkle.Text = "Yeni Kitap Ekle";
            this.btnKitapEkle.UseVisualStyleBackColor = false;
            this.btnKitapEkle.Click += new System.EventHandler(this.btnKitapEkle_Click_1);
            // 
            // btnKitapSil
            // 
            this.btnKitapSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKitapSil.Location = new System.Drawing.Point(237, 251);
            this.btnKitapSil.Name = "btnKitapSil";
            this.btnKitapSil.Size = new System.Drawing.Size(120, 34);
            this.btnKitapSil.TabIndex = 4;
            this.btnKitapSil.Text = "Seçili Kitabı Sil";
            this.btnKitapSil.UseVisualStyleBackColor = false;
            this.btnKitapSil.Click += new System.EventHandler(this.btnKitapSil_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 211);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Kitap Adı:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 260);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Yazar:";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(8, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(700, 341);
            this.tabControl1.TabIndex = 7;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnKitapEkle);
            this.tabPage1.Controls.Add(this.dataGridViewKitaplar);
            this.tabPage1.Controls.Add(this.txtKitapAdi);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.btnKitapSil);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.txtYazar);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(692, 312);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Kitap İşlemleri";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnUyeEkle);
            this.tabPage2.Controls.Add(this.txtUyeTelefon);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.txtUyeAdSoyad);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.dataGridViewUyeler);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(692, 312);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Üye İşlemleri";
            // 
            // btnUyeEkle
            // 
            this.btnUyeEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUyeEkle.Location = new System.Drawing.Point(120, 254);
            this.btnUyeEkle.Name = "btnUyeEkle";
            this.btnUyeEkle.Size = new System.Drawing.Size(100, 30);
            this.btnUyeEkle.TabIndex = 5;
            this.btnUyeEkle.Text = "Yeni Üye Ekle";
            this.btnUyeEkle.UseVisualStyleBackColor = false;
            this.btnUyeEkle.Click += new System.EventHandler(this.btnUyeEkle_Click_1);
            // 
            // txtUyeTelefon
            // 
            this.txtUyeTelefon.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtUyeTelefon.Location = new System.Drawing.Point(120, 213);
            this.txtUyeTelefon.Name = "txtUyeTelefon";
            this.txtUyeTelefon.Size = new System.Drawing.Size(100, 22);
            this.txtUyeTelefon.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(26, 216);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Telefon:";
            // 
            // txtUyeAdSoyad
            // 
            this.txtUyeAdSoyad.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtUyeAdSoyad.Location = new System.Drawing.Point(120, 171);
            this.txtUyeAdSoyad.Name = "txtUyeAdSoyad";
            this.txtUyeAdSoyad.Size = new System.Drawing.Size(100, 22);
            this.txtUyeAdSoyad.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 177);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "Ad Soyad:";
            // 
            // dataGridViewUyeler
            // 
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            this.dataGridViewUyeler.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridViewUyeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewUyeler.Location = new System.Drawing.Point(6, 6);
            this.dataGridViewUyeler.Name = "dataGridViewUyeler";
            this.dataGridViewUyeler.RowHeadersWidth = 51;
            this.dataGridViewUyeler.RowTemplate.Height = 24;
            this.dataGridViewUyeler.Size = new System.Drawing.Size(630, 150);
            this.dataGridViewUyeler.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btnIadeAl);
            this.tabPage3.Controls.Add(this.dataGridViewOdunc);
            this.tabPage3.Controls.Add(this.btnOduncVer);
            this.tabPage3.Controls.Add(this.cmbKitaplar);
            this.tabPage3.Controls.Add(this.label6);
            this.tabPage3.Controls.Add(this.cmbUyeler);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(692, 312);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Ödünç İşlemleri";
            // 
            // btnIadeAl
            // 
            this.btnIadeAl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIadeAl.Location = new System.Drawing.Point(409, 184);
            this.btnIadeAl.Name = "btnIadeAl";
            this.btnIadeAl.Size = new System.Drawing.Size(154, 32);
            this.btnIadeAl.TabIndex = 7;
            this.btnIadeAl.Text = "Seçili Kitabı İade Al";
            this.btnIadeAl.UseVisualStyleBackColor = false;
            this.btnIadeAl.Click += new System.EventHandler(this.btnIadeAl_Click_1);
            // 
            // dataGridViewOdunc
            // 
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            this.dataGridViewOdunc.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridViewOdunc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOdunc.Location = new System.Drawing.Point(3, 3);
            this.dataGridViewOdunc.Name = "dataGridViewOdunc";
            this.dataGridViewOdunc.RowHeadersWidth = 51;
            this.dataGridViewOdunc.RowTemplate.Height = 24;
            this.dataGridViewOdunc.Size = new System.Drawing.Size(586, 111);
            this.dataGridViewOdunc.TabIndex = 6;
            // 
            // btnOduncVer
            // 
            this.btnOduncVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOduncVer.Location = new System.Drawing.Point(405, 120);
            this.btnOduncVer.Name = "btnOduncVer";
            this.btnOduncVer.Size = new System.Drawing.Size(158, 34);
            this.btnOduncVer.TabIndex = 4;
            this.btnOduncVer.Text = "Kitap Ödünç Ver";
            this.btnOduncVer.UseVisualStyleBackColor = false;
            this.btnOduncVer.Click += new System.EventHandler(this.btnOduncVer_Click_1);
            // 
            // cmbKitaplar
            // 
            this.cmbKitaplar.FormattingEnabled = true;
            this.cmbKitaplar.Location = new System.Drawing.Point(207, 184);
            this.cmbKitaplar.Name = "cmbKitaplar";
            this.cmbKitaplar.Size = new System.Drawing.Size(131, 24);
            this.cmbKitaplar.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 192);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(186, 16);
            this.label6.TabIndex = 2;
            this.label6.Text = "Kitap Seç (Sadece Raftakiler):";
            // 
            // cmbUyeler
            // 
            this.cmbUyeler.FormattingEnabled = true;
            this.cmbUyeler.Location = new System.Drawing.Point(207, 120);
            this.cmbUyeler.Name = "cmbUyeler";
            this.cmbUyeler.Size = new System.Drawing.Size(121, 24);
            this.cmbUyeler.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(130, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 16);
            this.label5.TabIndex = 0;
            this.label5.Text = "Üye Seç:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(735, 359);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKitaplar)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUyeler)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOdunc)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewKitaplar;
        private System.Windows.Forms.TextBox txtKitapAdi;
        private System.Windows.Forms.TextBox txtYazar;
        private System.Windows.Forms.Button btnKitapEkle;
        private System.Windows.Forms.Button btnKitapSil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridViewUyeler;
        private System.Windows.Forms.TextBox txtUyeTelefon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtUyeAdSoyad;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbUyeler;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnIadeAl;
        private System.Windows.Forms.DataGridView dataGridViewOdunc;
        private System.Windows.Forms.Button btnOduncVer;
        private System.Windows.Forms.ComboBox cmbKitaplar;
        private System.Windows.Forms.Button btnUyeEkle;
    }
}

