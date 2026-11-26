namespace Distribution_electrostatic_potential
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
            pictureBox_system = new PictureBox();
            groupBox3 = new GroupBox();
            label_persantage = new Label();
            trackBar_depth = new TrackBar();
            groupBox4 = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            textBox_q = new TextBox();
            label4 = new Label();
            textBox_r = new TextBox();
            label3 = new Label();
            textBox_h = new TextBox();
            label2 = new Label();
            groupBox6 = new GroupBox();
            textBox_n_r = new TextBox();
            label10 = new Label();
            textBox_n_z = new TextBox();
            label11 = new Label();
            button_culc = new Button();
            groupBox2 = new GroupBox();
            checkBox_power_lines = new CheckBox();
            checkBox_isoLinnes = new CheckBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_system).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar_depth).BeginInit();
            groupBox4.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox_system);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(829, 947);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Физическая система";
            // 
            // pictureBox_system
            // 
            pictureBox_system.Location = new Point(6, 26);
            pictureBox_system.Name = "pictureBox_system";
            pictureBox_system.Size = new Size(817, 915);
            pictureBox_system.TabIndex = 0;
            pictureBox_system.TabStop = false;
            pictureBox_system.Paint += pictureBox_system_Paint;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label_persantage);
            groupBox3.Controls.Add(trackBar_depth);
            groupBox3.Location = new Point(847, 310);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(362, 114);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Изменение глубины стержня";
            // 
            // label_persantage
            // 
            label_persantage.AutoSize = true;
            label_persantage.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label_persantage.Location = new Point(293, 48);
            label_persantage.Name = "label_persantage";
            label_persantage.Size = new Size(64, 26);
            label_persantage.TabIndex = 1;
            label_persantage.Text = "100%";
            // 
            // trackBar_depth
            // 
            trackBar_depth.Location = new Point(6, 48);
            trackBar_depth.Maximum = 100;
            trackBar_depth.Name = "trackBar_depth";
            trackBar_depth.Size = new Size(281, 56);
            trackBar_depth.TabIndex = 0;
            trackBar_depth.Scroll += trackBar_depth_Scroll;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(label5);
            groupBox4.Controls.Add(textBox_q);
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(textBox_r);
            groupBox4.Controls.Add(label3);
            groupBox4.Controls.Add(textBox_h);
            groupBox4.Controls.Add(label2);
            groupBox4.Location = new Point(847, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(362, 162);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Параметры системы";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 13.8F);
            label7.Location = new Point(249, 110);
            label7.Name = "label7";
            label7.Size = new Size(44, 26);
            label7.TabIndex = 8;
            label7.Text = "Кл.";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 13.8F);
            label6.Location = new Point(249, 70);
            label6.Name = "label6";
            label6.Size = new Size(33, 26);
            label6.TabIndex = 7;
            label6.Text = "м.";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 13.8F);
            label5.Location = new Point(249, 29);
            label5.Name = "label5";
            label5.Size = new Size(33, 26);
            label5.TabIndex = 6;
            label5.Text = "м.";
            // 
            // textBox_q
            // 
            textBox_q.Font = new Font("Times New Roman", 13.8F);
            textBox_q.Location = new Point(118, 107);
            textBox_q.Name = "textBox_q";
            textBox_q.Size = new Size(125, 34);
            textBox_q.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 13.8F);
            label4.Location = new Point(61, 110);
            label4.Name = "label4";
            label4.Size = new Size(41, 26);
            label4.TabIndex = 4;
            label4.Text = "Q: ";
            // 
            // textBox_r
            // 
            textBox_r.Font = new Font("Times New Roman", 13.8F);
            textBox_r.Location = new Point(118, 67);
            textBox_r.Name = "textBox_r";
            textBox_r.Size = new Size(125, 34);
            textBox_r.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 13.8F);
            label3.Location = new Point(63, 70);
            label3.Name = "label3";
            label3.Size = new Size(39, 26);
            label3.TabIndex = 2;
            label3.Text = "R: ";
            // 
            // textBox_h
            // 
            textBox_h.Font = new Font("Times New Roman", 13.8F);
            textBox_h.Location = new Point(118, 26);
            textBox_h.Name = "textBox_h";
            textBox_h.Size = new Size(125, 34);
            textBox_h.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F);
            label2.Location = new Point(63, 29);
            label2.Name = "label2";
            label2.Size = new Size(45, 26);
            label2.TabIndex = 0;
            label2.Text = "H:  ";
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(textBox_n_r);
            groupBox6.Controls.Add(label10);
            groupBox6.Controls.Add(textBox_n_z);
            groupBox6.Controls.Add(label11);
            groupBox6.Location = new Point(847, 180);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(362, 124);
            groupBox6.TabIndex = 5;
            groupBox6.TabStop = false;
            groupBox6.Text = "Параметры разбиения";
            // 
            // textBox_n_r
            // 
            textBox_n_r.Font = new Font("Times New Roman", 13.8F);
            textBox_n_r.Location = new Point(118, 74);
            textBox_n_r.Name = "textBox_n_r";
            textBox_n_r.Size = new Size(125, 34);
            textBox_n_r.TabIndex = 11;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 13.8F);
            label10.Location = new Point(45, 78);
            label10.Name = "label10";
            label10.Size = new Size(60, 26);
            label10.TabIndex = 10;
            label10.Text = "N_r: ";
            // 
            // textBox_n_z
            // 
            textBox_n_z.Font = new Font("Times New Roman", 13.8F);
            textBox_n_z.Location = new Point(118, 34);
            textBox_n_z.Name = "textBox_n_z";
            textBox_n_z.Size = new Size(125, 34);
            textBox_n_z.TabIndex = 9;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 13.8F);
            label11.Location = new Point(45, 37);
            label11.Name = "label11";
            label11.Size = new Size(70, 26);
            label11.TabIndex = 8;
            label11.Text = "N_h:  ";
            // 
            // button_culc
            // 
            button_culc.Cursor = Cursors.Hand;
            button_culc.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button_culc.Location = new Point(847, 573);
            button_culc.Name = "button_culc";
            button_culc.Size = new Size(362, 127);
            button_culc.TabIndex = 6;
            button_culc.Text = "Рассчитать";
            button_culc.UseVisualStyleBackColor = true;
            button_culc.Click += button_culc_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(checkBox_power_lines);
            groupBox2.Controls.Add(checkBox_isoLinnes);
            groupBox2.Location = new Point(847, 430);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(362, 137);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Что отображаем?";
            // 
            // checkBox_power_lines
            // 
            checkBox_power_lines.AutoSize = true;
            checkBox_power_lines.Font = new Font("Times New Roman", 13.8F);
            checkBox_power_lines.Location = new Point(20, 86);
            checkBox_power_lines.Name = "checkBox_power_lines";
            checkBox_power_lines.Size = new Size(185, 30);
            checkBox_power_lines.TabIndex = 1;
            checkBox_power_lines.Text = "Силовые линии";
            checkBox_power_lines.UseVisualStyleBackColor = true;
            checkBox_power_lines.CheckedChanged += checkBox_power_lines_CheckedChanged;
            // 
            // checkBox_isoLinnes
            // 
            checkBox_isoLinnes.AutoSize = true;
            checkBox_isoLinnes.Font = new Font("Times New Roman", 13.8F);
            checkBox_isoLinnes.Location = new Point(20, 38);
            checkBox_isoLinnes.Name = "checkBox_isoLinnes";
            checkBox_isoLinnes.Size = new Size(129, 30);
            checkBox_isoLinnes.TabIndex = 0;
            checkBox_isoLinnes.Text = "Изолинии";
            checkBox_isoLinnes.UseVisualStyleBackColor = true;
            checkBox_isoLinnes.CheckedChanged += checkBox_isoLinnes_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 971);
            Controls.Add(groupBox2);
            Controls.Add(button_culc);
            Controls.Add(groupBox6);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Распределение электростатического потенциала";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox_system).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar_depth).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private PictureBox pictureBox_system;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private TrackBar trackBar_depth;
        private Label label_persantage;
        private TextBox textBox_q;
        private Label label4;
        private TextBox textBox_r;
        private Label label3;
        private TextBox textBox_h;
        private Label label2;
        private Label label5;
        private Label label7;
        private Label label6;
        private GroupBox groupBox6;
        private TextBox textBox_n_r;
        private Label label10;
        private TextBox textBox_n_z;
        private Label label11;
        private Button button_culc;
        private GroupBox groupBox2;
        private CheckBox checkBox_power_lines;
        private CheckBox checkBox_isoLinnes;
    }
}
