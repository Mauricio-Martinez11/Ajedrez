using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Ajedrez
{
    internal class Peon : Pieza
    {
        public Peon(string color, string posicion) : base(color, posicion) { }

        public override List<string> ObtenerMovimientosValidos(Dictionary<string, Pieza> piezas)
        {
            List<string> movimientos = new List<string>();

            char columna = Posicion[0];
            int fila = int.Parse(Posicion[1].ToString());

            if (Color == "blanco")
            {
                if (fila < 8)
                {
                    string adelante = $"{columna}{fila + 1}";
                    if (!piezas.ContainsKey(adelante)) movimientos.Add(adelante);

                    if (fila == 2)
                    {
                        string dobleAdelante = $"{columna}{fila + 2}";
                        if (!piezas.ContainsKey(dobleAdelante) && !piezas.ContainsKey(adelante)) movimientos.Add(dobleAdelante);
                    }

                    // Capturas en diagonal
                    if (columna > 'A')
                    {
                        string diagonalIzquierda = $"{(char)(columna - 1)}{fila + 1}";
                        if (piezas.ContainsKey(diagonalIzquierda) && piezas[diagonalIzquierda].Color != Color) movimientos.Add(diagonalIzquierda);
                    }
                    if (columna < 'H')
                    {
                        string diagonalDerecha = $"{(char)(columna + 1)}{fila + 1}";
                        if (piezas.ContainsKey(diagonalDerecha) && piezas[diagonalDerecha].Color != Color) movimientos.Add(diagonalDerecha);
                    }
                }
            }
            else if (Color == "negro")
            {
                if (fila > 1)
                {
                    string adelante = $"{columna}{fila - 1}";
                    if (!piezas.ContainsKey(adelante)) movimientos.Add(adelante);

                    if (fila == 7)
                    {
                        string dobleAdelante = $"{columna}{fila - 2}";
                        if (!piezas.ContainsKey(dobleAdelante) && !piezas.ContainsKey(adelante)) movimientos.Add(dobleAdelante);
                    }

                    // Capturas en diagonal
                    if (columna > 'A')
                    {
                        string diagonalIzquierda = $"{(char)(columna - 1)}{fila - 1}";
                        if (piezas.ContainsKey(diagonalIzquierda) && piezas[diagonalIzquierda].Color != Color) movimientos.Add(diagonalIzquierda);
                    }
                    if (columna < 'H')
                    {
                        string diagonalDerecha = $"{(char)(columna + 1)}{fila - 1}";
                        if (piezas.ContainsKey(diagonalDerecha) && piezas[diagonalDerecha].Color != Color) movimientos.Add(diagonalDerecha);
                    }
                }
            }

            return movimientos;
        }
    }
}

