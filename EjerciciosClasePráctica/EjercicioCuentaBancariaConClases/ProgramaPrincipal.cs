using System.Text.RegularExpressions;
using static System.Console;
using EjercicioCuentaBancariaConClases.Models;

//OBJETIVO: Hacer un programa para crear y acceder a distintas cuentas bancarias con titular, saldo,
//estado (operativa o bloqueada) y operaciones como ingresar o sacar dinero

CuentaBancaria[] cuentas = new CuentaBancaria[10]; //Fijamos un máximo de 10 cuentas bancarias
int totalCuentas = 0; //Contador de cuentas

WriteLine("======BIENVENIDO A DAW BANK======");
MenúPrincipal();

return;

void MenúPrincipal()
{
    bool salirBanco = false;
    int opcion = 0;

    do
    {
        WriteLine("\n--- MENÚ PRINCIPAL ---");
        WriteLine("1. CREAR NUEVA CUENTA");
        WriteLine("2. ACCEDER A UNA CUENTA");
        WriteLine("3. SALIR DEL BANCO");
        Write("Elige una opción: ");
        int.TryParse(ReadLine(), out opcion);

        switch (opcion)
        {
            case 1:
                CrearCuenta();
                break;
            case 2:
                AccederCuenta();
                break;
            case 3:
                WriteLine("Gracias por usar DAW BANK. ¡Hasta pronto!");
                salirBanco = true;
                break;
            default:
                WriteLine("ERROR: Opción no válida.");
                break;
        }
    } while (!salirBanco);
}


void CrearCuenta()
{
    if (totalCuentas >= cuentas.Length)
    {
        WriteLine("ERROR: SE HA ALCANZADO EL MÁXIMO DE CUENTAS");
        return;
    }
    Write("INTRODUCE TU NOMBRE: ");
    string titular = (ReadLine() ?? "Desconocido").Trim().ToUpper();

    Write("INTRODUCE TU DNI: ");
    string dniInput = (ReadLine() ?? "").Trim().ToUpper();
    
    
    //Recorro las cuentas que hay para asegurarme de que no se repite el DNI
    for (int i = 0; i < totalCuentas; i++)
    {
        if (cuentas[i].GetDNI() == dniInput)
        {
            WriteLine("ERROR: Ya existe una cuenta registrada con ese DNI.");
            return; // Cortamos el método para no crearla
        }
    }
    
    //Creamos la cuenta validando el DNI
    try
    {
        var nuevaCuenta = new CuentaBancaria { _titular = titular }; //Hay que inicializarlo siempre (init)
        nuevaCuenta.SetDNI(dniInput);

        // Guardamos la cuenta en el array y sumamos 1 al contador
        cuentas[totalCuentas] = nuevaCuenta;
        totalCuentas++;

        WriteLine("===CUENTA CREADA CON ÉXITO===");
    }
    catch (ArgumentException ex)
    {
        WriteLine(ex.Message);
    }
}

void AccederCuenta()
{
    if (totalCuentas == 0) //Si no hay cuentas, no puedo acceder a ninguna
    {
        Clear();
        WriteLine("===ERROR: NO HAY CUENTAS===");
        return;
    }

    bool dniVálido = false;
    string dniInput;
    do
    {
        Write("INTRODUCE TU DNI: ");
        string patrónDni = @"^[0-9]{8}[A-Za-z]$";
        dniInput = (ReadLine() ?? "").Trim().ToUpper();
        dniVálido = Regex.IsMatch(dniInput, patrónDni);
        
        if(!dniVálido)
            WriteLine("Introduce un DNI válido");
    } while (!dniVálido);

    for (int i = 0; i <= totalCuentas; i++)
    {
        if (cuentas[i].GetDNI() == dniInput)
        {
            Clear();
            WriteLine($"BIENVENIDO A TU CUENTA, {cuentas[i]._titular}");
            MenúCuenta(cuentas[i]);
            return;
        }
    }
    WriteLine("ERROR: NO SE HA ENCONTRADO NINGUNA CUENTA CON ESE DNI");

}

void MenúCuenta(CuentaBancaria cuentaActiva)
{
    bool salir = false;
    int opcionInput = 0;
    do
    {
        
       
        WriteLine("1. INGRESAR DINERO");
        WriteLine("2. RETIRAR DINERO");
        WriteLine("3. MOSTRAR INFORMACIÓN DE LA CUENTA");
        WriteLine("4. SALIR AL MENÚ PRINCIPAL");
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
                        cuentaActiva.IngresarSaldo(ingreso); 
                    else 
                        WriteLine("ERROR: INTRODUCE UN NÚMERO VÁLIDO");
                    break;
                case 2:
                    Write("Cantidad a retirar: ");
                    if (decimal.TryParse(ReadLine(), out decimal retirado))
                        cuentaActiva.SacarSaldo(retirado);
                    else
                        WriteLine("ERROR: INTRODUCE UN NÚMERO VÁLIDO");
                    break;
                case 3:
                    cuentaActiva.SacarInfo();
                    break;
                case 4:
                    Salir();
                    salir = true;
                    break; 
                default:
                    Clear();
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
}