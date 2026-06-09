
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace WindowsFormsViselProjectClient
{
    public partial class Form3 : Form
    {
        private TcpClient client;
        private NetworkStream stream;
        private static string guessWord;


        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }



        //private static async Task SendMessageAsync(NetworkStream stream, string message)
        //{
        //    byte[] data = Encoding.UTF8.GetBytes(message);
        //    await stream.WriteAsync(data, 0, data.Length);
        //}

        //private static async Task<string> ReceiveMessageAsync(NetworkStream stream)
        //{
        //    byte[] buffer = new byte[256];
        //    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        //    return Encoding.UTF8.GetString(buffer, 0, bytesRead);
        //}


        private async Task ReadFromServer()
        {
            byte[] buffer = new byte[1024];


            while (true)
            {
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                listBoxInfoFromServer.Invoke((MethodInvoker)delegate
                {
                    listBoxInfoFromServer.Items.Add(message);
                });

                if(message.Contains("Нет такой буквы! Осталось попыток: 5"))
                {
                    textBoxCondition.Text = @"        
                     |
                     |
                     |
                     |
                     |
                     |
                     |
                     |";
                }
                else if (message.Contains("Нет такой буквы! Осталось попыток: 4"))
                {
                    textBoxCondition.Text = @"        
         _____________
                     |
                     |
                     |
                     |
                     |
                     |
                     |
                     |
                     |
                     |
         _____________";
                }
                else if (message.Contains("Нет такой буквы! Осталось попыток: 3"))
                {
                    textBoxCondition.Text = @"        
         _____________
              |      |
              |      |
             0      |
             |      |
              |      |
                     |
                     |
                     |
                     |
                     |
         _____________";
                }
                else if (message.Contains("Нет такой буквы! Осталось попыток: 2"))
                {
                    textBoxCondition.Text = @"        
         _____________
              |      |
              |      |
             0      |
             |      |
              |      |
            / \     |
                     |
                     |
                     |
                     |
         _____________";
                }
                else if (message.Contains("Нет такой буквы! Осталось попыток: 1"))
                {
                    textBoxCondition.Text = @"        
     _____________
          |      |
          |      |
         0      |
         |\     |
          |      |
        / \     |
                 |
                 |
                 |
                 |
     _____________";
                }
                else if (message.Contains("Нет такой буквы! Осталось попыток: 0"))
                {
                    textBoxCondition.Text = @"        
     _____________
          |      |
          |      |
         0      |
        /|\     |
          |      |
        / \     |
                 |
                 |
                 |
                 |
     _____________";
                }


                if (message.Contains("Результаты"))
                    break;
            }
        }

        private async void buttonSendLetter_Click_1(object sender, EventArgs e)
        {
            if (client == null || !client.Connected)
            {
                MessageBox.Show("Сначала подключитесь к серверу.");
                return;
            }

            string input = textBoxInputLetter.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(input))
            {
                byte[] data = Encoding.UTF8.GetBytes(input);
                await stream.WriteAsync(data, 0, data.Length);
                textBoxInputLetter.Clear();
            }
            else
            {
                MessageBox.Show("Введите букву.");
            }
        }

        private async void buttonStartGame_Click_1(object sender, EventArgs e)
        {
            listBoxInfoFromServer.Items.Clear();


            Button button = sender as Button; // Получаем кнопку, которая вызвала событие
            if (button != null)
            {
                button.Enabled = false; // Делаем кнопку неактивной
            }

            try
            {
                client = new TcpClient("127.0.0.1", 1234);
                stream = client.GetStream();
                byte[] buffer = new byte[1024];


                listBoxInfoFromServer.Items.Add("Подключено к серверу!");

                byte[] data = Encoding.UTF8.GetBytes(Form2.nameusernow);
                await stream.WriteAsync(data, 0, data.Length);


                await ReadFromServer();


            }
            catch (Exception ex)
            {
                listBoxInfoFromServer.Text = "Ошибка подключения: " + ex.Message;
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (button != null)
                {
                    button.Enabled = true;

                }
            }
        }

        private void textBoxOutputWord_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxInputLetter_TextChanged(object sender, EventArgs e)
        {
            if (textBoxInputLetter.Text.Length > 1)
            {
                // Если введено больше одного символа, удаляем лишние символы
                textBoxInputLetter.Text = textBoxInputLetter.Text.Substring(0, 1);
                textBoxInputLetter.SelectionStart = textBoxInputLetter.Text.Length; // Устанавливаем курсор в конец
            }
        }

        private void textBoxCondition_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBoxInfoFromServer_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void buttonExitToLobby_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


