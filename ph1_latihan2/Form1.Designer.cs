namespace ph1_latihan2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Dispose
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtDisplay = new TextBox();
            lblOperasi = new Label();
            groupBox2 = new GroupBox();
            btn0 = new Button();
            btnSamaDengan = new Button();
            btnDot = new Button();
            btnAkar = new Button();
            btnBagi = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btnPlusMinus = new Button();
            btnTambah = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btnKali = new Button();
            btnKurang = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btnPersen = new Button();
            btnClear = new Button();
            btnClearEntry = new Button();
            btnBackspace = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bodoni Bd BT", 20F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 9);
            label1.Name = "label1";
            label1.Size = new Size(408, 47);
            label1.TabIndex = 0;
            label1.Text = "Kalkulator Sederhana";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(txtDisplay);
            groupBox1.Controls.Add(lblOperasi);
            groupBox1.Location = new Point(15, 72);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(407, 106);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Panel Layar";
            // 
            // txtDisplay
            // 
            txtDisplay.BackColor = Color.White;
            txtDisplay.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            txtDisplay.Location = new Point(251, 58);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.ReadOnly = true;
            txtDisplay.Size = new Size(150, 40);
            txtDisplay.TabIndex = 1;
            txtDisplay.Text = "0";
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            // 
            // lblOperasi
            // 
            lblOperasi.AutoSize = true;
            lblOperasi.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblOperasi.Location = new Point(345, 19);
            lblOperasi.Name = "lblOperasi";
            lblOperasi.Size = new Size(0, 28);
            lblOperasi.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btn0);
            groupBox2.Controls.Add(btnSamaDengan);
            groupBox2.Controls.Add(btnDot);
            groupBox2.Controls.Add(btnAkar);
            groupBox2.Controls.Add(btnBagi);
            groupBox2.Controls.Add(btn3);
            groupBox2.Controls.Add(btn2);
            groupBox2.Controls.Add(btn1);
            groupBox2.Controls.Add(btnPlusMinus);
            groupBox2.Controls.Add(btnTambah);
            groupBox2.Controls.Add(btn6);
            groupBox2.Controls.Add(btn5);
            groupBox2.Controls.Add(btn4);
            groupBox2.Controls.Add(btnKali);
            groupBox2.Controls.Add(btnKurang);
            groupBox2.Controls.Add(btn9);
            groupBox2.Controls.Add(btn8);
            groupBox2.Controls.Add(btn7);
            groupBox2.Controls.Add(btnPersen);
            groupBox2.Controls.Add(btnClear);
            groupBox2.Controls.Add(btnClearEntry);
            groupBox2.Controls.Add(btnBackspace);
            groupBox2.Location = new Point(15, 184);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(407, 341);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Panel Tombol";
            // 
            // btn0
            // 
            btn0.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btn0.Location = new Point(6, 277);
            btn0.Name = "btn0";
            btn0.Size = new Size(140, 43);
            btn0.TabIndex = 21;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += Angka_Click;
            // 
            // btnSamaDengan
            // 
            btnSamaDengan.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnSamaDengan.Location = new Point(162, 277);
            btnSamaDengan.Name = "btnSamaDengan";
            btnSamaDengan.Size = new Size(140, 43);
            btnSamaDengan.TabIndex = 22;
            btnSamaDengan.Text = "=";
            btnSamaDengan.UseVisualStyleBackColor = true;
            btnSamaDengan.Click += btnSamaDengan_Click;
            // 
            // btnDot
            // 
            btnDot.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnDot.Location = new Point(339, 277);
            btnDot.Name = "btnDot";
            btnDot.Size = new Size(62, 43);
            btnDot.TabIndex = 19;
            btnDot.Text = ".";
            btnDot.UseVisualStyleBackColor = true;
            btnDot.Click += Angka_Click;
            // 
            // btnAkar
            // 
            btnAkar.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnAkar.Location = new Point(339, 222);
            btnAkar.Name = "btnAkar";
            btnAkar.Size = new Size(62, 43);
            btnAkar.TabIndex = 18;
            btnAkar.Text = "√";
            btnAkar.UseVisualStyleBackColor = true;
            btnAkar.Click += btnAkar_Click;
            // 
            // btnBagi
            // 
            btnBagi.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnBagi.Location = new Point(251, 222);
            btnBagi.Name = "btnBagi";
            btnBagi.Size = new Size(62, 43);
            btnBagi.TabIndex = 17;
            btnBagi.Text = "÷";
            btnBagi.UseVisualStyleBackColor = true;
            btnBagi.Click += Operator_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btn3.Location = new Point(162, 222);
            btn3.Name = "btn3";
            btn3.Size = new Size(62, 43);
            btn3.TabIndex = 16;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += Angka_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btn2.Location = new Point(84, 222);
            btn2.Name = "btn2";
            btn2.Size = new Size(62, 43);
            btn2.TabIndex = 15;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += Angka_Click;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btn1.Location = new Point(6, 222);
            btn1.Name = "btn1";
            btn1.Size = new Size(62, 43);
            btn1.TabIndex = 14;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += Angka_Click;
            // 
            // btnPlusMinus
            // 
            btnPlusMinus.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnPlusMinus.Location = new Point(339, 159);
            btnPlusMinus.Name = "btnPlusMinus";
            btnPlusMinus.Size = new Size(62, 43);
            btnPlusMinus.TabIndex = 13;
            btnPlusMinus.Text = "+/-";
            btnPlusMinus.UseVisualStyleBackColor = true;
            btnPlusMinus.Click += btnPlusMinus_Click;
            // 
            // btnTambah
            // 
            btnTambah.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnTambah.Location = new Point(251, 159);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(62, 43);
            btnTambah.TabIndex = 12;
            btnTambah.Text = "+";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += Operator_Click;
            // 
            // btn6
            // 
            btn6.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btn6.Location = new Point(162, 159);
            btn6.Name = "btn6";
            btn6.Size = new Size(62, 43);
            btn6.TabIndex = 11;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += Angka_Click;
            // 
            // btn5
            // 
            btn5.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btn5.Location = new Point(84, 159);
            btn5.Name = "btn5";
            btn5.Size = new Size(62, 43);
            btn5.TabIndex = 10;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += Angka_Click;
            // 
            // btn4
            // 
            btn4.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btn4.Location = new Point(6, 159);
            btn4.Name = "btn4";
            btn4.Size = new Size(62, 43);
            btn4.TabIndex = 9;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += Angka_Click;
            // 
            // btnKali
            // 
            btnKali.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnKali.Location = new Point(339, 98);
            btnKali.Name = "btnKali";
            btnKali.Size = new Size(62, 43);
            btnKali.TabIndex = 8;
            btnKali.Text = "x";
            btnKali.UseVisualStyleBackColor = true;
            btnKali.Click += Operator_Click;
            // 
            // btnKurang
            // 
            btnKurang.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnKurang.Location = new Point(251, 98);
            btnKurang.Name = "btnKurang";
            btnKurang.Size = new Size(62, 43);
            btnKurang.TabIndex = 7;
            btnKurang.Text = "-";
            btnKurang.UseVisualStyleBackColor = true;
            btnKurang.Click += Operator_Click;
            // 
            // btn9
            // 
            btn9.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btn9.Location = new Point(162, 98);
            btn9.Name = "btn9";
            btn9.Size = new Size(62, 43);
            btn9.TabIndex = 6;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += Angka_Click;
            // 
            // btn8
            // 
            btn8.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btn8.Location = new Point(84, 98);
            btn8.Name = "btn8";
            btn8.Size = new Size(62, 43);
            btn8.TabIndex = 5;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += Angka_Click;
            // 
            // btn7
            // 
            btn7.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btn7.Location = new Point(6, 98);
            btn7.Name = "btn7";
            btn7.Size = new Size(62, 43);
            btn7.TabIndex = 4;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += Angka_Click;
            // 
            // btnPersen
            // 
            btnPersen.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnPersen.Location = new Point(339, 30);
            btnPersen.Name = "btnPersen";
            btnPersen.Size = new Size(62, 43);
            btnPersen.TabIndex = 3;
            btnPersen.Text = "%";
            btnPersen.UseVisualStyleBackColor = true;
            btnPersen.Click += btnPersen_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnClear.Location = new Point(251, 30);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(62, 43);
            btnClear.TabIndex = 2;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnClearEntry
            // 
            btnClearEntry.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnClearEntry.Location = new Point(162, 30);
            btnClearEntry.Name = "btnClearEntry";
            btnClearEntry.Size = new Size(62, 43);
            btnClearEntry.TabIndex = 1;
            btnClearEntry.Text = "CE";
            btnClearEntry.UseVisualStyleBackColor = true;
            btnClearEntry.Click += btnClearEntry_Click;
            // 
            // btnBackspace
            // 
            btnBackspace.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic);
            btnBackspace.Location = new Point(6, 30);
            btnBackspace.Name = "btnBackspace";
            btnBackspace.Size = new Size(140, 43);
            btnBackspace.TabIndex = 0;
            btnBackspace.Text = "backspace";
            btnBackspace.UseVisualStyleBackColor = true;
            btnBackspace.Click += btnBackspace_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(439, 542);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Name = "Form1";
            Text = "Kalkulator Sederhana";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        // fields (controls)
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Label lblOperasi;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnDot;
        private System.Windows.Forms.Button btnAkar;
        private System.Windows.Forms.Button btnBagi;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btnPlusMinus;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btnKali;
        private System.Windows.Forms.Button btnKurang;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btnPersen;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClearEntry;
        private System.Windows.Forms.Button btnBackspace;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btnSamaDengan;
    }
}
