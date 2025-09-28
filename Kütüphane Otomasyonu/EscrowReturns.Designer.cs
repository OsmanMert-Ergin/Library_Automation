namespace Kütüphane_Otomasyonu
{
    partial class EscrowReturns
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EscrowReturns));
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTcKimlikAra = new System.Windows.Forms.TextBox();
            this.txtBarkodAra = new System.Windows.Forms.TextBox();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Cancel = new System.Windows.Forms.Button();
            this.TakeDelivery = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCezaTutari = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(718, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 20);
            this.label2.TabIndex = 14;
            this.label2.Text = "Barkod Ara";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(214, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "Tc Kimlik Ara";
            // 
            // txtTcKimlikAra
            // 
            this.txtTcKimlikAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTcKimlikAra.Location = new System.Drawing.Point(351, 34);
            this.txtTcKimlikAra.Name = "txtTcKimlikAra";
            this.txtTcKimlikAra.Size = new System.Drawing.Size(181, 27);
            this.txtTcKimlikAra.TabIndex = 12;
            this.txtTcKimlikAra.TextChanged += new System.EventHandler(this.TcKimlikAra_TextChanged);
            // 
            // txtBarkodAra
            // 
            this.txtBarkodAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtBarkodAra.Location = new System.Drawing.Point(833, 34);
            this.txtBarkodAra.Name = "txtBarkodAra";
            this.txtBarkodAra.Size = new System.Drawing.Size(181, 27);
            this.txtBarkodAra.TabIndex = 11;
            this.txtBarkodAra.TextChanged += new System.EventHandler(this.BarkodAra_TextChanged);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "return.png");
            this.ımageList1.Images.SetKeyName(1, "x-button.png");
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(11, 86);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1204, 520);
            this.dataGridView1.TabIndex = 8;
            // 
            // Cancel
            // 
            this.Cancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Cancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Cancel.ImageIndex = 1;
            this.Cancel.ImageList = this.ımageList1;
            this.Cancel.Location = new System.Drawing.Point(1113, 612);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(102, 45);
            this.Cancel.TabIndex = 10;
            this.Cancel.Text = "İptal";
            this.Cancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Cancel.UseVisualStyleBackColor = true;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // TakeDelivery
            // 
            this.TakeDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TakeDelivery.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TakeDelivery.ImageIndex = 0;
            this.TakeDelivery.ImageList = this.ımageList1;
            this.TakeDelivery.Location = new System.Drawing.Point(923, 612);
            this.TakeDelivery.Name = "TakeDelivery";
            this.TakeDelivery.Size = new System.Drawing.Size(133, 45);
            this.TakeDelivery.TabIndex = 9;
            this.TakeDelivery.Text = "Teslim Al";
            this.TakeDelivery.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.TakeDelivery.UseVisualStyleBackColor = true;
            this.TakeDelivery.Click += new System.EventHandler(this.TakeDelivery_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.SystemColors.Window;
            this.label3.Location = new System.Drawing.Point(17, 631);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 20);
            this.label3.TabIndex = 15;
            this.label3.Text = "Ceza Tutarı Giriniz";
            // 
            // txtCezaTutari
            // 
            this.txtCezaTutari.Location = new System.Drawing.Point(218, 624);
            this.txtCezaTutari.Name = "txtCezaTutari";
            this.txtCezaTutari.Size = new System.Drawing.Size(135, 27);
            this.txtCezaTutari.TabIndex = 16;
            // 
            // EscrowReturns
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Kütüphane_Otomasyonu.Properties.Resources.arka5;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1227, 683);
            this.Controls.Add(this.txtCezaTutari);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTcKimlikAra);
            this.Controls.Add(this.txtBarkodAra);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.TakeDelivery);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "EscrowReturns";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EscrowReturns";
            this.Load += new System.EventHandler(this.EscrowReturns_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTcKimlikAra;
        private System.Windows.Forms.TextBox txtBarkodAra;
        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.ImageList ımageList1;
        private System.Windows.Forms.Button TakeDelivery;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCezaTutari;
    }
}