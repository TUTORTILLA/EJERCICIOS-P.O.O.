namespace EjercicioMoscaConClases.Models;
using static System.Console;

public class TableroMosca
{
    // MATRICES Y VARIABLES

    private int[,] _tableroDatos; //No hago la matriz aún ya que hay varias opciones
    private string[,] _tableroVisual;
    private int _filas;
    private int _columnas;
    private bool _moscaEncontrada = false;
    private Random rnd = new Random();
    
    //Comportamiento

    public TableroMosca(int filas, int columnas)
    {
        _filas = filas;
        _columnas = columnas;
        
        _tableroDatos = new int[filas, columnas];
        _tableroVisual = new string[filas, columnas];

        PrepararTablero();
        ColocarMosca();
    }

    private void PrepararTablero()
    {
        for (int i = 0; i < _tableroVisual.GetLength(0); i++)
        {
            for (int j = 0; j < _tableroVisual.GetLength(1); j++)
            {
                _tableroVisual[i, j] = "."; //Pongo la tabla con puntos
            }
        }
    }

    private void ColocarMosca(int filaEvitar = -1, int columnaEvitar = -1) //Coloco la mosca en una posición aleatoria distinta a la anterior
    {
        int filaAleatoria;
        int columnaAleatoria;

        do
        {
            filaAleatoria = rnd.Next(0, _filas);
            columnaAleatoria = rnd.Next(0, _columnas);
        } while (filaAleatoria == filaEvitar && columnaAleatoria == columnaEvitar);

        _tableroDatos[filaAleatoria, columnaAleatoria] = 1; //Aquí está la mosca, todo el tablero son 0 menos 1 casilla 
    }

    public void MostrarMatriz() //Con esto vamos mostrando el tablero cuando queramos
    {
        WriteLine();
        for (int i = 0; i < _tableroVisual.GetLength(0); i++)
        {
            for (int j = 0; j < _tableroVisual.GetLength(1); j++)
            {
                Write($"[{_tableroVisual[i, j], 2}]");
            }
            WriteLine();
        }
        WriteLine();
    }

    public void Disparo(int filaInput, int columnaInput)
    {
        if (_tableroDatos[filaInput, columnaInput] == 1) //Si el input del jugador da en la casilla
        {
            _tableroVisual[filaInput, columnaInput] = "X"; //Marcamos con X
            _moscaEncontrada = true;
            WriteLine("¡MOSCA ENCONTRADA!");
            return;
        }

        //Comprobamos si está en las 8 casillas adyacentes
        for (int i = filaInput - 1; i <= filaInput + 1; i++)
        {
            for (int j = columnaInput - 1; j <= columnaInput + 1; j++)
            {
                if (i >= 0 && i < _filas && j >= 0 &&
                    j < _columnas) //Compruebo que solo agarre lo que está dentro de la matriz, no lo de fuera
                {
                    if (_tableroDatos[i, j] == 1)
                    {
                        _tableroDatos[i, j] = 0; //Quitamos la mosca de ahí ya que revolotea
                        ColocarMosca(i, j);
                        WriteLine("¡CASI! MOSCA REVOLOTEA");
                        return;
                    }
                }
            }
        }
        WriteLine("LA MOSCA NO ESTÁ CERCA (AGUA)");
    }

    public bool HaGanado()
    {
        return _moscaEncontrada;
    }

    public void MostrarSolución()
    {
        string msj = string.Empty;
        for (int i = 0; i < _tableroVisual.GetLength(0); i++)
        {
            
            for (int j = 0; j < _tableroVisual.GetLength(1); j++)
            {
                if (_tableroDatos[i, j] == 1)
                {
                    _tableroVisual[i, j] = "X";
                    Write($"[{_tableroVisual[i, j],2}]");
                    msj = $"La mosca estaba en la posición [{i + 1}, {j + 1}]";
                }
                else
                {
                    Write($"[{_tableroVisual[i, j], 2}]");
                }
                
            }
            WriteLine();
        }
        WriteLine(msj);
    }
}