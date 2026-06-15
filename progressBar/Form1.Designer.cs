namespace progressBar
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
            components = new System.ComponentModel.Container();
            progressBar1 = new ProgressBar();
            errorProvider1 = new ErrorProvider(components);
            progressBar2 = new ProgressBar();
            progressBar3 = new ProgressBar();
            checkBox3 = new CheckBox();
            checkBox6 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox5 = new CheckBox();
            checkBox4 = new CheckBox();
            checkBox1 = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.ForeColor = Color.FromArgb(255, 255, 128);
            progressBar1.Location = new Point(44, 50);
            progressBar1.Margin = new Padding(4);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(468, 29);
            progressBar1.TabIndex = 5;
            progressBar1.Click += progressBar1_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // progressBar2
            // 
            progressBar2.ForeColor = Color.FromArgb(128, 128, 255);
            progressBar2.Location = new Point(44, 142);
            progressBar2.Name = "progressBar2";
            progressBar2.Size = new Size(468, 29);
            progressBar2.TabIndex = 1;
            // 
            // progressBar3
            // 
            progressBar3.ForeColor = Color.Purple;
            progressBar3.Location = new Point(44, 237);
            progressBar3.Name = "progressBar3";
            progressBar3.Size = new Size(468, 29);
            progressBar3.TabIndex = 2;
            progressBar3.Click += progressBar3_Click;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(44, 284);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(164, 24);
            checkBox3.TabIndex = 3;
            checkBox3.Tag = "";
            checkBox3.Text = "Зупинити 3-потік\r\n";
            checkBox3.UseVisualStyleBackColor = true;
            checkBox3.CheckedChanged += checkBox1_CheckedChanged;
            checkBox3.Click += checkBox3_CheckedChanged;
            // 
            // checkBox6
            // 
            checkBox6.AutoSize = true;
            checkBox6.Location = new Point(274, 284);
            checkBox6.Name = "checkBox6";
            checkBox6.Size = new Size(207, 24);
            checkBox6.TabIndex = 4;
            checkBox6.Tag = "";
            checkBox6.Text = "Призупинити 3-й потік";
            checkBox6.UseVisualStyleBackColor = true;
            checkBox6.CheckedChanged += checkBox6_CheckedChanged;
            checkBox6.Click += checkBox7_CheckedChanged;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(44, 187);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(165, 24);
            checkBox2.TabIndex = 5;
            checkBox2.Tag = "";
            checkBox2.Text = "Зупинити 2-потік";
            checkBox2.TextAlign = ContentAlignment.MiddleCenter;
            checkBox2.UseVisualStyleBackColor = true;
            checkBox2.CheckedChanged += checkBox3_CheckedChanged;
            checkBox2.Click += checkBox2_CheckedChanged;
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Location = new Point(274, 187);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(208, 24);
            checkBox5.TabIndex = 6;
            checkBox5.Tag = "";
            checkBox5.Text = "Призупинити 2-й потік";
            checkBox5.UseVisualStyleBackColor = true;
            checkBox5.CheckedChanged += checkBox5_CheckedChanged;
            checkBox5.Click += checkBox4_CheckedChanged;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(274, 86);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(206, 24);
            checkBox4.TabIndex = 7;
            checkBox4.Tag = "";
            checkBox4.Text = "Призупинити 1-й потік";
            checkBox4.UseVisualStyleBackColor = true;
            checkBox4.CheckedChanged += checkBox4_CheckedChanged;
            checkBox4.Click += checkBox2_CheckedChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(44, 88);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(157, 24);
            checkBox1.TabIndex = 9;
            checkBox1.Tag = "";
            checkBox1.Text = "Запустити потік";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox7_CheckedChanged;
            checkBox1.Click += checkBox1_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(555, 349);
            Controls.Add(checkBox1);
            Controls.Add(checkBox4);
            Controls.Add(checkBox5);
            Controls.Add(checkBox2);
            Controls.Add(checkBox6);
            Controls.Add(checkBox3);
            Controls.Add(progressBar3);
            Controls.Add(progressBar2);
            Controls.Add(progressBar1);
            Font = new Font("Lucida Calligraphy", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.DarkSlateGray;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Танцюючі прогрес-бари.";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBar1;
        private ErrorProvider errorProvider1;
        private ProgressBar progressBar2;
        private ProgressBar progressBar3;
        private CheckBox checkBox3;
        private CheckBox checkBox6;
        private CheckBox checkBox4;
        private CheckBox checkBox5;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
    }
}
