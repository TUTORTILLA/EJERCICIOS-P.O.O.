using System.Globalization;
using System.Text.RegularExpressions;

namespace EjercicioCuentaBancariaConClases.Models;
using static System.Console;

public enum EstadoCuenta
{
    Operativa,
    Bloqueada
}

public class CuentaBancaria
{
    //ATRIBUTOS
    public string _titular { get; init; } = string.Empty; //Único y no modificable
    private string _dni { get; set; } = string.Empty;
    private decimal _saldo = 0; //Debe ser mayor que 0
    private EstadoCuenta _estadoCuenta = EstadoCuenta.Operativa;
    
    
    CultureInfo esES = new CultureInfo("es-ES");
    
    
    
    //=================================================
    //COMPORTAMIENTOS
    //=================================================

    public string GetDNI()
    {
        return _dni;
    }
    public void SetDNI(string dni)
    {
        string patrónDNI = @"^[0-9]{8}[A-Za-z]$";
        bool DniVálido = Regex.IsMatch(dni, patrónDNI);
        if (DniVálido)
        {
            _dni = dni;
        }
        else
        {
            throw new  ArgumentException("ERROR: Ingrese un DNI válido");
        }
        WriteLine("DNI ADMITIDO");
    }

    //=================================================
    //INGRESAR Y SACAR DINERO
    //=================================================
    public void IngresarSaldo(decimal saldoIngreso)
    {
        if (_estadoCuenta == EstadoCuenta.Bloqueada) return; //Si la cuenta está bloqueada, no puede hacer nada
        
        
        if (saldoIngreso <= 0)
        {
            throw new ArgumentException("ERROR: Ingrese una cantidad mínima para retirar");
        }
        _saldo += saldoIngreso;
        WriteLine("SALDO INGRESADO");
    }

    public void SacarSaldo(decimal saldoSacar)
    {
        if (_estadoCuenta == EstadoCuenta.Bloqueada) return; //Si la cuenta está bloqueada, no puede hacer nada
        
        
        if (_saldo == 0)
        {
            throw new ArgumentException("ERROR: SALDO INSUFICIENTE");
        }
        if (_saldo <= saldoSacar)
        {
            throw new ArgumentException("ERROR: SALDO INSUFICIENTE");
        }
        else if(saldoSacar <= 0)
        {
            throw new ArgumentException("ERRO: Ingrese una cantidad mínima para retirar");
        }
        else
        {
            _saldo -= saldoSacar;
            WriteLine("SALDO RETIRADO");
        }
    }
    
    //=================================================
    //SACAR INFORMACIÓN 
    //=================================================
    public void SacarInfo()
    {
        if (_estadoCuenta == EstadoCuenta.Bloqueada) return; //Si la cuenta está bloqueada, no puede hacer nada
        WriteLine();
        WriteLine("===INFORMACIÓN DE LA CUENTA===");
        WriteLine(this.ToString());
        
    }

    public override string ToString()
    {
        return $"Titular de la cuenta: {_titular}\nDNI: {_dni}\nSaldo de la cuenta: {_saldo.ToString("C", esES)}\nEstado: OPERATIVA";
    }
}