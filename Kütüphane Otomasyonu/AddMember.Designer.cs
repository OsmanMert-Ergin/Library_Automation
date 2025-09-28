namespace Kütüphane_Otomasyonu
{
    partial class AddMember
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddMember));
            this.Cancel = new System.Windows.Forms.Button();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.RegisterMember = new System.Windows.Forms.Button();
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
            this.SuspendLayout();
            // 
            // Cancel
            // 
            this.Cancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Cancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Cancel.ImageIndex = 1;
            this.Cancel.ImageList = this.ımageList1;
            this.Cancel.Location = new System.Drawing.Point(381, 555);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(99, 43);
            this.Cancel.TabIndex = 27;
            this.Cancel.Text = "İptal";
            this.Cancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Cancel.UseVisualStyleBackColor = true;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "patient.png");
            this.ımageList1.Images.SetKeyName(1, "x-button.png");
            // 
            // RegisterMember
            // 
            this.RegisterMember.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.RegisterMember.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.RegisterMember.ImageIndex = 0;
            this.RegisterMember.ImageList = this.ımageList1;
            this.RegisterMember.Location = new System.Drawing.Point(208, 555);
            this.RegisterMember.Name = "RegisterMember";
            this.RegisterMember.Size = new System.Drawing.Size(109, 43);
            this.RegisterMember.TabIndex = 26;
            this.RegisterMember.Text = "Kaydet";
            this.RegisterMember.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.RegisterMember.UseVisualStyleBackColor = true;
            this.RegisterMember.Click += new System.EventHandler(this.RegisterMember_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(52, 404);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 20);
            this.label6.TabIndex = 25;
            this.label6.Text = "Adres";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(52, 337);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 20);
            this.label5.TabIndex = 24;
            this.label5.Text = "E-Mail";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(52, 274);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 20);
            this.label4.TabIndex = 23;
            this.label4.Text = "Telefon";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(52, 215);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 20);
            this.label3.TabIndex = 22;
            this.label3.Text = "Soyad";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(52, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 20);
            this.label2.TabIndex = 21;
            this.label2.Text = "Ad";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(52, 102);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 20);
            this.label1.TabIndex = 20;
            this.label1.Text = "TC Kimlik No";
            // 
            // UyeAdresTxt
            // 
            this.UyeAdresTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeAdresTxt.Location = new System.Drawing.Point(208, 401);
            this.UyeAdresTxt.Multiline = true;
            this.UyeAdresTxt.Name = "UyeAdresTxt";
            this.UyeAdresTxt.Size = new System.Drawing.Size(298, 94);
            this.UyeAdresTxt.TabIndex = 19;
            // 
            // UyeEmailTxt
            // 
            this.UyeEmailTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeEmailTxt.Location = new System.Drawing.Point(208, 334);
            this.UyeEmailTxt.Name = "UyeEmailTxt";
            this.UyeEmailTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeEmailTxt.TabIndex = 18;
            // 
            // UyeTelTxt
            // 
            this.UyeTelTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeTelTxt.Location = new System.Drawing.Point(208, 267);
            this.UyeTelTxt.Name = "UyeTelTxt";
            this.UyeTelTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeTelTxt.TabIndex = 17;
            // 
            // UyeSoyadiTxt
            // 
            this.UyeSoyadiTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeSoyadiTxt.Location = new System.Drawing.Point(208, 208);
            this.UyeSoyadiTxt.Name = "UyeSoyadiTxt";
            this.UyeSoyadiTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeSoyadiTxt.TabIndex = 16;
            // 
            // UyeAdiTxt
            // 
            this.UyeAdiTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeAdiTxt.Location = new System.Drawing.Point(208, 153);
            this.UyeAdiTxt.Name = "UyeAdiTxt";
            this.UyeAdiTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeAdiTxt.TabIndex = 15;
            // 
            // UyeIdNoTxt
            // 
            this.UyeIdNoTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyeIdNoTxt.Location = new System.Drawing.Point(208, 96);
            this.UyeIdNoTxt.Name = "UyeIdNoTxt";
            this.UyeIdNoTxt.Size = new System.Drawing.Size(298, 27);
            this.UyeIdNoTxt.TabIndex = 14;
            // 
            // AddMember
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(621, 629);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.RegisterMember);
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
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AddMember";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Üye Ekle";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.Button RegisterMember;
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
        private System.Windows.Forms.ImageList ımageList1;
    }
}