using Calculadora.Core;

namespace Calculadora.Tests;

public class MotorTests
{
    private static string Teclear(string teclas)
    {
        var motor = new Motor();
        foreach (var tecla in teclas) motor.Presionar(tecla);
        return motor.Pantalla;
    }

    [Theory]
    [InlineData("", "0")]
    [InlineData("123", "123")]
    [InlineData("2+3=", "5")]
    [InlineData("2-5=", "-3")]
    [InlineData("12+34-5=", "41")]
    [InlineData("5+-3=", "2")]
    [InlineData("2+3=4", "4")]
    [InlineData("2+3=+1=", "6")]
    [InlineData("12C", "0")]
    [InlineData("67+89=", "156")]
    [InlineData("10-10=", "0")]
    [InlineData("007", "7")]
    [InlineData("6×7=", "42")]
    [InlineData("8÷2=", "4")]
    [InlineData("1÷3=", "0.33333333")]
    [InlineData("1÷4×2=", "0.5")]
    [InlineData("8÷0=", "Error")]
    [InlineData("8÷0=5+1=", "6")]
    public void Calcula(string teclas, string esperado) =>
        Assert.Equal(esperado, Teclear(teclas));

    [Theory]
    [InlineData('%')]
    public void RechazaTeclasNoSoportadas(char tecla) =>
        Assert.Throws<ArgumentException>(() => new Motor().Presionar(tecla));
}
