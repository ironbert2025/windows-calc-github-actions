using Calculadora.Core;

namespace Calculadora.App;

public class MainForm : Form
{
    private static readonly string[][] Teclas =
    [
        ["7", "8", "9", "C"],
        ["4", "5", "6", "-"],
        ["1", "2", "3", "+"],
        ["",  "0", "",  "="],
    ];

    private readonly Motor _motor = new();
    private readonly Label _pantalla = new()
    {
        Text = "0",
        Dock = DockStyle.Top,
        Height = 70,
        Font = new Font("Segoe UI", 24),
        TextAlign = ContentAlignment.MiddleRight,
    };

    public MainForm()
    {
        Text = "Calculadora";
        ClientSize = new Size(320, 400);
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(CrearTeclado());
        Controls.Add(_pantalla);
    }

    private TableLayoutPanel CrearTeclado()
    {
        var filas = Teclas.Length;
        var columnas = Teclas[0].Length;
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = filas,
            ColumnCount = columnas,
        };

        for (var c = 0; c < columnas; c++)
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columnas));

        for (var f = 0; f < filas; f++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / filas));
            for (var c = 0; c < columnas; c++)
                if (Teclas[f][c] != "")
                    panel.Controls.Add(CrearBoton(Teclas[f][c]), c, f);
        }

        return panel;
    }

    private Button CrearBoton(string tecla)
    {
        var boton = new Button
        {
            Text = tecla,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 16),
        };
        boton.Click += (_, _) =>
        {
            _motor.Presionar(tecla[0]);
            _pantalla.Text = _motor.Pantalla;
        };
        return boton;
    }
}
