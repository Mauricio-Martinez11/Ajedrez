using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajedrez
{
    internal class Reyna : Pieza
    {
        public Reyna(string color, string posicion) : base(color, posicion) { }

        public override List<string> ObtenerMovimientosValidos(Dictionary<string, Pieza> piezas)
        {
            List<string> movimientos = new List<string>();

            char columna = Posicion[0];
            int fila = int.Parse(Posicion[1].ToString());

            // Movimiento en línea recta (horizontal y vertical)
            // Movimiento hacia arriba
            for (int i = fila + 1; i <= 8; i++)
            {
                string nuevaPosicion = $"{columna}{i}";
                if (piezas.ContainsKey(nuevaPosicion))
                {
                    if (piezas[nuevaPosicion].Color != Color)
                        movimientos.Add(nuevaPosicion);
                    break;
                }
                movimientos.Add(nuevaPosicion);
            }

            // Movimiento hacia abajo
            for (int i = fila - 1; i >= 1; i--)
            {
                string nuevaPosicion = $"{columna}{i}";
                if (piezas.ContainsKey(nuevaPosicion))
                {
                    if (piezas[nuevaPosicion].Color != Color)
                        movimientos.Add(nuevaPosicion);
                    break;
                }
                movimientos.Add(nuevaPosicion);
            }

            // Movimiento hacia la derecha
            for (char c = (char)(columna + 1); c <= 'H'; c++)
            {
                string nuevaPosicion = $"{c}{fila}";
                if (piezas.ContainsKey(nuevaPosicion))
                {
                    if (piezas[nuevaPosicion].Color != Color)
                        movimientos.Add(nuevaPosicion);
                    break;
                }
                movimientos.Add(nuevaPosicion);
            }

            // Movimiento hacia la izquierda
            for (char c = (char)(columna - 1); c >= 'A'; c--)
            {
                string nuevaPosicion = $"{c}{fila}";
                if (piezas.ContainsKey(nuevaPosicion))
                {
                    if (piezas[nuevaPosicion].Color != Color)
                        movimientos.Add(nuevaPosicion);
                    break;
                }
                movimientos.Add(nuevaPosicion);
            }

            // Movimiento en diagonal
            // Diagonal hacia arriba derecha
            for (int i = 1; i < 8; i++)
            {
                char nuevaColumna = (char)(columna + i);
                int nuevaFila = fila + i;
                string nuevaPosicion = $"{nuevaColumna}{nuevaFila}";

                if (nuevaColumna > 'H' || nuevaFila > 8)
                    break;

                if (piezas.ContainsKey(nuevaPosicion))
                {
                    if (piezas[nuevaPosicion].Color != Color)
                        movimientos.Add(nuevaPosicion);
                    break;
                }
                movimientos.Add(nuevaPosicion);
            }

            // Diagonal hacia arriba izquierda
            for (int i = 1; i < 8; i++)
            {
                char nuevaColumna = (char)(columna - i);
                int nuevaFila = fila + i;
                string nuevaPosicion = $"{nuevaColumna}{nuevaFila}";

                if (nuevaColumna < 'A' || nuevaFila > 8)
                    break;

                if (piezas.ContainsKey(nuevaPosicion))
                {
                    if (piezas[nuevaPosicion].Color != Color)
                        movimientos.Add(nuevaPosicion);
                    break;
                }
                movimientos.Add(nuevaPosicion);
            }

            // Diagonal hacia abajo derecha
            for (int i = 1; i < 8; i++)
            {
                char nuevaColumna = (char)(columna + i);
                int nuevaFila = fila - i;
                string nuevaPosicion = $"{nuevaColumna}{nuevaFila}";

                if (nuevaColumna > 'H' || nuevaFila < 1)
                    break;

                if (piezas.ContainsKey(nuevaPosicion))
                {
                    if (piezas[nuevaPosicion].Color != Color)
                        movimientos.Add(nuevaPosicion);
                    break;
                }
                movimientos.Add(nuevaPosicion);
            }

            // Diagonal hacia abajo izquierda
            for (int i = 1; i < 8; i++)
            {
                char nuevaColumna = (char)(columna - i);
                int nuevaFila = fila - i;
                string nuevaPosicion = $"{nuevaColumna}{nuevaFila}";

                if (nuevaColumna < 'A' || nuevaFila < 1)
                    break;

                if (piezas.ContainsKey(nuevaPosicion))
                {
                    if (piezas[nuevaPosicion].Color != Color)
                        movimientos.Add(nuevaPosicion);
                    break;
                }
                movimientos.Add(nuevaPosicion);
            }

            return movimientos;
        }
    }
}
