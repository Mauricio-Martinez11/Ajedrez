using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;

namespace Servidor_Ajedrez
{
    public partial class MainWindow : Window
    {
        private TcpListener server;
        private List<TcpClient> clients = new List<TcpClient>();
        private Dictionary<TcpClient, string> clientColors = new Dictionary<TcpClient, string>();
        private Thread acceptClientsThread;
        private string currentTurn = "blanco";

        public MainWindow()
        {
            InitializeComponent();
            StartServer();
        }

        private void StartServer()
        {
            try
            {
                IPAddress ipAddress = IPAddress.Parse("192.168.0.11");
                int port = 8000;
                server = new TcpListener(ipAddress, port);
                server.Start();
                LogMessage("Servidor de ajedrez iniciado...");

                acceptClientsThread = new Thread(AcceptClients);
                acceptClientsThread.Start();
            }
            catch (Exception ex)
            {
                LogMessage("Error al iniciar el servidor: " + ex.Message);
            }
        }

        private void AcceptClients()
        {
            try
            {
                while (true)
                {
                    TcpClient client = server.AcceptTcpClient();
                    clients.Add(client);
                    LogMessage("Cliente conectado...");

                    if (clients.Count == 1)
                    {
                        clientColors[client] = "blanco";
                        SendToClient(client, "Asignado:blanco");
                    }
                    else if (clients.Count == 2)
                    {
                        clientColors[client] = "negro";
                        SendToClient(client, "Asignado:negro");
                    }
                    else
                    {
                        LogMessage("Más de dos clientes no están permitidos.");
                        client.Close();
                    }

                    Thread clientThread = new Thread(HandleClient);
                    clientThread.Start(client);
                }
            }
            catch (Exception ex)
            {
                LogMessage("Error al aceptar clientes: " + ex.Message);
            }
        }

        private void HandleClient(object obj)
        {
            TcpClient client = (TcpClient)obj;
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];
            int byteCount;

            try
            {
                while ((byteCount = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string data = Encoding.ASCII.GetString(buffer, 0, byteCount);
                    LogMessage("Recibido: " + data);

                    string[] parts = data.Split(':');
                    if (parts.Length == 2 && parts[0] == "Movimiento")
                    {
                        string from = parts[1].Split('-')[0];
                        string to = parts[1].Split('-')[1];

                        if (clientColors[client] == currentTurn)
                        {
                            // Envía el movimiento a todos los clientes
                            BroadcastMessage(data);
                            // Cambia el turno
                            currentTurn = currentTurn == "blanco" ? "negro" : "blanco";
                            BroadcastMessage("Turno:" + currentTurn);
                        }
                        else
                        {
                            SendToClient(client, "Error: No es tu turno");
                        }
                    }
                    else if (parts.Length == 2 && parts[0] == "Jaque")
                    {
                        string colorRey = parts[1];
                        BroadcastMessage("Jaque:" + colorRey);
                    }
                    else if (parts.Length == 2 && parts[0] == "JaqueMate")
                    {
                        string ganador = parts[1];
                        BroadcastMessage($"JaqueMate:{ganador}");
                        LogMessage($"¡Jaque mate! Ganaron las {ganador}");
                        // Reiniciar el estado del servidor para una nueva partida
                        ResetServerState();
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage("Error al manejar cliente: " + ex.Message);
            }
            finally
            {
                clients.Remove(client);
                clientColors.Remove(client);
                client.Close();
                LogMessage("Cliente desconectado.");
            }
        }

        private void ResetServerState()
        {
            currentTurn = "blanco";
        }

        private void BroadcastMessage(string message)
        {
            byte[] msg = Encoding.ASCII.GetBytes(message);

            foreach (var client in clients)
            {
                try
                {
                    NetworkStream stream = client.GetStream();
                    stream.Write(msg, 0, msg.Length);
                }
                catch (Exception ex)
                {
                    LogMessage("Error al enviar mensaje a un cliente: " + ex.Message);
                }
            }
        }

        private void SendToClient(TcpClient client, string message)
        {
            byte[] msg = Encoding.ASCII.GetBytes(message);

            try
            {
                NetworkStream stream = client.GetStream();
                stream.Write(msg, 0, msg.Length);
            }
            catch (Exception ex)
            {
                LogMessage("Error al enviar mensaje a un cliente: " + ex.Message);
            }
        }

        private void LogMessage(string message)
        {
            Dispatcher.Invoke(() =>
            {
                LogTextBox.AppendText(message + Environment.NewLine);
                LogTextBox.ScrollToEnd();
            });
        }
    }
}
