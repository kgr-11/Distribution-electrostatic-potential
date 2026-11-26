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
            groupBox2 = new GroupBox();
            pictureBox_equipotential_lines = new PictureBox();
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
            groupBox5 = new GroupBox();
            label_depth_z = new Label();
            trackBar_edit_depth_z = new TrackBar();
            groupBox6 = new GroupBox();
            textBox_n_r = new TextBox();
            label10 = new Label();
            textBox_n_z = new TextBox();
            label11 = new Label();
            button_culc = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_system).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_equipotential_lines).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar_depth).BeginInit();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar_edit_depth_z).BeginInit();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox_system);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(751, 832);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Физическая система с силовыми линиями";
            // 
            // pictureBox_system
            // 
            pictureBox_system.Location = new Point(6, 26);
            pictureBox_system.Name = "pictureBox_system";
            pictureBox_system.Size = new Size(739, 800);
            pictureBox_system.TabIndex = 0;
            pictureBox_system.TabStop = false;
            pictureBox_system.Paint += pictureBox_system_Paint;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBox_equipotential_lines);
            groupBox2.Location = new Point(769, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(813, 832);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Эквипотенциальные линии при заданной глубине";
            // 
            // pictureBox_equipotential_lines
            // 
            pictureBox_equipotential_lines.Location = new Point(6, 26);
            pictureBox_equipotential_lines.Name = "pictureBox_equipotential_lines";
            pictureBox_equipotential_lines.Size = new Size(800, 800);
            pictureBox_equipotential_lines.TabIndex = 0;
            pictureBox_equipotential_lines.TabStop = false;
            pictureBox_equipotential_lines.Paint += pictureBox_equipotential_lines_Paint;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label_persantage);
            groupBox3.Controls.Add(trackBar_depth);
            groupBox3.Location = new Point(12, 850);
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
            groupBox4.Location = new Point(380, 850);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(451, 114);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Параметры системы";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 13.8F);
            label7.Location = new Point(406, 33);
            label7.Name = "label7";
            label7.Size = new Size(44, 26);
            label7.TabIndex = 8;
            label7.Text = "Кл.";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 13.8F);
            label6.Location = new Point(192, 74);
            label6.Name = "label6";
            label6.Size = new Size(33, 26);
            label6.TabIndex = 7;
            label6.Text = "м.";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 13.8F);
            label5.Location = new Point(192, 33);
            label5.Name = "label5";
            label5.Size = new Size(33, 26);
            label5.TabIndex = 6;
            label5.Text = "м.";
            // 
            // textBox_q
            // 
            textBox_q.Font = new Font("Times New Roman", 13.8F);
            textBox_q.Location = new Point(275, 30);
            textBox_q.Name = "textBox_q";
            textBox_q.Size = new Size(125, 34);
            textBox_q.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 13.8F);
            label4.Location = new Point(228, 33);
            label4.Name = "label4";
            label4.Size = new Size(41, 26);
            label4.TabIndex = 4;
            label4.Text = "Q: ";
            // 
            // textBox_r
            // 
            textBox_r.Font = new Font("Times New Roman", 13.8F);
            textBox_r.Location = new Point(61, 71);
            textBox_r.Name = "textBox_r";
            textBox_r.Size = new Size(125, 34);
            textBox_r.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 13.8F);
            label3.Location = new Point(6, 74);
            label3.Name = "label3";
            label3.Size = new Size(39, 26);
            label3.TabIndex = 2;
            label3.Text = "R: ";
            // 
            // textBox_h
            // 
            textBox_h.Font = new Font("Times New Roman", 13.8F);
            textBox_h.Location = new Point(61, 30);
            textBox_h.Name = "textBox_h";
            textBox_h.Size = new Size(125, 34);
            textBox_h.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F);
            label2.Location = new Point(6, 33);
            label2.Name = "label2";
            label2.Size = new Size(45, 26);
            label2.TabIndex = 0;
            label2.Text = "H:  ";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(label_depth_z);
            groupBox5.Controls.Add(trackBar_edit_depth_z);
            groupBox5.Location = new Point(1065, 850);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(355, 114);
            groupBox5.TabIndex = 4;
            groupBox5.TabStop = false;
            groupBox5.Text = "Уровень, отображаемых изолиний";
            // 
            // label_depth_z
            // 
            label_depth_z.AutoSize = true;
            label_depth_z.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label_depth_z.Location = new Point(260, 48);
            label_depth_z.Name = "label_depth_z";
            label_depth_z.Size = new Size(71, 26);
            label_depth_z.TabIndex = 1;
            label_depth_z.Text = "z: 0 м.";
            // 
            // trackBar_edit_depth_z
            // 
            trackBar_edit_depth_z.Location = new Point(6, 48);
            trackBar_edit_depth_z.Maximum = 100;
            trackBar_edit_depth_z.Name = "trackBar_edit_depth_z";
            trackBar_edit_depth_z.Size = new Size(248, 56);
            trackBar_edit_depth_z.TabIndex = 0;
            trackBar_edit_depth_z.Scroll += trackBar_edit_depth_z_Scroll;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(textBox_n_r);
            groupBox6.Controls.Add(label10);
            groupBox6.Controls.Add(textBox_n_z);
            groupBox6.Controls.Add(label11);
            groupBox6.Location = new Point(837, 850);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(222, 114);
            groupBox6.TabIndex = 5;
            groupBox6.TabStop = false;
            groupBox6.Text = "Параметры разбиения";
            // 
            // textBox_n_r
            // 
            textBox_n_r.Font = new Font("Times New Roman", 13.8F);
            textBox_n_r.Location = new Point(82, 70);
            textBox_n_r.Name = "textBox_n_r";
            textBox_n_r.Size = new Size(125, 34);
            textBox_n_r.TabIndex = 11;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 13.8F);
            label10.Location = new Point(9, 74);
            label10.Name = "label10";
            label10.Size = new Size(60, 26);
            label10.TabIndex = 10;
            label10.Text = "N_r: ";
            // 
            // textBox_n_z
            // 
            textBox_n_z.Font = new Font("Times New Roman", 13.8F);
            textBox_n_z.Location = new Point(82, 30);
            textBox_n_z.Name = "textBox_n_z";
            textBox_n_z.Size = new Size(125, 34);
            textBox_n_z.TabIndex = 9;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 13.8F);
            label11.Location = new Point(9, 33);
            label11.Name = "label11";
            label11.Size = new Size(67, 26);
            label11.TabIndex = 8;
            label11.Text = "N_z:  ";
            // 
            // button_culc
            // 
            button_culc.Cursor = Cursors.Hand;
            button_culc.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button_culc.Location = new Point(1426, 860);
            button_culc.Name = "button_culc";
            button_culc.Size = new Size(156, 104);
            button_culc.TabIndex = 6;
            button_culc.Text = "Рассчитать";
            button_culc.UseVisualStyleBackColor = true;
            button_culc.Click += button_culc_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1594, 971);
            Controls.Add(button_culc);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Распределение электростатического потенциала";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox_system).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox_equipotential_lines).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar_depth).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar_edit_depth_z).EndInit();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private PictureBox pictureBox_system;
        private GroupBox groupBox2;
        private PictureBox pictureBox_equipotential_lines;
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
        private GroupBox groupBox5;
        private Label label_depth_z;
        private TrackBar trackBar_edit_depth_z;
        private GroupBox groupBox6;
        private TextBox textBox_n_r;
        private Label label10;
        private TextBox textBox_n_z;
        private Label label11;
        private Button button_culc;
    }
}
