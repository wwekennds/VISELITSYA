using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using System;
using System.Net.Sockets;


namespace ServerCode
{
    public class Program
    {
        private static readonly List<TcpClient> clients = new List<TcpClient>(); // Список подключенных клиентов
        private static readonly object clientsLock = new object(); // Объект для синхронизации доступа к списку clients

        static void Main(string[] args)
        {
            TcpListener server = null!;
            try
            {
                // Укажите IP-адрес и порт для прослушивания
                Int32 port = 13000;
                IPAddress localAddr = IPAddress.Any; // Слушать на всех интерфейсах
                server = new TcpListener(localAddr, port);

                server.Start();
                Console.WriteLine("Сервер запущен.  Ожидание подключений...");

                while (true)
                {
                    TcpClient client = server.AcceptTcpClient();
                    Console.WriteLine("Клиент подключен.");

                    lock (clientsLock)
                    {
                        clients.Add(client);
                    }

                    Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClient!));
                    clientThread.Start(client);
                }
            }
            catch (SocketException e)
            {
                Console.WriteLine("SocketException: {0}", e);
            }
            finally
            {
                server?.Stop();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.Read();
        }

        static async void HandleClient(object obj)
        {
            TcpClient client = (TcpClient)obj;
            NetworkStream stream = client.GetStream();
            string clientEndPoint = client.Client.RemoteEndPoint!.ToString()!;  
            byte[] buffer = new byte[1024];
            int bytesRead;

            byte[] bufferGetName = new byte[1024];
            int bytesReadNU = await stream.ReadAsync(bufferGetName, 0, bufferGetName.Length);
            string clientName = Encoding.UTF8.GetString(bufferGetName, 0, bytesReadNU).Trim();

            try
            {
                byte[] welcomeMessage = Encoding.UTF8.GetBytes($"Добро пожаловать, {clientName}!\n");
                stream.Write(welcomeMessage, 0, welcomeMessage.Length);

                // Цикл чтения сообщений от клиента
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    // Преобразовываем полученные данные в строку
                    string data = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine($"Получено от {clientName} ({clientEndPoint}): {data}");

                    // Отправляем сообщение всем остальным клиентам
                    BroadcastMessage($"{clientName}: {data}", client);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка при обработке клиента {clientEndPoint}: {e.Message}");
            }
            finally
            {
                Console.WriteLine($"Клиент {clientEndPoint} отключился.");
                lock (clientsLock)
                {
                    clients.Remove(client);
                }
                client.Close();
            }
        }

        static void BroadcastMessage(string message, TcpClient sender)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            lock (clientsLock)
            {
                foreach (TcpClient client in clients)
                {
                    if (client != sender)
                    {
                        NetworkStream stream = client.GetStream();
                        stream.Write(data, 0, data.Length);
                    }
                }
            }
        }
    }
}
   