using static System.Console;
using EjercicioCuentaBancariaConClases.Models;

//OBJETIVO: Hacer un programa para una cuenta bancaria con titular, saldo,
//estado (operativa o bloqueada) y operaciones como ingresar o sacar dinero


WriteLine("======BIENVENIDO A DAW BANK======");
WriteLine();
Write("INTRODUCE TU NOMBRE: ");
string titular = ReadLine().Trim().ToUpper() ?? "Desconocido";

var cuenta = new CuentaBancaria
{
    _titular = titular
};


bool dniCorrecto = false;
do
{
    try
    {
        Write("INTRODUCE TU DNI: ");
        cuenta.SetDNI(ReadLine());
        dniCorrecto = true;
    }
    catch (ArgumentException ex)
    {
        WriteLine(ex.Message);
    }
} while (!dniCorrecto);


Menú();


return;

void Menú()
{
    bool salir = false;
    int opcionInput = 0;
    do
    {
        
       
        WriteLine("1. INGRESAR DINERO");
        WriteLine("2. RETIRAR DINERO");
        WriteLine("3. MOSTRAR INFORMACIÓN DE LA CUENTA");
        WriteLine("4. SALIR");
        Write("Ingrese una opción: ");
        int.TryParse(ReadLine(), out opcionInput);
        Clear();
        
        try
        {
            switch (opcionInput)
            {
                case 1:
                    Write("Cantidad a ingresar: ");
                    if (decimal.TryParse(ReadLine(), out decimal ingreso))
                        cuenta.IngresarSaldo(ingreso); 
                    else 
                        WriteLine("ERROR: INTRODUCE UN NÚMERO VÁLIDO");
                    break;
                case 2:
                    Write("Cantidad a retirar: ");
                    if (decimal.TryParse(ReadLine(), out decimal retirado))
                        cuenta.SacarSaldo(retirado);
                    else
                        WriteLine("ERROR: INTRODUCE UN NÚMERO VÁLIDO");
                    break;
                case 3:
                    cuenta.SacarInfo();
                    break;
                case 4:
                    Salir();
                    salir = true;
                    break; 
                default:
                    WriteLine("ERROR: OPCIÓN NO VÁLIDA");
                    break;
            }
        }
        catch (ArgumentException ex)
        {
            WriteLine(ex.Message);
        }
        
    }while(!salir);
}

void Salir()
{
    WriteLine("Se ha cerrado sesión en la cuenta");
    WriteLine("¡Hasta luego!");
}