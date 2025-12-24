using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajedrez
{
    internal class Alfil : Pieza
    {
        public Alfil(string color, string posicion) : base(color, posicion) { }

        public override List<string> ObtenerMovimientosValidos(Dictionary<string, Pieza> piezas)
        {
            List<string> movimientos = new List<string>();

            char columna = Posicion[0];
            int fila = int.Parse(Posicion[1].ToString());

            // Movimiento diagonal hacia arriba derecha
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

            // Movimiento diagonal hacia arriba izquierda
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

            // Movimiento diagonal hacia abajo derecha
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

            // Movimiento diagonal hacia abajo izquierda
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
