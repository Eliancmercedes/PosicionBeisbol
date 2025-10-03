using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PosicionBaisbol
{
    public class Player
    {
        public string Name;
        public int Numero;
        public CharacterPosicion Posicion;
        public int Hits;
        public int AtBats;

        // Propiedad calculada de solo lectura
        public double PromedioBateo
        {
            get
            {
                // Validación para evitar división por cero
                if (AtBats == 0)
                {
                    return 0.0;
                }
                return (double)Hits / AtBats;
            }
        }

        public void MostrarInfo()
        {
            // Formato: #22 - Juan Soto (JardineroDerecho) - AVG: .315
            Console.WriteLine($"#{Numero} - {Name} ({Posicion}) - AVG: {PromedioBateo:F3}");
        }
    }
}