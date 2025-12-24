using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajedrez
{
    internal class Rey : Pieza
    {
        public Rey(string color, string posicion) : base(color, posicion) { }

        public override List<string> ObtenerMovimientosValidos(Dictionary<string, Pieza> piezas)
        {
            List<string> movimientos = new List<string>();

            char columna = Posicion[0];
            int fila = int.Parse(Posicion[1].ToString());

            List<string> posiblesMovimientos = new List<string>
            {
                $"{(char)(columna + 1)}{fila}",
                $"{(char)(columna - 1)}{fila}",
                $"{columna}{fila + 1}",
                $"{columna}{fila - 1}",
                $"{(char)(columna + 1)}{fila + 1}",
                $"{(char)(columna + 1)}{fila - 1}",
                $"{(char)(columna - 1)}{fila + 1}",
                $"{(char)(columna - 1)}{fila - 1}"
            };

            foreach (var movimiento in posiblesMovimientos)
            {
                if (movimiento[0] >= 'A' && movimiento[0] <= 'H' && movimiento[1] >= '1' && movimiento[1] <= '8')
                {
                    if (!piezas.ContainsKey(movimiento) || piezas[movimiento].Color != Color)
                    {
                        // Verificar si mover a esta posición pone al rey en jaque
                        var copiaPiezas = new Dictionary<string, Pieza>(piezas);
                        copiaPiezas.Remove(Posicion);
                        copiaPiezas[movimiento] = this;

                        if (!Reglas.EstaEnJaque(copiaPiezas, Color))
                        {
                            movimientos.Add(movimiento);
                        }
                    }
                }
            }

            return movimientos;
        }
    }
}

