using EjercicioPOO1.Clases;
using static System.Console;
using static EjercicioPOO1.Clases.Pokemon;

var pokemon = new Pokemon();

pokemon.Name = "Pikachu";
pokemon.Nivel = 12;
pokemon.Tipo = TipoPokemon.Eléctrico.ToString();


string msj = $"{pokemon.Name, 2} [{pokemon.Tipo,2}] Nvl. {pokemon.Nivel,2}";
WriteLine(msj);
