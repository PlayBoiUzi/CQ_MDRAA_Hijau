namespace Latihan_Praktikum_4__20240140185_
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
            this.btnHitungDosen_Click = new System.Windows.Forms.Button();
            this.btnUpdateMK_Click = new System.Windows.Forms.Button();
            this.btnInsertProdi_Click = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnHitungDosen_Click
            // 
            this.btnHitungDosen_Click.Location = new System.Drawing.Point(166, 318);
            this.btnHitungDosen_Click.Name = "btnHitungDosen_Click";
            this.btnHitungDosen_Click.Size = new System.Drawing.Size(75, 23);
            this.btnHitungDosen_Click.TabIndex = 0;
            this.btnHitungDosen_Click.Text = "Hitung Dosen";
            this.btnHitungDosen_Click.UseVisualStyleBackColor = true;
            this.btnHitungDosen_Click.Click += new System.EventHandler(this.btnHitungDosen_Click_Click);
            // 
            // btnUpdateMK_Click
            // 
            this.btnUpdateMK_Click.Location = new System.Drawing.Point(309, 318);
            this.btnUpdateMK_Click.Name = "btnUpdateMK_Click";
            this.btnUpdateMK_Click.Size = new System.Drawing.Size(75, 23);
            this.btnUpdateMK_Click.TabIndex = 1;
            this.btnUpdateMK_Click.Text = "Update";
            this.btnUpdateMK_Click.UseVisualStyleBackColor = true;
            this.btnUpdateMK_Click.Click += new System.EventHandler(this.btnUpdateMK_Click_Click);
            // 
            // btnInsertProdi_Click
            // 
            this.btnInsertProdi_Click.Location = new System.Drawing.Point(476, 318);
            this.btnInsertProdi_Click.Name = "btnInsertProdi_Click";
            this.btnInsertProdi_Click.Size = new System.Drawing.Size(75, 23);
            this.btnInsertProdi_Click.TabIndex = 2;
            this.btnInsertProdi_Click.Text = "button3";
            this.btnInsertProdi_Click.UseVisualStyleBackColor = true;
            this.btnInsertProdi_Click.Click += new System.EventHandler(this.btnInsertProdi_Click_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(105, 117);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Hasil";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(141, 114);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(355, 20);
            this.textBox1.TabIndex = 4;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(39, 318);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(75, 23);
            this.btnConnect.TabIndex = 5;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnInsertProdi_Click);
            this.Controls.Add(this.btnUpdateMK_Click);
            this.Controls.Add(this.btnHitungDosen_Click);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnHitungDosen_Click;
        private System.Windows.Forms.Button btnUpdateMK_Click;
        private System.Windows.Forms.Button btnInsertProdi_Click;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnConnect;
    }
}

