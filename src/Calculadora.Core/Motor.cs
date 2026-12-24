using System.Globalization;

namespace Calculadora.Core;

public class Motor
{
    private const string Digitos = "0123456789";
    private const string Operadores = "+-×÷";
    private const int MaxDigitos = 12;

    private decimal _acumulado;
    private char? _operador;
    private bool _esperandoNumero = true;

    public string Pantalla { get; private set; } = "0";

    public void Presionar(char tecla)
    {
        if (tecla == 'C') Limpiar();
        else if (tecla == '=') Igual();
        else if (Digitos.Contains(tecla)) AgregarDigito(tecla);
        else if (Operadores.Contains(tecla)) ElegirOperador(tecla);
        else throw new ArgumentException($"Tecla no soportada: {tecla}");
    }

    private decimal Valor =>
        Pantalla == "Error" ? 0 : decimal.Parse(Pantalla, CultureInfo.InvariantCulture);

    private void AgregarDigito(char digito)
    {
        if (_esperandoNumero || Pantalla == "0") Pantalla = digito.ToString();
        else if (Pantalla.Length < MaxDigitos) Pantalla += digito;
        _esperandoNumero = false;
    }

    private void ElegirOperador(char operador)
    {
        Igual();
        _acumulado = Valor;
        _operador = operador;
        _esperandoNumero = true;
    }

    private void Igual()
    {
        if (_operador is null || _esperandoNumero) return;
        try
        {
            Mostrar(Calcular(_acumulado, _operador.Value, Valor));
        }
        catch (ArithmeticException)
        {
            Pantalla = "Error";
        }
        _operador = null;
        _esperandoNumero = true;
    }

    private static decimal Calcular(decimal a, char operador, decimal b) => operador switch
    {
        '+' => a + b,
        '-' => a - b,
        '×' => a * b,
        '÷' => Math.Round(a / b, 8),
        _ => throw new InvalidOperationException($"Operador no soportado: {operador}")
    };

    private void Mostrar(decimal valor) =>
        Pantalla = valor.ToString("0.########", CultureInfo.InvariantCulture);

    private void Limpiar()
    {
        _acumulado = 0;
        _operador = null;
        _esperandoNumero = true;
        Pantalla = "0";
    }
}
