namespace Kütüphane_Otomasyonu
{
    partial class memberList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(memberList));
            this.UyeSilTxt = new System.Windows.Forms.Button();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.UyeTcAraTxt = new System.Windows.Forms.TextBox();
            this.UyeIptalTxt = new System.Windows.Forms.Button();
            this.UpdateMamber = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.UyeAdresTxt = new System.Windows.Forms.TextBox();
            this.UyeEmailTxt = new System.Windows.Forms.TextBox();
            this.UyeTelTxt = new System.Windows.Forms.TextBox();
            this.UyeSoyadiTxt = new System.Windows.Forms.TextBox();
            this.UyeAdiTxt = new System.Windows.Forms.TextBox();
            this.UyeIdNoTxt = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // UyeSilTxt
            // 
            this.UyeSilTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeSilTxt.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.UyeSilTxt.ImageIndex = 1;
            this.UyeSilTxt.ImageList = this.ımageList1;
            this.UyeSilTxt.Location = new System.Drawing.Point(259, 666);
            this.UyeSilTxt.Name = "UyeSilTxt";
            this.UyeSilTxt.Size = new System.Drawing.Size(93, 43);
            this.UyeSilTxt.TabIndex = 48;
            this.UyeSilTxt.Text = "Sil";
            this.UyeSilTxt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.UyeSilTxt.UseVisualStyleBackColor = true;
            this.UyeSilTxt.Click += new System.EventHandler(this.DeleteMember_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "updated.png");
            this.ımageList1.Images.SetKeyName(1, "bin.png");
            this.ımageList1.Images.SetKeyName(2, "x-button.png");
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(209, 19);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(138, 20);
            this.label7.TabIndex = 47;
            this.label7.Text = "TC Kimlik No Ara";
            // 
            // UyeTcAraTxt
            // 
            this.UyeTcAraTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeTcAraTxt.Location = new System.Drawing.Point(421, 12);
            this.UyeTcAraTxt.Name = "UyeTcAraTxt";
            this.UyeTcAraTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeTcAraTxt.TabIndex = 46;
            this.UyeTcAraTxt.TextChanged += new System.EventHandler(this.UyeTcAraTxt_TextChanged);
            // 
            // UyeIptalTxt
            // 
            this.UyeIptalTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeIptalTxt.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.UyeIptalTxt.ImageIndex = 2;
            this.UyeIptalTxt.ImageList = this.ımageList1;
            this.UyeIptalTxt.Location = new System.Drawing.Point(406, 666);
            this.UyeIptalTxt.Name = "UyeIptalTxt";
            this.UyeIptalTxt.Size = new System.Drawing.Size(104, 43);
            this.UyeIptalTxt.TabIndex = 45;
            this.UyeIptalTxt.Text = "İptal";
            this.UyeIptalTxt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.UyeIptalTxt.UseVisualStyleBackColor = true;
            this.UyeIptalTxt.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // UpdateMamber
            // 
            this.UpdateMamber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UpdateMamber.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.UpdateMamber.ImageIndex = 0;
            this.UpdateMamber.ImageList = this.ımageList1;
            this.UpdateMamber.Location = new System.Drawing.Point(75, 666);
            this.UpdateMamber.Name = "UpdateMamber";
            this.UpdateMamber.Size = new System.Drawing.Size(145, 43);
            this.UpdateMamber.TabIndex = 44;
            this.UpdateMamber.Text = "Güncelle";
            this.UpdateMamber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.UpdateMamber.UseVisualStyleBackColor = true;
            this.UpdateMamber.Click += new System.EventHandler(this.UpdateMember_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(666, 618);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 20);
            this.label6.TabIndex = 43;
            this.label6.Text = "Adres";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(666, 571);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 20);
            this.label5.TabIndex = 42;
            this.label5.Text = "E-Mail";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(666, 522);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 20);
            this.label4.TabIndex = 41;
            this.label4.Text = "Telefon";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(71, 611);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 20);
            this.label3.TabIndex = 40;
            this.label3.Text = "Soyadı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(71, 571);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 20);
            this.label2.TabIndex = 39;
            this.label2.Text = "Adı";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(71, 525);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 20);
            this.label1.TabIndex = 38;
            this.label1.Text = "TC Kimlik No";
            // 
            // UyeAdresTxt
            // 
            this.UyeAdresTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeAdresTxt.Location = new System.Drawing.Point(775, 615);
            this.UyeAdresTxt.Multiline = true;
            this.UyeAdresTxt.Name = "UyeAdresTxt";
            this.UyeAdresTxt.Size = new System.Drawing.Size(298, 94);
            this.UyeAdresTxt.TabIndex = 37;
            // 
            // UyeEmailTxt
            // 
            this.UyeEmailTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeEmailTxt.Location = new System.Drawing.Point(775, 564);
            this.UyeEmailTxt.Name = "UyeEmailTxt";
            this.UyeEmailTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeEmailTxt.TabIndex = 36;
            // 
            // UyeTelTxt
            // 
            this.UyeTelTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeTelTxt.Location = new System.Drawing.Point(775, 515);
            this.UyeTelTxt.Name = "UyeTelTxt";
            this.UyeTelTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeTelTxt.TabIndex = 35;
            // 
            // UyeSoyadiTxt
            // 
            this.UyeSoyadiTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeSoyadiTxt.Location = new System.Drawing.Point(233, 611);
            this.UyeSoyadiTxt.Name = "UyeSoyadiTxt";
            this.UyeSoyadiTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeSoyadiTxt.TabIndex = 34;
            // 
            // UyeAdiTxt
            // 
            this.UyeAdiTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeAdiTxt.Location = new System.Drawing.Point(233, 568);
            this.UyeAdiTxt.Name = "UyeAdiTxt";
            this.UyeAdiTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeAdiTxt.TabIndex = 33;
            // 
            // UyeIdNoTxt
            // 
            this.UyeIdNoTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeIdNoTxt.Location = new System.Drawing.Point(233, 522);
            this.UyeIdNoTxt.Name = "UyeIdNoTxt";
            this.UyeIdNoTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeIdNoTxt.TabIndex = 32;
            this.UyeIdNoTxt.TextChanged += new System.EventHandler(this.UyeIdNoTxt_TextChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(30, 68);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1124, 429);
            this.dataGridView1.TabIndex = 31;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView1_CellDoubleClick);
            // 
            // memberList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1185, 726);
            this.Controls.Add(this.UyeSilTxt);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.UyeTcAraTxt);
            this.Controls.Add(this.UyeIptalTxt);
            this.Controls.Add(this.UpdateMamber);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.UyeAdresTxt);
            this.Controls.Add(this.UyeEmailTxt);
            this.Controls.Add(this.UyeTelTxt);
            this.Controls.Add(this.UyeSoyadiTxt);
            this.Controls.Add(this.UyeAdiTxt);
            this.Controls.Add(this.UyeIdNoTxt);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "memberList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Üye Listele";
            this.Load += new System.EventHandler(this.MemberList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button UyeSilTxt;
        private System.Windows.Forms.ImageList ımageList1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox UyeTcAraTxt;
        private System.Windows.Forms.Button UyeIptalTxt;
        private System.Windows.Forms.Button UpdateMamber;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox UyeAdresTxt;
        private System.Windows.Forms.TextBox UyeEmailTxt;
        private System.Windows.Forms.TextBox UyeTelTxt;
        private System.Windows.Forms.TextBox UyeSoyadiTxt;
        private System.Windows.Forms.TextBox UyeAdiTxt;
        private System.Windows.Forms.TextBox UyeIdNoTxt;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}