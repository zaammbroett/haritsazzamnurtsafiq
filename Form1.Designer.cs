namespace AplikasiAbsenSederhana
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            gblistabsen = new GroupBox();
            btnclear = new Button();
            btnsubmit = new Button();
            textnoabsen = new TextBox();
            textkelas = new TextBox();
            textnama = new TextBox();
            rbsakit = new RadioButton();
            rbizin = new RadioButton();
            rbhadir = new RadioButton();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ButtonHighlight;
            groupBox1.Controls.Add(gblistabsen);
            groupBox1.Controls.Add(btnclear);
            groupBox1.Controls.Add(btnsubmit);
            groupBox1.Controls.Add(textnoabsen);
            groupBox1.Controls.Add(textkelas);
            groupBox1.Controls.Add(textnama);
            groupBox1.Controls.Add(rbsakit);
            groupBox1.Controls.Add(rbizin);
            groupBox1.Controls.Add(rbhadir);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(35, 48);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(726, 333);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Aplikasi Absen Sederhana";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // gblistabsen
            // 
            gblistabsen.Location = new Point(358, 39);
            gblistabsen.Name = "gblistabsen";
            gblistabsen.Size = new Size(306, 177);
            gblistabsen.TabIndex = 11;
            gblistabsen.TabStop = false;
            gblistabsen.Text = "List Absensi";
            gblistabsen.Enter += gblistabsen_Enter;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(403, 238);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(75, 23);
            btnclear.TabIndex = 10;
            btnclear.Text = "clear";
            btnclear.UseVisualStyleBackColor = true;
            btnclear.Click += btnclear_Click;
            // 
            // btnsubmit
            // 
            btnsubmit.Location = new Point(302, 238);
            btnsubmit.Name = "btnsubmit";
            btnsubmit.Size = new Size(75, 23);
            btnsubmit.TabIndex = 9;
            btnsubmit.Text = "submit";
            btnsubmit.UseVisualStyleBackColor = true;
            btnsubmit.Click += btnsubmit_Click;
            // 
            // textnoabsen
            // 
            textnoabsen.Location = new Point(92, 175);
            textnoabsen.Name = "textnoabsen";
            textnoabsen.Size = new Size(184, 23);
            textnoabsen.TabIndex = 8;
            textnoabsen.TextChanged += textnoabsen_TextChanged;
            // 
            // textkelas
            // 
            textkelas.Location = new Point(92, 120);
            textkelas.Name = "textkelas";
            textkelas.Size = new Size(184, 23);
            textkelas.TabIndex = 7;
            textkelas.TextChanged += textkelas_TextChanged;
            // 
            // textnama
            // 
            textnama.Location = new Point(92, 67);
            textnama.Name = "textnama";
            textnama.Size = new Size(184, 23);
            textnama.TabIndex = 6;
            textnama.TextChanged += textnama_TextChanged;
            // 
            // rbsakit
            // 
            rbsakit.AutoSize = true;
            rbsakit.Location = new Point(226, 238);
            rbsakit.Name = "rbsakit";
            rbsakit.Size = new Size(50, 19);
            rbsakit.TabIndex = 5;
            rbsakit.TabStop = true;
            rbsakit.Text = "Sakit";
            rbsakit.UseVisualStyleBackColor = true;
            rbsakit.CheckedChanged += rbsakit_CheckedChanged;
            // 
            // rbizin
            // 
            rbizin.AutoSize = true;
            rbizin.Location = new Point(129, 238);
            rbizin.Name = "rbizin";
            rbizin.Size = new Size(43, 19);
            rbizin.TabIndex = 4;
            rbizin.TabStop = true;
            rbizin.Text = "izin";
            rbizin.UseVisualStyleBackColor = true;
            rbizin.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rbhadir
            // 
            rbhadir.AutoSize = true;
            rbhadir.Location = new Point(26, 238);
            rbhadir.Name = "rbhadir";
            rbhadir.Size = new Size(54, 19);
            rbhadir.TabIndex = 3;
            rbhadir.TabStop = true;
            rbhadir.Text = "Hadir";
            rbhadir.UseVisualStyleBackColor = true;
            rbhadir.CheckedChanged += rbhadir_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 178);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 2;
            label3.Text = "No Absen:";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 120);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 1;
            label2.Text = "Kelas:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 70);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 0;
            label1.Text = "Nama:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton rbsakit;
        private RadioButton rbhadir;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textnama;
        private TextBox textnoabsen;
        private TextBox textkelas;
        private RadioButton rbizin;
        private GroupBox gblistabsen;
        private Button btnclear;
        private Button btnsubmit;
    }
}
