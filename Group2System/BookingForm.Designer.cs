namespace Group2System
{
    partial class BookingForm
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
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            label12 = new Label();
            textBox9 = new TextBox();
            button2 = new Button();
            button1 = new Button();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            comboBox5 = new ComboBox();
            comboBox6 = new ComboBox();
            comboBox7 = new ComboBox();
            comboBox8 = new ComboBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            label3 = new Label();
            comboBox4 = new ComboBox();
            comboBox3 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(760, 808);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(comboBox4);
            panel2.Controls.Add(comboBox3);
            panel2.Controls.Add(comboBox2);
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(textBox4);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(textBox1);
            panel2.Location = new Point(0, 151);
            panel2.Name = "panel2";
            panel2.Size = new Size(760, 657);
            panel2.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(label12);
            panel3.Controls.Add(textBox9);
            panel3.Controls.Add(button2);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(comboBox5);
            panel3.Controls.Add(comboBox6);
            panel3.Controls.Add(comboBox7);
            panel3.Controls.Add(comboBox8);
            panel3.Controls.Add(textBox5);
            panel3.Controls.Add(textBox6);
            panel3.Controls.Add(textBox7);
            panel3.Controls.Add(textBox8);
            panel3.Location = new Point(-1, -1);
            panel3.Name = "panel3";
            panel3.Size = new Size(760, 657);
            panel3.TabIndex = 11;
            panel3.Paint += panel3_Paint;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(72, 424);
            label12.Name = "label12";
            label12.Size = new Size(138, 17);
            label12.TabIndex = 21;
            label12.Text = "MESSAGE (OPTIONAL)";
            // 
            // textBox9
            // 
            textBox9.BackColor = Color.White;
            textBox9.BorderStyle = BorderStyle.FixedSingle;
            textBox9.Location = new Point(72, 444);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(615, 27);
            textBox9.TabIndex = 20;
            // 
            // button2
            // 
            button2.BackColor = Color.Maroon;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.White;
            button2.Location = new Point(593, 553);
            button2.Name = "button2";
            button2.Size = new Size(94, 42);
            button2.TabIndex = 19;
            button2.Text = "Submit";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(473, 553);
            button1.Name = "button1";
            button1.Size = new Size(94, 42);
            button1.TabIndex = 18;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(407, 300);
            label11.Name = "label11";
            label11.Size = new Size(119, 17);
            label11.TabIndex = 17;
            label11.Text = "VENUE LOCATION*";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(72, 300);
            label10.Name = "label10";
            label10.Size = new Size(105, 17);
            label10.TabIndex = 16;
            label10.Text = "EVENT STYLING*";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(407, 211);
            label9.Name = "label9";
            label9.Size = new Size(194, 17);
            label9.TabIndex = 15;
            label9.Text = "PREPARED CATERING PACKAGE*";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(72, 206);
            label8.Name = "label8";
            label8.Size = new Size(129, 17);
            label8.TabIndex = 14;
            label8.Text = "ESTIMATED GUESTS*";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(407, 117);
            label7.Name = "label7";
            label7.Size = new Size(84, 17);
            label7.TabIndex = 13;
            label7.Text = "EVENT TYPE*";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(72, 117);
            label6.Name = "label6";
            label6.Size = new Size(127, 17);
            label6.TabIndex = 12;
            label6.Text = "CONTACT NUMBER*";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(407, 45);
            label5.Name = "label5";
            label5.Size = new Size(108, 17);
            label5.TabIndex = 11;
            label5.Text = "EMAIL ADDRESS*";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(72, 45);
            label4.Name = "label4";
            label4.Size = new Size(81, 17);
            label4.TabIndex = 10;
            label4.Text = "FULL NAME*";
            // 
            // comboBox5
            // 
            comboBox5.FormattingEnabled = true;
            comboBox5.Location = new Point(407, 320);
            comboBox5.Name = "comboBox5";
            comboBox5.Size = new Size(264, 28);
            comboBox5.TabIndex = 9;
            comboBox5.SelectedIndexChanged += comboBox5_SelectedIndexChanged;
            // 
            // comboBox6
            // 
            comboBox6.FormattingEnabled = true;
            comboBox6.Location = new Point(72, 320);
            comboBox6.Name = "comboBox6";
            comboBox6.Size = new Size(264, 28);
            comboBox6.TabIndex = 8;
            // 
            // comboBox7
            // 
            comboBox7.FormattingEnabled = true;
            comboBox7.Items.AddRange(new object[] { "Imperial Maroon Feast", "Classic Champagne Buffet", "Intimate Soiree Plated", "Grand Royal Debutante Gala", "Executive and Family Celebration" });
            comboBox7.Location = new Point(407, 231);
            comboBox7.Name = "comboBox7";
            comboBox7.Size = new Size(264, 28);
            comboBox7.TabIndex = 7;
            // 
            // comboBox8
            // 
            comboBox8.FormattingEnabled = true;
            comboBox8.Items.AddRange(new object[] { "Wedding", "Debut", "Corporate", "Kiddie Party", "Private Event" });
            comboBox8.Location = new Point(407, 140);
            comboBox8.Name = "comboBox8";
            comboBox8.Size = new Size(264, 28);
            comboBox8.TabIndex = 6;
            comboBox8.Text = "Wedding";
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.White;
            textBox5.BorderStyle = BorderStyle.FixedSingle;
            textBox5.Location = new Point(407, 65);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(264, 27);
            textBox5.TabIndex = 5;
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.White;
            textBox6.BorderStyle = BorderStyle.FixedSingle;
            textBox6.Location = new Point(72, 140);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(264, 27);
            textBox6.TabIndex = 4;
            // 
            // textBox7
            // 
            textBox7.BackColor = Color.White;
            textBox7.BorderStyle = BorderStyle.FixedSingle;
            textBox7.Location = new Point(72, 226);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(264, 27);
            textBox7.TabIndex = 3;
            // 
            // textBox8
            // 
            textBox8.BackColor = Color.White;
            textBox8.BorderStyle = BorderStyle.FixedSingle;
            textBox8.Location = new Point(72, 65);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(264, 27);
            textBox8.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(72, 77);
            label3.Name = "label3";
            label3.Size = new Size(81, 17);
            label3.TabIndex = 10;
            label3.Text = "FULL NAME*";
            // 
            // comboBox4
            // 
            comboBox4.FormattingEnabled = true;
            comboBox4.Location = new Point(407, 419);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(264, 28);
            comboBox4.TabIndex = 9;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(72, 419);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(264, 28);
            comboBox3.TabIndex = 8;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(407, 309);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(264, 28);
            comboBox2.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(407, 206);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(264, 28);
            comboBox1.TabIndex = 6;
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.White;
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Location = new Point(407, 107);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(264, 27);
            textBox4.TabIndex = 5;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Location = new Point(72, 206);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(264, 27);
            textBox3.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Location = new Point(72, 309);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(264, 27);
            textBox2.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(72, 107);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(264, 27);
            textBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(35, 81);
            label2.Name = "label2";
            label2.Size = new Size(256, 38);
            label2.TabIndex = 1;
            label2.Text = "Plan Your Event";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Maroon;
            label1.Location = new Point(30, 44);
            label1.Name = "label1";
            label1.Size = new Size(149, 23);
            label1.TabIndex = 0;
            label1.Text = "Event Reservation";
            // 
            // BookingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 808);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "BookingForm";
            Text = "BookingForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private ComboBox comboBox1;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label2;
        private Panel panel3;
        private Label label6;
        private Label label5;
        private Label label4;
        private ComboBox comboBox5;
        private ComboBox comboBox6;
        private ComboBox comboBox7;
        private ComboBox comboBox8;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
        private Label label3;
        private ComboBox comboBox4;
        private ComboBox comboBox3;
        private ComboBox comboBox2;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Button button1;
        private Button button2;
        private Label label12;
        private TextBox textBox9;
    }
}