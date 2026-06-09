using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Xml.Linq;


namespace WindowsFormsViselProjectServer
{
    public partial class Form1 : Form
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 1234);

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public async Task StartServerAsync()
        {

            listener.Start();
            listBoxInformation.Items.Add("Сервер запущен...");

            while (true)
            {
                var client = await listener.AcceptTcpClientAsync();
                await Task.Run(() => HandleClientAsync(client));

            }

        }

        private async Task HandleClientAsync(TcpClient client)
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

            using (client)
            {
                int WinOrNo = 0;
                int countTry = 0;
                NetworkStream stream = client.GetStream();


                Random rand = new Random();

                int randnumbforword = rand.Next(1, 9);
                string gWord = "";

                string querry = $"SELECT Word FROM WordsTable WHERE IdWord = {randnumbforword}";

                SqlCommand cmd = new SqlCommand(querry, conn);
                SqlDataReader rdr = cmd.ExecuteReader();

                for (int i = 1; rdr.Read(); i++)
                {
                    gWord = rdr.GetString(0);
                }
                rdr.Close();


                byte[] bufferGetName = new byte[1024];
                int bytesReadNU = await stream.ReadAsync(bufferGetName, 0, bufferGetName.Length);
                string nameuser = Encoding.UTF8.GetString(bufferGetName, 0, bytesReadNU).Trim();


                byte[] dataOne = new byte[1024];
                char[] mass = gWord.ToCharArray();
                char[] mass_ = new string('_', mass.Length).ToCharArray();
                int attempts = 6;


                string message = "Угадайте слово: " + new string(mass_) + "\n";
                byte[] data = Encoding.UTF8.GetBytes(message);
                await stream.WriteAsync(data, 0, data.Length);

                string namep1 = nameuser;
                string namep2 = "Computer";

                string winnername = "";

                while (attempts > 0)
                {
                    byte[] buffer = new byte[1024];
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    string input = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                    if (input.Length == 0) continue;

                    char letter = input[0];
                    bool correctGuess = false;

                    for (int i = 0; i < gWord.Length; i++)
                    {
                        if (letter == mass[i])
                        {
                            mass_[i] = gWord[i];
                            correctGuess = true;
                        }
                    }



                    if (new string(mass_) == gWord)
                    {
                        string messageOfWin = "Вы угадали! Загаданное слово: " + gWord + "\n";
                        winnername = namep1;
                        WinOrNo = 1;
                        dataOne = Encoding.UTF8.GetBytes(messageOfWin);
                        await stream.WriteAsync(dataOne, 0, dataOne.Length);
                        break;
                    }

                    if (correctGuess)
                    {
                        string messageOfGuessLetter = "Буква угадана: " + new string(mass_) + "\n";
                        dataOne = Encoding.UTF8.GetBytes(messageOfGuessLetter);
                        await stream.WriteAsync(dataOne, 0, dataOne.Length);
                    }
                    else
                    {
                        attempts--;
                        countTry++;
                        string messageOfDontGuess = "Нет такой буквы! Осталось попыток: " + attempts + "\n";
                        dataOne = Encoding.UTF8.GetBytes(messageOfDontGuess);
                        await stream.WriteAsync(dataOne, 0, dataOne.Length);
                    }
                }

                if (attempts == 0)
                {
                    string messageOfLose = "Вы проиграли! Загаданное слово было: " + gWord + " ";
                    winnername = namep2;
                    dataOne = Encoding.UTF8.GetBytes(messageOfLose);
                    await stream.WriteAsync(dataOne, 0, dataOne.Length);
                }


                string resultmassage = $"Результаты: FirstPlayerName: {namep1} | SecondPlayerName: {namep2} | WinnerName: {winnername} | GuessWord: {gWord} | Attempts: {countTry}";
                dataOne = Encoding.UTF8.GetBytes(resultmassage);
                await stream.WriteAsync(dataOne, 0, dataOne.Length);

                

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string insertinfo = $"insert into InfoOfGames (Player1, Player2, Winner, GuessWord, CountTryForGuess) values ('{namep1}', '{namep2}', '{winnername}', '{gWord}', {countTry})";
                    SqlCommand cmdinsinf = new SqlCommand(insertinfo, conn, transaction);
                    cmdinsinf.ExecuteNonQuery();


                    string cmdgetId = $"select Id from Players WHERE NameUser = @PlayerName";
                    SqlCommand cmdgetIdPlayer = new SqlCommand(cmdgetId, conn, transaction);

                    cmdgetIdPlayer.Parameters.AddWithValue("@PlayerName", nameuser);
                    var idplayer = cmdgetIdPlayer.ExecuteScalar();
                    cmdgetIdPlayer.ExecuteNonQuery();

                    string commandinsert = $"UPDATE Players SET CountWin = CountWin + {WinOrNo}, CountOfGames = CountOfGames + 1 WHERE Id = @Idplayer";
                    SqlCommand cmdupdate = new SqlCommand(commandinsert, conn, transaction);
                    cmdupdate.Parameters.AddWithValue("@Idplayer", idplayer);
                    cmdupdate.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"SQL Error: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                   
                }
            }
        }

        private void listBoxInformation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void buttonStartServer_Click(object sender, EventArgs e)
        {
            await StartServerAsync();
        }

        private void buttonLeave_Click(object sender, EventArgs e)
        {
            this.Close();
            listener.Stop();
        }
    }
}


