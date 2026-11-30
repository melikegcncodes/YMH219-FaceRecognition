namespace FaceRecognition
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
            this.btnKameraBaslat = new System.Windows.Forms.Button();
            this.btnKameraDurdur = new System.Windows.Forms.Button();
            this.btnGoruntuSec = new System.Windows.Forms.Button();
            this.btnOrnekKaydet = new System.Windows.Forms.Button();
            this.btnModelEgit = new System.Windows.Forms.Button();
            this.btnTani = new System.Windows.Forms.Button();
            this.picGoruntu = new System.Windows.Forms.PictureBox();
            this.numKamera = new System.Windows.Forms.NumericUpDown();
            this.txtEtiket = new System.Windows.Forms.TextBox();
            this.lblOrnekSayisi = new System.Windows.Forms.Label();
            this.lblTahmin = new System.Windows.Forms.Label();
            this.lblSkor = new System.Windows.Forms.Label();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lstOrnekler = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picGoruntu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKamera)).BeginInit();
            this.SuspendLayout();
            // 
            // btnKameraBaslat
            // 
            this.btnKameraBaslat.BackColor = System.Drawing.Color.SteelBlue;
            this.btnKameraBaslat.ForeColor = System.Drawing.Color.White;
            this.btnKameraBaslat.Location = new System.Drawing.Point(780, 150);
            this.btnKameraBaslat.Name = "btnKameraBaslat";
            this.btnKameraBaslat.Size = new System.Drawing.Size(160, 45);
            this.btnKameraBaslat.TabIndex = 0;
            this.btnKameraBaslat.Text = "Kamera Başlat";
            this.btnKameraBaslat.UseVisualStyleBackColor = false;
            // 
            // btnKameraDurdur
            // 
            this.btnKameraDurdur.BackColor = System.Drawing.Color.SteelBlue;
            this.btnKameraDurdur.ForeColor = System.Drawing.Color.White;
            this.btnKameraDurdur.Location = new System.Drawing.Point(960, 150);
            this.btnKameraDurdur.Name = "btnKameraDurdur";
            this.btnKameraDurdur.Size = new System.Drawing.Size(160, 45);
            this.btnKameraDurdur.TabIndex = 1;
            this.btnKameraDurdur.Text = "Durdur";
            this.btnKameraDurdur.UseVisualStyleBackColor = false;
            // 
            // btnGoruntuSec
            // 
            this.btnGoruntuSec.BackColor = System.Drawing.Color.SteelBlue;
            this.btnGoruntuSec.ForeColor = System.Drawing.Color.White;
            this.btnGoruntuSec.Location = new System.Drawing.Point(780, 215);
            this.btnGoruntuSec.Name = "btnGoruntuSec";
            this.btnGoruntuSec.Size = new System.Drawing.Size(340, 45);
            this.btnGoruntuSec.TabIndex = 2;
            this.btnGoruntuSec.Text = "Görüntü Seç";
            this.btnGoruntuSec.UseVisualStyleBackColor = false;
            // 
            // btnOrnekKaydet
            // 
            this.btnOrnekKaydet.BackColor = System.Drawing.Color.SteelBlue;
            this.btnOrnekKaydet.ForeColor = System.Drawing.Color.White;
            this.btnOrnekKaydet.Location = new System.Drawing.Point(780, 365);
            this.btnOrnekKaydet.Name = "btnOrnekKaydet";
            this.btnOrnekKaydet.Size = new System.Drawing.Size(340, 45);
            this.btnOrnekKaydet.TabIndex = 3;
            this.btnOrnekKaydet.Text = "Örneği Kaydet";
            this.btnOrnekKaydet.UseVisualStyleBackColor = false;
            // 
            // btnModelEgit
            // 
            this.btnModelEgit.BackColor = System.Drawing.Color.SteelBlue;
            this.btnModelEgit.ForeColor = System.Drawing.Color.White;
            this.btnModelEgit.Location = new System.Drawing.Point(780, 430);
            this.btnModelEgit.Name = "btnModelEgit";
            this.btnModelEgit.Size = new System.Drawing.Size(160, 45);
            this.btnModelEgit.TabIndex = 4;
            this.btnModelEgit.Text = "Modeli Eğit";
            this.btnModelEgit.UseVisualStyleBackColor = false;
            // 
            // btnTani
            // 
            this.btnTani.BackColor = System.Drawing.Color.SteelBlue;
            this.btnTani.ForeColor = System.Drawing.Color.White;
            this.btnTani.Location = new System.Drawing.Point(960, 430);
            this.btnTani.Name = "btnTani";
            this.btnTani.Size = new System.Drawing.Size(160, 45);
            this.btnTani.TabIndex = 5;
            this.btnTani.Text = "Tanı";
            this.btnTani.UseVisualStyleBackColor = false;
            // 
            // picGoruntu
            // 
            this.picGoruntu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picGoruntu.Location = new System.Drawing.Point(20, 80);
            this.picGoruntu.Name = "picGoruntu";
            this.picGoruntu.Size = new System.Drawing.Size(720, 460);
            this.picGoruntu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGoruntu.TabIndex = 6;
            this.picGoruntu.TabStop = false;
            // 
            // numKamera
            // 
            this.numKamera.Location = new System.Drawing.Point(780, 100);
            this.numKamera.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numKamera.Name = "numKamera";
            this.numKamera.Size = new System.Drawing.Size(90, 31);
            this.numKamera.TabIndex = 7;
            // 
            // txtEtiket
            // 
            this.txtEtiket.Location = new System.Drawing.Point(780, 310);
            this.txtEtiket.Name = "txtEtiket";
            this.txtEtiket.Size = new System.Drawing.Size(340, 31);
            this.txtEtiket.TabIndex = 8;
            this.txtEtiket.Text = "Melike";
            // 
            // lblOrnekSayisi
            // 
            this.lblOrnekSayisi.AutoSize = true;
            this.lblOrnekSayisi.Location = new System.Drawing.Point(780, 510);
            this.lblOrnekSayisi.Name = "lblOrnekSayisi";
            this.lblOrnekSayisi.Size = new System.Drawing.Size(203, 25);
            this.lblOrnekSayisi.TabIndex = 9;
            this.lblOrnekSayisi.Text = "Kaydedilen örnek: 0";
            // 
            // lblTahmin
            // 
            this.lblTahmin.AutoSize = true;
            this.lblTahmin.Location = new System.Drawing.Point(780, 555);
            this.lblTahmin.Name = "lblTahmin";
            this.lblTahmin.Size = new System.Drawing.Size(107, 25);
            this.lblTahmin.TabIndex = 10;
            this.lblTahmin.Text = "Tahmin: —";
            // 
            // lblSkor
            // 
            this.lblSkor.AutoSize = true;
            this.lblSkor.Location = new System.Drawing.Point(780, 600);
            this.lblSkor.Name = "lblSkor";
            this.lblSkor.Size = new System.Drawing.Size(165, 25);
            this.lblSkor.TabIndex = 11;
            this.lblSkor.Text = "Uzaklık skoru: —";
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(20, 710);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(149, 25);
            this.lblDurum.TabIndex = 12;
            this.lblDurum.Text = "Durum — Hazır";
            // 
            // lstOrnekler
            // 
            this.lstOrnekler.FormattingEnabled = true;
            this.lstOrnekler.ItemHeight = 25;
            this.lstOrnekler.Location = new System.Drawing.Point(20, 580);
            this.lstOrnekler.Name = "lstOrnekler";
            this.lstOrnekler.Size = new System.Drawing.Size(720, 79);
            this.lstOrnekler.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(490, 59);
            this.label1.TabIndex = 14;
            this.label1.Text = "Melike’nin Yüz Atölyesi";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(780, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 25);
            this.label2.TabIndex = 15;
            this.label2.Text = "Kamera numarası";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(780, 275);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 25);
            this.label3.TabIndex = 16;
            this.label3.Text = "Örnek etiketi";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 550);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(154, 25);
            this.label4.TabIndex = 17;
            this.label4.Text = "Kayıtlı örnekler";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MintCream;
            this.ClientSize = new System.Drawing.Size(1217, 835);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstOrnekler);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.lblSkor);
            this.Controls.Add(this.lblTahmin);
            this.Controls.Add(this.lblOrnekSayisi);
            this.Controls.Add(this.txtEtiket);
            this.Controls.Add(this.numKamera);
            this.Controls.Add(this.picGoruntu);
            this.Controls.Add(this.btnTani);
            this.Controls.Add(this.btnModelEgit);
            this.Controls.Add(this.btnOrnekKaydet);
            this.Controls.Add(this.btnGoruntuSec);
            this.Controls.Add(this.btnKameraDurdur);
            this.Controls.Add(this.btnKameraBaslat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Melike’nin Yüz Atölyesi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picGoruntu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKamera)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnKameraBaslat;
        private System.Windows.Forms.Button btnKameraDurdur;
        private System.Windows.Forms.Button btnGoruntuSec;
        private System.Windows.Forms.Button btnOrnekKaydet;
        private System.Windows.Forms.Button btnModelEgit;
        private System.Windows.Forms.Button btnTani;
        private System.Windows.Forms.PictureBox picGoruntu;
        private System.Windows.Forms.NumericUpDown numKamera;
        private System.Windows.Forms.TextBox txtEtiket;
        private System.Windows.Forms.Label lblOrnekSayisi;
        private System.Windows.Forms.Label lblTahmin;
        private System.Windows.Forms.Label lblSkor;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ListBox lstOrnekler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

