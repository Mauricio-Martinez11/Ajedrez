using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Ajedrez
{
    public partial class MainWindow : Window
    {
        private Dictionary<string, Pieza> piezas = new Dictionary<string, Pieza>();
        private Pieza piezaSeleccionada = null;
        private List<string> casillasIluminadas = new List<string>();
        private Dictionary<string, Brush> coloresOriginales = new Dictionary<string, Brush>();

        // Variables para el cliente TCP
        private TcpClient client;
        private NetworkStream stream;
        private Thread receiveThread;
        private bool isConnected = false;
        private string colorJugador = "";
        private bool esMiTurno = false;

        public MainWindow()
        {
            InitializeComponent();
            InicializarPiezas();
        }

        private void InicializarPiezas()
        {
            piezas.Clear();
            LimpiarCasillas();
            InicializarPeones();
            InicializarTorres();
            InicializarCaballos();
            InicializarAlfiles();
            InicializarReyes();
            InicializarReynas();
        }

        private void LimpiarCasillas()
        {
            for (char col = 'A'; col <= 'H'; col++)
            {
                for (int fila = 1; fila <= 8; fila++)
                {
                    string pos = $"{col}{fila}";
                    ((Button)FindName(pos)).Content = string.Empty;
                }
            }
        }

        private void InicializarPeones()
        {
            // Peones blancos
            for (char col = 'A'; col <= 'H'; col++)
            {
                string pos = $"{col}2";
                Peon peonBlanco = new Peon("blanco", pos);
                piezas[pos] = peonBlanco;
                ((Button)FindName(pos)).Content = "♙";
            }

            // Peones negros
            for (char col = 'A'; col <= 'H'; col++)
            {
                string pos = $"{col}7";
                Peon peonNegro = new Peon("negro", pos);
                piezas[pos] = peonNegro;
                ((Button)FindName(pos)).Content = "♟";
            }
        }

        private void InicializarTorres()
        {
            // Torres blancas
            piezas["A1"] = new Torre("blanco", "A1");
            piezas["H1"] = new Torre("blanco", "H1");
            ((Button)FindName("A1")).Content = "♖";
            ((Button)FindName("H1")).Content = "♖";

            // Torres negras
            piezas["A8"] = new Torre("negro", "A8");
            piezas["H8"] = new Torre("negro", "H8");
            ((Button)FindName("A8")).Content = "♜";
            ((Button)FindName("H8")).Content = "♜";
        }

        private void InicializarCaballos()
        {
            // Caballos blancos
            piezas["B1"] = new Caballo("blanco", "B1");
            piezas["G1"] = new Caballo("blanco", "G1");
            ((Button)FindName("B1")).Content = "♘";
            ((Button)FindName("G1")).Content = "♘";

            // Caballos negros
            piezas["B8"] = new Caballo("negro", "B8");
            piezas["G8"] = new Caballo("negro", "G8");
            ((Button)FindName("B8")).Content = "♞";
            ((Button)FindName("G8")).Content = "♞";
        }

        private void InicializarAlfiles()
        {
            // Alfiles blancos
            piezas["C1"] = new Alfil("blanco", "C1");
            piezas["F1"] = new Alfil("blanco", "F1");
            ((Button)FindName("C1")).Content = "♗";
            ((Button)FindName("F1")).Content = "♗";

            // Alfiles negros
            piezas["C8"] = new Alfil("negro", "C8");
            piezas["F8"] = new Alfil("negro", "F8");
            ((Button)FindName("C8")).Content = "♝";
            ((Button)FindName("F8")).Content = "♝";
        }

        private void InicializarReyes()
        {
            // Reyes blancos
            piezas["E1"] = new Rey("blanco", "E1");
            ((Button)FindName("E1")).Content = "♔";

            // Reyes negros
            piezas["E8"] = new Rey("negro", "E8");
            ((Button)FindName("E8")).Content = "♚";
        }

        private void InicializarReynas()
        {
            // Reinas blancas
            piezas["D1"] = new Reyna("blanco", "D1");
            ((Button)FindName("D1")).Content = "♕";

            // Reinas negras
            piezas["D8"] = new Reyna("negro", "D8");
            ((Button)FindName("D8")).Content = "♛";
        }

        private void Casilla_Click(object sender, RoutedEventArgs e)
        {
            if (!isConnected)
            {
                Estado.Text = "Conéctate al servidor para jugar.";
                return;
            }

            if (!esMiTurno)
            {
                Estado.Text = "No es tu turno.";
                return;
            }

            try
            {
                Button boton = sender as Button;
                string posicion = boton.Name;

                if (piezaSeleccionada == null && piezas.ContainsKey(posicion) && piezas[posicion].Color == colorJugador)
                {
                    piezaSeleccionada = piezas[posicion];
                    List<string> movimientosValidos = piezaSeleccionada.ObtenerMovimientosValidos(piezas);

                    if (Reglas.EstaEnJaque(piezas, colorJugador))
                    {
                        movimientosValidos = movimientosValidos.Where(m =>
                        {
                            var copiaPiezas = new Dictionary<string, Pieza>(piezas);
                            copiaPiezas.Remove(piezaSeleccionada.Posicion);
                            copiaPiezas[m] = piezaSeleccionada;
                            return !Reglas.EstaEnJaque(copiaPiezas, colorJugador);
                        }).ToList();

                        var piezasQuePuedenProteger = Reglas.ObtenerPiezasQuePuedenProteger(piezas, colorJugador);
                        if (!piezasQuePuedenProteger.Contains(piezaSeleccionada) && !(piezaSeleccionada is Rey))
                        {
                            movimientosValidos.Clear();
                        }
                    }

                    if (movimientosValidos.Count > 0)
                    {
                        Estado.Text = $"{piezaSeleccionada.GetType().Name} {piezaSeleccionada.Color} en {posicion}. Movimientos válidos: {string.Join(", ", movimientosValidos)}";
                        IluminarCasillas(movimientosValidos);
                    }
                    else
                    {
                        Estado.Text = "Esta pieza no puede moverse porque estás en jaque";
                        piezaSeleccionada = null;
                    }
                }
                else if (piezaSeleccionada != null)
                {
                    List<string> movimientosValidos = piezaSeleccionada.ObtenerMovimientosValidos(piezas);
                    if (Reglas.EstaEnJaque(piezas, colorJugador))
                    {
                        movimientosValidos = movimientosValidos.Where(m =>
                        {
                            var copiaPiezas = new Dictionary<string, Pieza>(piezas);
                            copiaPiezas.Remove(piezaSeleccionada.Posicion);
                            copiaPiezas[m] = piezaSeleccionada;
                            return !Reglas.EstaEnJaque(copiaPiezas, colorJugador);
                        }).ToList();

                        var piezasQuePuedenProteger = Reglas.ObtenerPiezasQuePuedenProteger(piezas, colorJugador);
                        if (!piezasQuePuedenProteger.Contains(piezaSeleccionada) && !(piezaSeleccionada is Rey))
                        {
                            movimientosValidos.Clear();
                        }
                    }

                    if (movimientosValidos.Contains(posicion))
                    {
                        string posicionAnterior = piezaSeleccionada.Posicion;
                        piezaSeleccionada.Posicion = posicion;

                        piezas.Remove(posicionAnterior);
                        piezas[posicion] = piezaSeleccionada;

                        ((Button)FindName(posicionAnterior)).Content = string.Empty;
                        ((Button)FindName(posicion)).Content = ObtenerContenidoPieza(piezaSeleccionada);
                        Estado.Text = $"{piezaSeleccionada.GetType().Name} movida a {posicion}";

                        DesiluminarCasillas();
                        piezaSeleccionada = null;

                        // Enviar movimiento al servidor
                        EnviarMovimiento(posicionAnterior, posicion);

                        if (Reglas.EstaEnJaque(piezas, colorJugador == "blanco" ? "negro" : "blanco"))
                        {
                            Estado.Text = "¡Jaque!";
                            EnviarMensaje("Jaque");
                        }

                        if (Reglas.EstaEnJaqueMate(piezas, colorJugador == "blanco" ? "negro" : "blanco"))
                        {
                            Estado.Text = "¡Jaque mate!";
                            EnviarMensaje("JaqueMate:" + colorJugador);
                        }
                    }
                    else
                    {
                        Estado.Text = "Movimiento inválido";
                        DesiluminarCasillas();
                        piezaSeleccionada = null;
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores: registrar o mostrar el error
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void EnviarMensaje(string mensaje)
        {
            if (client != null && client.Connected)
            {
                try
                {
                    byte[] data = Encoding.ASCII.GetBytes(mensaje);
                    stream.Write(data, 0, data.Length);
                }
                catch (Exception ex)
                {
                    Estado.Text = "Error al enviar datos: " + ex.Message;
                }
            }
        }

        private void IluminarCasillas(List<string> casillas)
        {
            foreach (var casilla in casillas)
            {
                Button boton = (Button)FindName(casilla);
                if (boton != null)
                {
                    if (!coloresOriginales.ContainsKey(casilla))
                    {
                        coloresOriginales[casilla] = boton.Background;
                    }
                    boton.Background = new SolidColorBrush(Colors.LightGreen);
                    casillasIluminadas.Add(casilla);
                }
            }
        }

        private void DesiluminarCasillas()
        {
            foreach (var casilla in casillasIluminadas)
            {
                Button boton = (Button)FindName(casilla);
                if (boton != null && coloresOriginales.ContainsKey(casilla))
                {
                    boton.Background = coloresOriginales[casilla];
                }
            }
            casillasIluminadas.Clear();
            coloresOriginales.Clear();
        }

        private string ObtenerContenidoPieza(Pieza pieza)
        {
            if (pieza is Peon) return pieza.Color == "blanco" ? "♙" : "♟";
            if (pieza is Torre) return pieza.Color == "blanco" ? "♖" : "♜";
            if (pieza is Caballo) return pieza.Color == "blanco" ? "♘" : "♞";
            if (pieza is Alfil) return pieza.Color == "blanco" ? "♗" : "♝";
            if (pieza is Rey) return pieza.Color == "blanco" ? "♔" : "♚";
            if (pieza is Reyna) return pieza.Color == "blanco" ? "♕" : "♛";
            return string.Empty;
        }

        private void ReiniciarPartida()
        {
            InicializarPiezas();
            Estado.Text = "Partida reiniciada.";
            esMiTurno = colorJugador == "blanco";
            piezaSeleccionada = null;
            casillasIluminadas.Clear();
            coloresOriginales.Clear();
        }

        // Método para conectar al servidor
        private void ConnectToServer()
        {
            try
            {
                client = new TcpClient("192.168.0.11", 8000); // Cambia esto a la IP de tu servidor
                stream = client.GetStream();
                receiveThread = new Thread(ReceiveData);
                receiveThread.Start();
                isConnected = true;
                Estado.Text = "Conectado al servidor.";
            }
            catch (Exception ex)
            {
                Estado.Text = "Error al conectar al servidor: " + ex.Message;
            }
        }

        // Método para recibir datos del servidor
        private void ReceiveData()
        {
            byte[] buffer = new byte[1024];
            int byteCount;

            try
            {
                while ((byteCount = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string data = Encoding.ASCII.GetString(buffer, 0, byteCount);
                    Dispatcher.Invoke(() =>
                    {
                        ProcesarMensaje(data);
                    });
                }
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    Estado.Text = "Error al recibir datos: " + ex.Message;
                });
            }
        }

        // Método para procesar el mensaje recibido
        private void ProcesarMensaje(string data)
        {
            string[] parts = data.Split(':');
            if (parts.Length == 2)
            {
                if (parts[0] == "Asignado")
                {
                    colorJugador = parts[1];
                    esMiTurno = colorJugador == "blanco";
                    Colores.Text = $"{colorJugador.ToUpper()}"; // Actualizar TextBlock "Colores"
                }
                else if (parts[0] == "Turno")
                {
                    esMiTurno = parts[1] == colorJugador;
                    Estado.Text = esMiTurno ? "Tu turno" : "Turno del oponente";
                }
                else if (parts[0] == "Movimiento")
                {
                    string from = parts[1].Split('-')[0];
                    string to = parts[1].Split('-')[1];

                    if (piezas.ContainsKey(from))
                    {
                        Pieza pieza = piezas[from];
                        piezas.Remove(from);
                        pieza.Posicion = to;
                        piezas[to] = pieza;

                        ((Button)FindName(from)).Content = string.Empty;
                        ((Button)FindName(to)).Content = ObtenerContenidoPieza(pieza);
                    }
                }
                else if (parts[0] == "Jaque")
                {
                    Estado.Text = "¡Jaque!";
                }
                else if (parts[0] == "JaqueMate")
                {
                    Estado.Text = $"¡Jaque mate! Ganaron las {parts[1]}";
                    MessageBox.Show($"¡Jaque mate! Ganaron las {parts[1]}");
                    ReiniciarPartida();
                }
            }
        }

        // Método para enviar datos al servidor
        private void EnviarMovimiento(string from, string to)
        {
            if (client != null && client.Connected)
            {
                try
                {
                    string mensaje = $"Movimiento:{from}-{to}";
                    byte[] data = Encoding.ASCII.GetBytes(mensaje);
                    stream.Write(data, 0, data.Length);
                }
                catch (Exception ex)
                {
                    Estado.Text = "Error al enviar datos: " + ex.Message;
                }
            }
        }

        // Evento para manejar el botón de conectar al servidor
        private void BtnConectar_Click(object sender, RoutedEventArgs e)
        {
            ConnectToServer();
        }
    }
}
