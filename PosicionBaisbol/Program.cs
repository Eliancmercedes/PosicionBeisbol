using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PosicionBaisbol
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Crear un objeto de la clase Equipo
            Equipo leonesDelEscogido = new Equipo();
            leonesDelEscogido.NombreEquipo = "Leones del Escogido (El mejor equipo de la historio del beisbol dominicano)";

            // 2. Crear al menos 3 objetos de la clase Player
            Player jugador1 = new Player
            {
                Name = "Juan Soto",
                Numero = 22,
                Posicion = CharacterPosicion.JardineroDerecho,
                Hits = 47,
                AtBats = 150
            };

            Player jugador2 = new Player
            {
                Name = "Fernando Tatis Jr",
                Numero = 23,
                Posicion = CharacterPosicion.Shortstop,
                Hits = 52,
                AtBats = 164
            };

            Player jugador3 = new Player
            {
                Name = "Vladimir Guerrero Jr",
                Numero = 27,
                Posicion = CharacterPosicion.PrimeraBase,
                Hits = 45,
                AtBats = 140
            };

            Player jugador4 = new Player
            {
                Name = "José Ramírez",
                Numero = 11,
                Posicion = CharacterPosicion.TerceraBase,
                Hits = 38,
                AtBats = 125
            };

            Player jugador5 = new Player
            {
                Name = "Rookie Pérez",
                Numero = 5,
                Posicion = CharacterPosicion.Catcher,
                Hits = 0,
                AtBats = 0  // Para probar el caso de división por cero
            };

            Player jugador6 = new Player
            {
                Name = "Sandy Alcántara",
                Numero = 22,
                Posicion = CharacterPosicion.Pitcher,
                Hits = 2,
                AtBats = 15  // Los pitchers batean poco
            };

            Player jugador7 = new Player
            {
                Name = "Jazz Chisholm Jr",
                Numero = 2,
                Posicion = CharacterPosicion.SegundaBase,
                Hits = 41,
                AtBats = 138
            };

            // 3. Usar AgregarJugador() para añadir los jugadores al roster
            leonesDelEscogido.AgregarJugador(jugador1);
            leonesDelEscogido.AgregarJugador(jugador2);
            leonesDelEscogido.AgregarJugador(jugador3);
            leonesDelEscogido.AgregarJugador(jugador4);
            leonesDelEscogido.AgregarJugador(jugador5);
            leonesDelEscogido.AgregarJugador(jugador6);
            leonesDelEscogido.AgregarJugador(jugador7);

            // 4. Llamar a MostrarRoster() para ver el resultado
            leonesDelEscogido.MostrarRoster();

            // Crear otro equipo para demostrar
            Console.WriteLine("\n");
            Equipo tigresDelLicey = new Equipo();
            tigresDelLicey.NombreEquipo = "Tigres del Licey";

            Player jugador8 = new Player
            {
                Name = "Manny Machado",
                Numero = 13,
                Posicion = CharacterPosicion.TerceraBase,
                Hits = 55,
                AtBats = 175
            };

            Player jugador9 = new Player
            {
                Name = "Ronald Acuña Jr",
                Numero = 13,
                Posicion = CharacterPosicion.JardineroCentral,
                Hits = 60,
                AtBats = 180
            };

            Player jugador10 = new Player
            {
                Name = "Julio Rodríguez",
                Numero = 44,
                Posicion = CharacterPosicion.JardineroIzquierdo,
                Hits = 42,
                AtBats = 135
            };

            Player jugador11 = new Player
            {
                Name = "Gerrit Cole",
                Numero = 45,
                Posicion = CharacterPosicion.Pitcher,
                Hits = 1,
                AtBats = 12
            };

            Player jugador12 = new Player
            {
                Name = "J.T. Realmuto",
                Numero = 10,
                Posicion = CharacterPosicion.Catcher,
                Hits = 48,
                AtBats = 162
            };

            tigresDelLicey.AgregarJugador(jugador8);
            tigresDelLicey.AgregarJugador(jugador9);
            tigresDelLicey.AgregarJugador(jugador10);
            tigresDelLicey.AgregarJugador(jugador11);
            tigresDelLicey.AgregarJugador(jugador12);

            tigresDelLicey.MostrarRoster();
            Console.ReadKey();
        }
    }
}