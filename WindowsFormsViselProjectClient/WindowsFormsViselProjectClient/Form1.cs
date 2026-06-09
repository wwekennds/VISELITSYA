using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Security.Cryptography;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static WindowsFormsViselProjectClient.Program;
using System.Net.Mail;
using System.Net;


namespace WindowsFormsViselProjectClient
{
    public partial class Form1 : Form
    {
       
        public static string datausreg = null;
        private static string datapassreg = null;

        public static string datausaut = null;
        private static string datapassaut = null;

        public static string dataEmailUser = null;
        public static string getEmailUserFromDB = null;

        public static int numbrandToVerif = new Random().Next(100000, 999999);
        public static string codetoverif = null;
        public Form1()
        {
            InitializeComponent();

            textBox1.ReadOnly = true;

            textBoxUsReg.Text = "Введите ваш логин";
            textBoxUsReg.ForeColor = Color.Gray;

            textBoxPasReg.Text = "Введите пароль";
            textBoxPasReg.ForeColor = Color.Gray;


            textBoxUsAu.Text = "Введите ваш логин";
            textBoxUsAu.ForeColor = Color.Gray;

            textBoxPasAu.Text = "Введите пароль";
            textBoxPasAu.ForeColor = Color.Gray;

            textBoxEmail.Text = "Введите вашу почту";
            textBoxEmail.ForeColor = Color.Gray;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        

        private void textBoxUsReg_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPasReg_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxUsAu_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPasAu_TextChanged(object sender, EventArgs e)
        {

        }



        //кнопки
        private void buttonRegister_Click(object sender, EventArgs e)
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


            string hashpasswordreg = null;
            

            if (textBoxUsReg.ForeColor == Color.Gray || textBoxPasReg.ForeColor == Color.Gray)
            {
                MessageBox.Show("Пожалуйста, заполните поля регистрации!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    datausreg = textBoxUsReg.Text;
                    datapassreg = textBoxPasReg.Text;
                    dataEmailUser = textBoxEmail.Text;

                    //хешируем пароль пользователя
                    hashpasswordreg = HashPassword(datapassreg);

                    string query = "SELECT COUNT(*) FROM Players WHERE NameUser = @Username";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", datausreg);

                    int uscount = (int)cmd.ExecuteScalar();

                    if (uscount > 0)
                    {
                        MessageBox.Show("Кажется, пользователь с таким именем уже существует, пожалуйста, введите другое имя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        string insertdata = $"insert into Players (NameUser, Password, Email, CountWin, CountOfGames) values ('{datausreg}', '{hashpasswordreg}', '{dataEmailUser}' ,{0}, {0})";
                        SqlCommand cmdindata = new SqlCommand(insertdata, conn);
                        cmdindata.ExecuteNonQuery();
                        MessageBox.Show("Отлично, ваши данные введены в базу данных! Пожалуйста, не забудьте свои логин и пароль");
                        DataInfo.b = 1;
                        DataInfo.form2.ShowDialog();
                    }
                }
                catch(SqlException ex)
                {
                    MessageBox.Show($"SQL Error: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            conn.Close();
           
        }

        static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2")); // Преобразование в шестнадцатеричное представление
                }
                return builder.ToString();
            }
        }

        static bool VerifyPassword(string inputPassword, string storedHash)
        {   
            // Хешируем введенный пароль и сравниваем с хешем из базы данных
            string inputHash = HashPassword(inputPassword);
            return inputHash.Equals(storedHash, StringComparison.OrdinalIgnoreCase);
        }


        private void buttonAuthorisation_Click(object sender, EventArgs e)
        {
            string connection = GlobalConfig.DBConnectionString;
            SqlConnection conn = new SqlConnection(connection);
            conn.Open();
            string hashpasswordaut = null;

            datausaut = textBoxUsAu.Text;
            datapassaut = textBoxPasAu.Text;


            string queryGetEmail = $"SELECT Email FROM Players WHERE NameUser = @NameUs";
            SqlCommand cmdGetEmail = new SqlCommand(queryGetEmail, conn);
            cmdGetEmail.Parameters.AddWithValue("@NameUs", datausaut);
            SqlDataReader rdr = cmdGetEmail.ExecuteReader();


            for (int i = 1; rdr.Read(); i++)
            {
                getEmailUserFromDB = rdr.GetString(0);
            }
            rdr.Close();
            conn.Close();

            hashpasswordaut = HashPassword(datapassaut);

            if (AuthenticateUser(datausaut, datapassaut, connection))
            {
                MessageBox.Show($"Прекрасно, {datausaut}! Теперь чтобы войти в систему, введите в специальное поле код, который был отправлен на вашу электронную почту, введённую при регистрации.");
                
                
                SendEmail(getEmailUserFromDB, numbrandToVerif);

                textBox1.ReadOnly = false;
                DataInfo.b = 2;
            }
            else
            {
                MessageBox.Show($"Не удалось войти в систему, проверьте логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            
        }

        private void buttonCheckCode_Click(object sender, EventArgs e)
        {
           
            codetoverif = textBox1.Text;

            if (int.TryParse(codetoverif, out int userNamber))
            {
                if (userNamber == numbrandToVerif)
                {
                    MessageBox.Show($"Отлично! Верификация прошла успешно, добро пожаловать, {datausaut}!");
                    DataInfo.form2.ShowDialog();
                }
                else
                {
                    MessageBox.Show($"Это не то число для верификации, попробуйте еще раз!");
                }
            }
            else
            {
                MessageBox.Show($"Не корректный ввод, пожалуйста попробуйте еще раз!");
            }
        }

        static void SendEmail(string toEmail, int number)
        {
            string fromEmail = GlobalConfig.Email;
            string password = GlobalConfig.Password;


            
            try
            {
                MailMessage mail = new MailMessage(fromEmail, toEmail);
                mail.Subject = "Ваше число";
                mail.Body = $"Ваше число: {number}";

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587) 
                {
                    Credentials = new NetworkCredential(fromEmail, password),
                    EnableSsl = true
                };

                smtpClient.Send(mail);
                MessageBox.Show("Письмо успешно отправлено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при отправке письма: {ex.Message}");
            }
        }

        static bool AuthenticateUser(string userName, string password, string connectionString)
        {
            string sqlQuery = "SELECT Password FROM Players WHERE NameUser = @UserName";

            SqlConnection conn = new SqlConnection(connectionString);
            {
                SqlCommand command = new SqlCommand(sqlQuery, conn);
                command.Parameters.AddWithValue("@UserName", userName);

                try
                {
                    conn.Open();
                    string storedHash = command.ExecuteScalar() as string;

                    if (storedHash != null)
                    {
                        // Проверяем введенный пароль
                        return VerifyPassword(password, storedHash);
                       
                    }
                    else
                    {
                        // Пользователь не найден
                        return false;
                    }
                    
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"SQL Error: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
        }


        //реализация подсказок в окнах

        //окна регистрации

        private void textBoxUsReg_Enter(object sender, EventArgs e)
        {
            if(textBoxUsReg.Text == "Введите ваш логин")
            {
                textBoxUsReg.Text = "";
                textBoxUsReg.ForeColor = Color.Black;
            }
        }

        private void textBoxUsReg_Leave(object sender, EventArgs e)
        {
            if(textBoxUsReg.Text == "")
            {
                textBoxUsReg.Text = "Введите ваш логин";
                textBoxUsReg.ForeColor = Color.Gray;
            }
        }

        private void textBoxPasReg_Enter(object sender, EventArgs e)
        {
            if (textBoxPasReg.Text == "Введите пароль")
            {
                textBoxPasReg.Text = "";
                textBoxPasReg.ForeColor = Color.Black;
            }
        }

        private void textBoxPasReg_Leave(object sender, EventArgs e)
        {
            if (textBoxPasReg.Text == "")
            {
                textBoxPasReg.Text = "Введите пароль";
                textBoxPasReg.ForeColor = Color.Gray;
            }
        }


        //окна авторизации

        private void textBoxUsAu_Enter(object sender, EventArgs e)
        {
            if (textBoxUsAu.Text == "Введите ваш логин")
            {
                textBoxUsAu.Text = "";
                textBoxUsAu.ForeColor = Color.Black;
            }
        }

        private void textBoxUsAu_Leave(object sender, EventArgs e)
        {
            if (textBoxUsAu.Text == "")
            {
                textBoxUsAu.Text = "Введите ваш логин";
                textBoxUsAu.ForeColor = Color.Gray;
            }
        }

        private void textBoxPasAu_Enter(object sender, EventArgs e)
        {
            if (textBoxPasAu.Text == "Введите пароль")
            {
                textBoxPasAu.Text = "";
                textBoxPasAu.ForeColor = Color.Black;
            }
        }

        private void textBoxPasAu_Leave(object sender, EventArgs e)
        {
            if (textBoxPasAu.Text == "")
            {
                textBoxPasAu.Text = "Введите пароль";
                textBoxPasAu.ForeColor = Color.Gray;
            }
        }

        private void textBoxEmail_Enter(object sender, EventArgs e)
        {
            if (textBoxEmail.Text == "Введите вашу почту")
            {
                textBoxEmail.Text = "";
                textBoxEmail.ForeColor = Color.Black;
            }
        }

        private void textBoxEmail_Leave(object sender, EventArgs e)
        {
            if (textBoxEmail.Text == "")
            {
                textBoxEmail.Text = "Введите вашу почту";
                textBoxEmail.ForeColor = Color.Gray;
            }
        }

        

        private void buttonExitProgram_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        
    }
}

