using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajedrez
{
    public class Pieza
    {
        public string Color { get; set; }
        public string Posicion { get; set; }

        public Pieza(string color, string posicion)
        {
            Color = color;
            Posicion = posicion;
        }

        public virtual List<string> ObtenerMovimientosValidos(Dictionary<string, Pieza> piezas)
        {
            return new List<string>();
        }

        public bool PuedeMoverSinJaque(Dictionary<string, Pieza> piezas, string destino)
        {
            var copiaPiezas = new Dictionary<string, Pieza>(piezas);
            copiaPiezas.Remove(Posicion);
            copiaPiezas[destino] = this;

            return !Reglas.EstaEnJaque(copiaPiezas, Color);
        }
    }
}
