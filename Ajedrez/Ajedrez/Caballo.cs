using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajedrez
{
    internal class Caballo : Pieza
    {
        public Caballo(string color, string posicion) : base(color, posicion) { }

        public override List<string> ObtenerMovimientosValidos(Dictionary<string, Pieza> piezas)
        {
            List<string> movimientos = new List<string>();
            
            char columna = Posicion[0];
            int fila = int.Parse(Posicion[1].ToString());

            List<string> posiblesMovimientos = new List<string>
            {
                $"{(char)(columna + 2)}{fila + 1}",
                $"{(char)(columna + 2)}{fila - 1}",
                $"{(char)(columna - 2)}{fila + 1}",
                $"{(char)(columna - 2)}{fila - 1}",
                $"{(char)(columna + 1)}{fila + 2}",
                $"{(char)(columna + 1)}{fila - 2}",
                $"{(char)(columna - 1)}{fila + 2}",
                $"{(char)(columna - 1)}{fila - 2}"
            };

            foreach (var movimiento in posiblesMovimientos)
            {
                if (movimiento[0] >= 'A' && movimiento[0] <= 'H' && movimiento[1] >= '1' && movimiento[1] <= '8')
                {
                    if (!piezas.ContainsKey(movimiento) || piezas[movimiento].Color != Color)
                    {
                        movimientos.Add(movimiento);
                    }
                }
            }

            return movimientos;
        }
    }
}
