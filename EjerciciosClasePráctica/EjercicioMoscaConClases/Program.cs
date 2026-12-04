using EjercicioMoscaConClases.Models;
using static System.Console;

//Variables iniciales
int numFilas = 0;
int numColumnas = 0;
int intentos = 0;


ElegirDificultad(); //Elegimos la dificultad del juego
TableroMosca juego = new TableroMosca(numFilas, numColumnas);

WriteLine($"====TABLERO {numFilas} X {numColumnas} =====");
juego.MostrarMatriz();

while (intentos > 0 && !juego.HaGanado())
{
    int filaElegida = 0;
    int columnaElegida = 0;

    PedirCoordenadas(out filaElegida, out columnaElegida);
    intentos--;

    juego.Disparo(filaElegida - 1, columnaElegida - 1);

    if (juego.HaGanado())
    {
        WriteLine($"Tu tiro: {filaElegida}, {columnaElegida} --> ¡TOCADA! HAS GANADO");
    }
    else
    {
        WriteLine($"Tu tiro: {filaElegida}, {columnaElegida} --> ¡HAS FALLADO!");
    }
    
    juego.MostrarMatriz();
}


if (!juego.HaGanado())
{
    WriteLine("¡TE HAS QUEDADO SIN INTENTOS! HAS PERDIDO");
    juego.MostrarSolución();
}


return;

void ElegirDificultad()
{
    int opcion = 0;
    do
    {
        WriteLine("==SELECCIONA UNA DIFICULTAD==");
        WriteLine("1. Fácil (5x5)");
        WriteLine("2. Medio (8x8)");
        WriteLine("3. Dificil (12x12)");

        if (!int.TryParse(ReadLine(), out opcion) || opcion < 1 || opcion > 3)
            WriteLine("OPCIÓN NO VÁLIDA");

    } while (opcion < 1 || opcion > 3);

    switch (opcion)
    {
        case 1:
            numFilas = 5;
            numColumnas = 5;
            intentos = 5;
            break;
        case 2:
            numFilas = 8;
            numColumnas = 8;
            intentos = 8;
            break;
        case 3:
            numFilas = 12;
            numColumnas = 12;
            intentos = 12;
            break;
        
        default: 
            WriteLine("ERROR");
            break;
    }
}


void PedirCoordenadas(out int fila, out int columna)
{
    fila = 0;
    columna = 0;
    bool entradaVálida = false;
    do
    {
        WriteLine("INTRODUCE COORDENADAS DE LA SIGUIENTE FORMA: fila,columna");
        Write("Coordenadas: ");
        string input = ReadLine()?.Trim() ?? string.Empty;
        string[] partes = input.Split(",");

        if (partes.Length == 2 && int.TryParse(partes[0], out fila) && int.TryParse(partes[1], out columna) && fila >= 1 && fila <= numFilas && columna >= 1 && columna <= numColumnas)
        {
            entradaVálida = true;
        }
        else
        {
            WriteLine("Coordenadas NO válidas. Introduzca unas coordenadas válidas. Ejemplo: 2,3");
        }
    } while (!entradaVálida);
}