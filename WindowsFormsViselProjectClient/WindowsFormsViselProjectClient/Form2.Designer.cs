namespace WindowsFormsViselProjectClient
{
    partial class Form2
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
            this.label1 = new System.Windows.Forms.Label();
            this.buttonPlayWithComputer = new System.Windows.Forms.Button();
            this.buttonInfoPlayer = new System.Windows.Forms.Button();
            this.buttonTopPlayers = new System.Windows.Forms.Button();
            this.buttonExitToFirst = new System.Windows.Forms.Button();
            this.buttonSendMessage = new System.Windows.Forms.Button();
            this.textBoxMessageToSend = new System.Windows.Forms.TextBox();
            this.buttonConnect = new System.Windows.Forms.Button();
            this.listBoxChat = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            // 
            // buttonPlayWithComputer
            // 
            this.buttonPlayWithComputer.Location = new System.Drawing.Point(15, 37);
            this.buttonPlayWithComputer.Name = "buttonPlayWithComputer";
            this.buttonPlayWithComputer.Size = new System.Drawing.Size(413, 52);
            this.buttonPlayWithComputer.TabIndex = 1;
            this.buttonPlayWithComputer.Text = "Одиночная игра";
            this.buttonPlayWithComputer.UseVisualStyleBackColor = true;
            this.buttonPlayWithComputer.Click += new System.EventHandler(this.buttonPlayWithComputer_Click);
            // 
            // buttonInfoPlayer
            // 
            this.buttonInfoPlayer.Location = new System.Drawing.Point(15, 216);
            this.buttonInfoPlayer.Name = "buttonInfoPlayer";
            this.buttonInfoPlayer.Size = new System.Drawing.Size(195, 52);
            this.buttonInfoPlayer.TabIndex = 3;
            this.buttonInfoPlayer.Text = "Профиль";
            this.buttonInfoPlayer.UseVisualStyleBackColor = true;
            this.buttonInfoPlayer.Click += new System.EventHandler(this.buttonInfoPlayer_Click);
            // 
            // buttonTopPlayers
            // 
            this.buttonTopPlayers.Location = new System.Drawing.Point(233, 216);
            this.buttonTopPlayers.Name = "buttonTopPlayers";
            this.buttonTopPlayers.Size = new System.Drawing.Size(195, 52);
            this.buttonTopPlayers.TabIndex = 4;
            this.buttonTopPlayers.Text = "Топ Игроки";
            this.buttonTopPlayers.UseVisualStyleBackColor = true;
            this.buttonTopPlayers.Click += new System.EventHandler(this.buttonTopPlayers_Click);
            // 
            // buttonExitToFirst
            // 
            this.buttonExitToFirst.Location = new System.Drawing.Point(15, 298);
            this.buttonExitToFirst.Name = "buttonExitToFirst";
            this.buttonExitToFirst.Size = new System.Drawing.Size(413, 52);
            this.buttonExitToFirst.TabIndex = 5;
            this.buttonExitToFirst.Text = "Выход";
            this.buttonExitToFirst.UseVisualStyleBackColor = true;
            this.buttonExitToFirst.Click += new System.EventHandler(this.buttonExitToFirst_Click);
            // 
            // buttonSendMessage
            // 
            this.buttonSendMessage.Location = new System.Drawing.Point(701, 37);
            this.buttonSendMessage.Name = "buttonSendMessage";
            this.buttonSendMessage.Size = new System.Drawing.Size(75, 69);
            this.buttonSendMessage.TabIndex = 7;
            this.buttonSendMessage.Text = "Send massage";
            this.buttonSendMessage.UseVisualStyleBackColor = true;
            this.buttonSendMessage.Click += new System.EventHandler(this.buttonSendMessage_Click);
            // 
            // textBoxMessageToSend
            // 
            this.textBoxMessageToSend.Location = new System.Drawing.Point(454, 37);
            this.textBoxMessageToSend.Multiline = true;
            this.textBoxMessageToSend.Name = "textBoxMessageToSend";
            this.textBoxMessageToSend.Size = new System.Drawing.Size(241, 69);
            this.textBoxMessageToSend.TabIndex = 8;
            this.textBoxMessageToSend.TextChanged += new System.EventHandler(this.textBoxMessageToSend_TextChanged);
            // 
            // buttonConnect
            // 
            this.buttonConnect.Location = new System.Drawing.Point(15, 123);
            this.buttonConnect.Name = "buttonConnect";
            this.buttonConnect.Size = new System.Drawing.Size(413, 56);
            this.buttonConnect.TabIndex = 9;
            this.buttonConnect.Text = "Connect to chat";
            this.buttonConnect.UseVisualStyleBackColor = true;
            this.buttonConnect.Click += new System.EventHandler(this.buttonConnect_Click);
            // 
            // listBoxChat
            // 
            this.listBoxChat.FormattingEnabled = true;
            this.listBoxChat.Location = new System.Drawing.Point(454, 122);
            this.listBoxChat.Name = "listBoxChat";
            this.listBoxChat.Size = new System.Drawing.Size(334, 316);
            this.listBoxChat.TabIndex = 10;
            this.listBoxChat.SelectedIndexChanged += new System.EventHandler(this.listBoxChat_SelectedIndexChanged);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.listBoxChat);
            this.Controls.Add(this.buttonConnect);
            this.Controls.Add(this.textBoxMessageToSend);
            this.Controls.Add(this.buttonSendMessage);
            this.Controls.Add(this.buttonExitToFirst);
            this.Controls.Add(this.buttonTopPlayers);
            this.Controls.Add(this.buttonInfoPlayer);
            this.Controls.Add(this.buttonPlayWithComputer);
            this.Controls.Add(this.label1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonPlayWithComputer;
        private System.Windows.Forms.Button buttonInfoPlayer;
        private System.Windows.Forms.Button buttonTopPlayers;
        private System.Windows.Forms.Button buttonExitToFirst;
        private System.Windows.Forms.Button buttonSendMessage;
        private System.Windows.Forms.TextBox textBoxMessageToSend;
        private System.Windows.Forms.Button buttonConnect;
        private System.Windows.Forms.ListBox listBoxChat;
    }
}