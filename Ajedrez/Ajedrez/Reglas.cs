using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Ajedrez
{
    internal static class Reglas
    {
        public static bool EstaEnJaque(Dictionary<string, Pieza> piezas, string color)
        {
            string posicionRey = piezas.FirstOrDefault(p => p.Value is Rey && p.Value.Color == color).Key;
            return piezas.Values.Any(p => p.Color != color && p.ObtenerMovimientosValidos(piezas).Contains(posicionRey));
        }

        public static bool EstaEnJaqueMate(Dictionary<string, Pieza> piezas, string color)
        {
            if (!EstaEnJaque(piezas, color)) return false;

            string posicionRey = piezas.FirstOrDefault(p => p.Value is Rey && p.Value.Color == color).Key;
            Rey rey = (Rey)piezas[posicionRey];

            foreach (var movimiento in rey.ObtenerMovimientosValidos(piezas))
            {
                var copiaPiezas = new Dictionary<string, Pieza>(piezas);
                copiaPiezas.Remove(posicionRey);
                copiaPiezas[movimiento] = rey;

                if (!EstaEnJaque(copiaPiezas, color)) return false;
            }

            foreach (var pieza in piezas.Values.Where(p => p.Color == color && !(p is Rey)))
            {
                foreach (var movimiento in pieza.ObtenerMovimientosValidos(piezas))
                {
                    var copiaPiezas = new Dictionary<string, Pieza>(piezas);
                    copiaPiezas.Remove(pieza.Posicion);
                    copiaPiezas[movimiento] = pieza;

                    if (!EstaEnJaque(copiaPiezas, color)) return false;
                }
            }

            return true;
        }

        public static List<Pieza> ObtenerPiezasQuePuedenProteger(Dictionary<string, Pieza> piezas, string color)
        {
            var piezasQuePuedenProteger = new List<Pieza>();

            string posicionRey = piezas.FirstOrDefault(p => p.Value is Rey && p.Value.Color == color).Key;

            foreach (var pieza in piezas.Values.Where(p => p.Color == color))
            {
                foreach (var movimiento in pieza.ObtenerMovimientosValidos(piezas))
                {
                    var copiaPiezas = new Dictionary<string, Pieza>(piezas);
                    copiaPiezas.Remove(pieza.Posicion);
                    copiaPiezas[movimiento] = pieza;

                    if (!EstaEnJaque(copiaPiezas, color))
                    {
                        piezasQuePuedenProteger.Add(pieza);
                        break;
                    }
                }
            }

            return piezasQuePuedenProteger;
        }
    }
}
