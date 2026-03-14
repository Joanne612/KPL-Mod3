namespace Modul3_103022400224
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
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            comboBox1.Location = new Point(118, 211);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(194, 40);
            comboBox1.TabIndex = 0;
            comboBox1.Click += Konversi;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            comboBox2.Location = new Point(118, 328);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(194, 40);
            comboBox2.TabIndex = 1;
            comboBox2.Click += Konversi;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(146, 163);
            label1.Name = "label1";
            label1.Size = new Size(144, 32);
            label1.TabIndex = 2;
            label1.Text = "Satuan Awal";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(141, 293);
            label2.Name = "label2";
            label2.Size = new Size(149, 32);
            label2.TabIndex = 3;
            label2.Text = "Satuan Akhir";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(535, 163);
            label3.Name = "label3";
            label3.Size = new Size(119, 32);
            label3.TabIndex = 4;
            label3.Text = "Nilai Awal";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(535, 293);
            label4.Name = "label4";
            label4.Size = new Size(124, 32);
            label4.TabIndex = 5;
            label4.Text = "Nilai Akhir";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(524, 211);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(369, 39);
            textBox1.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(524, 329);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(369, 39);
            textBox2.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(1004, 207);
            button1.Name = "button1";
            button1.Size = new Size(150, 46);
            button1.TabIndex = 8;
            button1.Text = "Convert";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1401, 726);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
    }
}
