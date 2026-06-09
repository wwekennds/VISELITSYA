namespace WindowsFormsViselProjectClient
{
    partial class Form3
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
            this.textBoxInputLetter = new System.Windows.Forms.TextBox();
            this.textBoxCondition = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonStartGame = new System.Windows.Forms.Button();
            this.buttonSendLetter = new System.Windows.Forms.Button();
            this.listBoxInfoFromServer = new System.Windows.Forms.ListBox();
            this.buttonExitToLobby = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxInputLetter
            // 
            this.textBoxInputLetter.Location = new System.Drawing.Point(18, 30);
            this.textBoxInputLetter.Name = "textBoxInputLetter";
            this.textBoxInputLetter.Size = new System.Drawing.Size(204, 20);
            this.textBoxInputLetter.TabIndex = 1;
            this.textBoxInputLetter.TextChanged += new System.EventHandler(this.textBoxInputLetter_TextChanged);
            // 
            // textBoxCondition
            // 
            this.textBoxCondition.Location = new System.Drawing.Point(683, 151);
            this.textBoxCondition.Multiline = true;
            this.textBoxCondition.Name = "textBoxCondition";
            this.textBoxCondition.Size = new System.Drawing.Size(117, 254);
            this.textBoxCondition.TabIndex = 2;
            this.textBoxCondition.TextChanged += new System.EventHandler(this.textBoxCondition_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(202, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Впишите букву для угадывания слова:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 134);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(153, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Информация от компьютера";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(701, 134);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Ваше состояние";
            // 
            // buttonStartGame
            // 
            this.buttonStartGame.Location = new System.Drawing.Point(247, 9);
            this.buttonStartGame.Name = "buttonStartGame";
            this.buttonStartGame.Size = new System.Drawing.Size(144, 41);
            this.buttonStartGame.TabIndex = 11;
            this.buttonStartGame.Text = "Старт";
            this.buttonStartGame.UseVisualStyleBackColor = true;
            this.buttonStartGame.Click += new System.EventHandler(this.buttonStartGame_Click_1);
            // 
            // buttonSendLetter
            // 
            this.buttonSendLetter.Location = new System.Drawing.Point(16, 56);
            this.buttonSendLetter.Name = "buttonSendLetter";
            this.buttonSendLetter.Size = new System.Drawing.Size(375, 67);
            this.buttonSendLetter.TabIndex = 12;
            this.buttonSendLetter.Text = "Отправить";
            this.buttonSendLetter.UseVisualStyleBackColor = true;
            this.buttonSendLetter.Click += new System.EventHandler(this.buttonSendLetter_Click_1);
            // 
            // listBoxInfoFromServer
            // 
            this.listBoxInfoFromServer.FormattingEnabled = true;
            this.listBoxInfoFromServer.Location = new System.Drawing.Point(16, 151);
            this.listBoxInfoFromServer.Name = "listBoxInfoFromServer";
            this.listBoxInfoFromServer.Size = new System.Drawing.Size(640, 290);
            this.listBoxInfoFromServer.TabIndex = 13;
            this.listBoxInfoFromServer.SelectedIndexChanged += new System.EventHandler(this.listBoxInfoFromServer_SelectedIndexChanged_1);
            // 
            // buttonExitToLobby
            // 
            this.buttonExitToLobby.Location = new System.Drawing.Point(683, 13);
            this.buttonExitToLobby.Name = "buttonExitToLobby";
            this.buttonExitToLobby.Size = new System.Drawing.Size(108, 79);
            this.buttonExitToLobby.TabIndex = 14;
            this.buttonExitToLobby.Text = "Exit to lobby";
            this.buttonExitToLobby.UseVisualStyleBackColor = true;
            this.buttonExitToLobby.Click += new System.EventHandler(this.buttonExitToLobby_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 450);
            this.Controls.Add(this.buttonExitToLobby);
            this.Controls.Add(this.listBoxInfoFromServer);
            this.Controls.Add(this.buttonSendLetter);
            this.Controls.Add(this.buttonStartGame);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxCondition);
            this.Controls.Add(this.textBoxInputLetter);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBoxInputLetter;
        private System.Windows.Forms.TextBox textBoxCondition;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonStartGame;
        private System.Windows.Forms.Button buttonSendLetter;
        private System.Windows.Forms.ListBox listBoxInfoFromServer;
        private System.Windows.Forms.Button buttonExitToLobby;
    }
}