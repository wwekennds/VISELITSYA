namespace WindowsFormsViselProjectClient
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonAuthorisation = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxUsReg = new System.Windows.Forms.TextBox();
            this.textBoxPasReg = new System.Windows.Forms.TextBox();
            this.textBoxUsAu = new System.Windows.Forms.TextBox();
            this.textBoxPasAu = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonRegister = new System.Windows.Forms.Button();
            this.buttonExitProgram = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.buttonCheckCode = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonAuthorisation
            // 
            this.buttonAuthorisation.Location = new System.Drawing.Point(586, 256);
            this.buttonAuthorisation.Name = "buttonAuthorisation";
            this.buttonAuthorisation.Size = new System.Drawing.Size(152, 82);
            this.buttonAuthorisation.TabIndex = 1;
            this.buttonAuthorisation.Text = "Войти";
            this.buttonAuthorisation.UseVisualStyleBackColor = true;
            this.buttonAuthorisation.Click += new System.EventHandler(this.buttonAuthorisation_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(58, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Регистрация";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(586, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Авторизация";
            // 
            // textBoxUsReg
            // 
            this.textBoxUsReg.Location = new System.Drawing.Point(61, 127);
            this.textBoxUsReg.Name = "textBoxUsReg";
            this.textBoxUsReg.Size = new System.Drawing.Size(152, 20);
            this.textBoxUsReg.TabIndex = 4;
            this.textBoxUsReg.TextChanged += new System.EventHandler(this.textBoxUsReg_TextChanged);
            this.textBoxUsReg.Enter += new System.EventHandler(this.textBoxUsReg_Enter);
            this.textBoxUsReg.Leave += new System.EventHandler(this.textBoxUsReg_Leave);
            // 
            // textBoxPasReg
            // 
            this.textBoxPasReg.Location = new System.Drawing.Point(61, 172);
            this.textBoxPasReg.Name = "textBoxPasReg";
            this.textBoxPasReg.Size = new System.Drawing.Size(152, 20);
            this.textBoxPasReg.TabIndex = 5;
            this.textBoxPasReg.TextChanged += new System.EventHandler(this.textBoxPasReg_TextChanged);
            this.textBoxPasReg.Enter += new System.EventHandler(this.textBoxPasReg_Enter);
            this.textBoxPasReg.Leave += new System.EventHandler(this.textBoxPasReg_Leave);
            // 
            // textBoxUsAu
            // 
            this.textBoxUsAu.Location = new System.Drawing.Point(586, 127);
            this.textBoxUsAu.Name = "textBoxUsAu";
            this.textBoxUsAu.Size = new System.Drawing.Size(152, 20);
            this.textBoxUsAu.TabIndex = 6;
            this.textBoxUsAu.TextChanged += new System.EventHandler(this.textBoxUsAu_TextChanged);
            this.textBoxUsAu.Enter += new System.EventHandler(this.textBoxUsAu_Enter);
            this.textBoxUsAu.Leave += new System.EventHandler(this.textBoxUsAu_Leave);
            // 
            // textBoxPasAu
            // 
            this.textBoxPasAu.Location = new System.Drawing.Point(586, 166);
            this.textBoxPasAu.Name = "textBoxPasAu";
            this.textBoxPasAu.Size = new System.Drawing.Size(152, 20);
            this.textBoxPasAu.TabIndex = 7;
            this.textBoxPasAu.TextChanged += new System.EventHandler(this.textBoxPasAu_TextChanged);
            this.textBoxPasAu.Enter += new System.EventHandler(this.textBoxPasAu_Enter);
            this.textBoxPasAu.Leave += new System.EventHandler(this.textBoxPasAu_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(61, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Username";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(61, 156);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Password";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(586, 108);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Username";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(586, 150);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Password";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(201, 18);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(438, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Привествуем в игре Виселица! Перед началом игры пожалуйтса войдите в систему.";
            // 
            // buttonRegister
            // 
            this.buttonRegister.Location = new System.Drawing.Point(61, 256);
            this.buttonRegister.Name = "buttonRegister";
            this.buttonRegister.Size = new System.Drawing.Size(152, 82);
            this.buttonRegister.TabIndex = 13;
            this.buttonRegister.Text = "Регистрация";
            this.buttonRegister.UseVisualStyleBackColor = true;
            this.buttonRegister.Click += new System.EventHandler(this.buttonRegister_Click);
            // 
            // buttonExitProgram
            // 
            this.buttonExitProgram.Location = new System.Drawing.Point(219, 369);
            this.buttonExitProgram.Name = "buttonExitProgram";
            this.buttonExitProgram.Size = new System.Drawing.Size(361, 71);
            this.buttonExitProgram.TabIndex = 14;
            this.buttonExitProgram.Text = "Выход";
            this.buttonExitProgram.UseVisualStyleBackColor = true;
            this.buttonExitProgram.Click += new System.EventHandler(this.buttonExitProgram_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(61, 198);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(32, 13);
            this.label8.TabIndex = 16;
            this.label8.Text = "Email";
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Location = new System.Drawing.Point(61, 217);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(152, 20);
            this.textBoxEmail.TabIndex = 15;
            this.textBoxEmail.TextChanged += new System.EventHandler(this.textBoxEmail_TextChanged);
            this.textBoxEmail.Enter += new System.EventHandler(this.textBoxEmail_Enter);
            this.textBoxEmail.Leave += new System.EventHandler(this.textBoxEmail_Leave);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(589, 217);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(70, 20);
            this.textBox1.TabIndex = 17;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(586, 198);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 13);
            this.label9.TabIndex = 18;
            this.label9.Text = "Enter your code";
            // 
            // buttonCheckCode
            // 
            this.buttonCheckCode.Location = new System.Drawing.Point(666, 217);
            this.buttonCheckCode.Name = "buttonCheckCode";
            this.buttonCheckCode.Size = new System.Drawing.Size(75, 20);
            this.buttonCheckCode.TabIndex = 19;
            this.buttonCheckCode.Text = "Check";
            this.buttonCheckCode.UseVisualStyleBackColor = true;
            this.buttonCheckCode.Click += new System.EventHandler(this.buttonCheckCode_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonCheckCode);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textBoxEmail);
            this.Controls.Add(this.buttonExitProgram);
            this.Controls.Add(this.buttonRegister);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxPasAu);
            this.Controls.Add(this.textBoxUsAu);
            this.Controls.Add(this.textBoxPasReg);
            this.Controls.Add(this.textBoxUsReg);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonAuthorisation);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button buttonAuthorisation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxUsReg;
        private System.Windows.Forms.TextBox textBoxPasReg;
        private System.Windows.Forms.TextBox textBoxUsAu;
        private System.Windows.Forms.TextBox textBoxPasAu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonRegister;
        private System.Windows.Forms.Button buttonExitProgram;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button buttonCheckCode;
    }
}

