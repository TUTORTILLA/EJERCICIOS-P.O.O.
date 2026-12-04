using EjercicioGasolineraPOO.Models;
using static System.Console;


WriteLine("====BIENVENIDO A REPLUNA====");
MenúPrincipal();


return;

void MenúPrincipal()
{
    bool opciónVálida = false;
    bool salir = false;
    int opciónInput;
    do
    {
        WriteLine("1. Acceder a SOCIO");
        WriteLine("2. Listar Socios");
        WriteLine("3. Ver Precios Actuales");
        WriteLine("4. Salir");
        Write("Opción: ");
        if (int.TryParse(ReadLine(), out opciónInput))
        {
            opciónVálida = true;
        }
        else
        {
            opciónVálida = false;
        }


        switch (opciónInput)
        {
            case 1:
                MenúSocio();
                break;
            case 2:
                ListarSocios.ListarAscendente();
                break;
            case 3:
                
        }
    } while (!opciónVálida && !salir);
}