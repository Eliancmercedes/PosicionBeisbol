using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PosicionBaisbol
{
    public class Equipo
    {
        // Propiedad para el nombre del equipo
        public string NombreEquipo;

        // Lista de jugadores (Roster) - inicializada directamente
        public List<Player> Roster = new List<Player>();

        // Constructor para inicializar el equipo
        public Equipo()
        {
            Roster = new List<Player>();
        }

        // Método para agregar un jugador al roster
        public void AgregarJugador(Player jugadorParaAgregar)
        {
            Roster.Add(jugadorParaAgregar);
        }

        // Método para mostrar todo el roster del equipo
        public void MostrarRoster()
        {
            Console.WriteLine($"\n========== {NombreEquipo} ==========");
            Console.WriteLine($"Total de jugadores: {Roster.Count}\n");

            foreach (Player jugador in Roster)
            {
                jugador.MostrarInfo();
            }

            Console.WriteLine("=====================================\n");
        }
    }
}