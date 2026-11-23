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
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_system).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_equipotential_lines).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar_depth).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox_system);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(669, 832);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Физическая система с силовыми линиями";
            // 
            // pictureBox_system
            // 
            pictureBox_system.Location = new Point(6, 26);
            pictureBox_system.Name = "pictureBox_system";
            pictureBox_system.Size = new Size(657, 800);
            pictureBox_system.TabIndex = 0;
            pictureBox_system.TabStop = false;
            pictureBox_system.Paint += pictureBox_system_Paint;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBox_equipotential_lines);
            groupBox2.Location = new Point(687, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(813, 832);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Эквипотенциальные линии";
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
            groupBox3.Size = new Size(452, 100);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Изменение глубины стержня";
            // 
            // label_persantage
            // 
            label_persantage.AutoSize = true;
            label_persantage.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label_persantage.Location = new Point(382, 35);
            label_persantage.Name = "label_persantage";
            label_persantage.Size = new Size(64, 26);
            label_persantage.TabIndex = 1;
            label_persantage.Text = "100%";
            // 
            // trackBar_depth
            // 
            trackBar_depth.Location = new Point(6, 38);
            trackBar_depth.Maximum = 100;
            trackBar_depth.Name = "trackBar_depth";
            trackBar_depth.Size = new Size(371, 56);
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
            groupBox4.Location = new Point(470, 850);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1030, 100);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Параметры системы";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 13.8F);
            label7.Location = new Point(723, 35);
            label7.Name = "label7";
            label7.Size = new Size(44, 26);
            label7.TabIndex = 8;
            label7.Text = "Кл.";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 13.8F);
            label6.Location = new Point(475, 38);
            label6.Name = "label6";
            label6.Size = new Size(33, 26);
            label6.TabIndex = 7;
            label6.Text = "м.";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 13.8F);
            label5.Location = new Point(234, 38);
            label5.Name = "label5";
            label5.Size = new Size(33, 26);
            label5.TabIndex = 6;
            label5.Text = "м.";
            // 
            // textBox_q
            // 
            textBox_q.Font = new Font("Times New Roman", 13.8F);
            textBox_q.Location = new Point(592, 32);
            textBox_q.Name = "textBox_q";
            textBox_q.Size = new Size(125, 34);
            textBox_q.TabIndex = 5;
            textBox_q.TextChanged += textBox_q_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 13.8F);
            label4.Location = new Point(545, 35);
            label4.Name = "label4";
            label4.Size = new Size(41, 26);
            label4.TabIndex = 4;
            label4.Text = "Q: ";
            // 
            // textBox_r
            // 
            textBox_r.Font = new Font("Times New Roman", 13.8F);
            textBox_r.Location = new Point(344, 35);
            textBox_r.Name = "textBox_r";
            textBox_r.Size = new Size(125, 34);
            textBox_r.TabIndex = 3;
            textBox_r.TextChanged += textBox_r_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 13.8F);
            label3.Location = new Point(299, 38);
            label3.Name = "label3";
            label3.Size = new Size(39, 26);
            label3.TabIndex = 2;
            label3.Text = "R: ";
            // 
            // textBox_h
            // 
            textBox_h.Font = new Font("Times New Roman", 13.8F);
            textBox_h.Location = new Point(103, 35);
            textBox_h.Name = "textBox_h";
            textBox_h.Size = new Size(125, 34);
            textBox_h.TabIndex = 1;
            textBox_h.TextChanged += textBox_h_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F);
            label2.Location = new Point(52, 38);
            label2.Name = "label2";
            label2.Size = new Size(45, 26);
            label2.TabIndex = 0;
            label2.Text = "H:  ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1511, 961);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Распределение электростатического потенциала";
            Shown += Form1_Shown;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox_system).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox_equipotential_lines).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar_depth).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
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
    }
}
