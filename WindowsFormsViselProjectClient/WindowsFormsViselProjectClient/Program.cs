using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsViselProjectClient
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>

        public class DataInfo
        {
            public static Form2 form2 = new Form2();
            public static Form3 form3 = new Form3();
            public static Form4 form4 = new Form4();
            public static int b { get; set; }
        }

        [STAThread]

        static void Main()
        {
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
            
        }

       
    }
}
