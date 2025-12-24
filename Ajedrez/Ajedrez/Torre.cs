using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajedrez
{
    internal class Torre : Pieza
    {
        public Torre(string color, string posicion) : base(color, posicion) { }

        public override List<string> ObtenerMovimientosValidos(Dictionary<string, Pieza> piezas)
        {
            List<string> movimientos = new List<string>();

            char columna = Posicion[0];
            int fila = int.Parse(Posicion[1].ToString());

            // Movimiento vertical hacia arriba
            for (int i = fila + 1; i <= 8; i++)
            {
                string pos = $"{columna}{i}";
                if (piezas.ContainsKey(pos))
                {
                    if (piezas[pos].Color != Color) movimientos.Add(pos);
                    break;
                }
                movimientos.Add(pos);
            }
            // Movimiento vertical hacia abajo
            for (int i = fila - 1; i >= 1; i--)
            {
                string pos = $"{columna}{i}";
                if (piezas.ContainsKey(pos))
                {
                    if (piezas[pos].Color != Color) movimientos.Add(pos);
                    break;
                }
                movimientos.Add(pos);
            }

            // Movimiento horizontal hacia la derecha
            for (char c = (char)(columna + 1); c <= 'H'; c++)
            {
                string pos = $"{c}{fila}";
                if (piezas.ContainsKey(pos))
                {
                    if (piezas[pos].Color != Color) movimientos.Add(pos);
                    break;
                }
                movimientos.Add(pos);
            }
            // Movimiento horizontal hacia la izquierda
            for (char c = (char)(columna - 1); c >= 'A'; c--)
            {
                string pos = $"{c}{fila}";
                if (piezas.ContainsKey(pos))
                {
                    if (piezas[pos].Color != Color) movimientos.Add(pos);
                    break;
                }
                movimientos.Add(pos);
            }

            return movimientos;
        }
    }
}
