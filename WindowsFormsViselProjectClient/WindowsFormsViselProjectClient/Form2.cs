using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using static WindowsFormsViselProjectClient.Program;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WindowsFormsViselProjectClient
{
    public partial class Form2 : Form
    {
        public static string nameusernow;

        private TcpClient client;
        private NetworkStream stream; 
        private string serverIp = "127.0.0.1"; 
        private int serverPort = 13000;
        public Form2()
        {
            InitializeComponent();
        }


        private async void buttonConnect_Click(object sender, EventArgs e)
        { 
            if (string.IsNullOrEmpty(nameusernow))
            {
                MessageBox.Show("Пожалуйста, введите имя пользователя.");
                return;
            }

            try
            {
                client = new TcpClient();
                await client.ConnectAsync(serverIp, serverPort);
                stream = client.GetStream();

                byte[] data = Encoding.UTF8.GetBytes(nameusernow);
                await stream.WriteAsync(data, 0, data.Length);

                ReceiveMessages();
                AppendMessage($"Подключено к серверу {serverIp}:{serverPort} как {nameusernow}\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");

            }
        }

        
        private async void ReceiveMessages()
        {
            byte[] buffer = new byte[1024];
            int bytesRead;

            try
            {
                while (true)
                {
                    bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0)
                    {
                        AppendMessage("Сервер разорвал соединение.\n");
                        Disconnect();
                        break;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    AppendMessage(message);
                }
            }
            catch (Exception ex)
            {
                AppendMessage($"Ошибка получения сообщений: {ex.Message}\n");
                Disconnect();
            }
        }



        private void AppendMessage(string message)
        {
            if (listBoxChat.InvokeRequired)
            {
                listBoxChat.Invoke(new Action<string>(AppendMessage), message); //Используем Invoke, чтобы обновить UI из другого потока
            }
            else
            {
                listBoxChat.Items.Add(message); //Автоматическая прокрутка к последнему сообщению.
            }
        }
        private void Disconnect()
        {
            if (client != null && client.Connected)
            {
                stream?.Close();
                client.Close();
                AppendMessage("Отключено от сервера.\n");

            }
        }

        private void DisplayMessage(string message)
        {
           
        }

        private async void buttonSendMessage_Click(object sender, EventArgs e)
        {
            string message = textBoxMessageToSend.Text.Trim();
            if (!string.IsNullOrEmpty(message))
            {
                //byte[] data = Encoding.UTF8.GetBytes($"{username}: {message}"); // Отправлять имя с сообщением на сервер не нужно, т.к. сервер сам его добавляет.
                byte[] data = Encoding.UTF8.GetBytes(message);
                try
                {
                    await stream.WriteAsync(data, 0, data.Length);
                    textBoxMessageToSend.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка отправки сообщения: {ex.Message}");
                    Disconnect();
                }
            }
        }





        private void Form2_Load(object sender, EventArgs e)
        {
            if (DataInfo.b == 1)
            {
                nameusernow = Form1.datausreg;
            }
            else if (DataInfo.b == 2)
            {
                nameusernow = Form1.datausaut;
            }

            label1.Text = $"Приветствуем, {nameusernow}!";
        }

        private void buttonPlayWithComputer_Click(object sender, EventArgs e)
        {
            DataInfo.form3.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataInfo.form4.ShowDialog();
        }

        private void buttonInfoPlayer_Click(object sender, EventArgs e)
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection();
                conn.ConnectionString = GlobalConfig.DBConnectionString;
                conn.Open();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"УПС! Произошла ошибка подключения к нашей базе данных, пожалуйтста, попробуйте еще раз! Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            string queInfoUser = $"SELECT Id, NameUser, CountWin, CountOfGames FROM Players WHERE NameUser Like '%{nameusernow}%'";
            SqlCommand cmd = new SqlCommand(queInfoUser, conn);
            SqlDataReader rdr = cmd.ExecuteReader();


            for(int i = 1; rdr.Read(); i++)
            {
                int idUs = rdr.GetInt32(0);
                string nameUs = rdr.GetString(1);
                int countwinUs = rdr.GetInt32(2);
                int countGamesUs = rdr.GetInt32(3);

                MessageBox.Show($"ID: {idUs}\nИмя: {nameUs}\nКоличество побед: {countwinUs}\nКоличество игр: {countGamesUs}", "Ваш профиль", MessageBoxButtons.OK);
            }
            rdr.Close();
            conn.Close();
        }


        private void buttonTopPlayers_Click(object sender, EventArgs e)
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection();
                conn.ConnectionString = GlobalConfig.DBConnectionString;
                conn.Open();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"УПС! Произошла ошибка подключения к нашей базе данных, пожалуйтста, попробуйте еще раз! Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            string queGetTopPlayer = "SELECT TOP 10 Id, NameUser, CountWin FROM Players ORDER By CountWin DESC";

            SqlCommand cmd = new SqlCommand(queGetTopPlayer, conn);
            SqlDataReader rdr = cmd.ExecuteReader();


            List<object> list = new List<object>();

            for (int i = 1, j = 0; rdr.Read(); i++, j++)
            {
                int idUs = rdr.GetInt32(0);
                string nameUs = rdr.GetString(1);
                int countwinUs = rdr.GetInt32(2);

                list.Insert(j, $"\tТоп: {i}\tID: {idUs}\tИмя: {nameUs}\tКоличество побед: {countwinUs}");
                
            }

            string result = string.Join("\n", list);
            MessageBox.Show($"{result}", "Топ игроков игры Виселится", MessageBoxButtons.OK);
            

            rdr.Close();
            conn.Close();
        }

        private void buttonExitToFirst_Click(object sender, EventArgs e)
        {
            Disconnect();
            this.Close();
        }


        private void textBoxMessageToSend_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBoxChat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
