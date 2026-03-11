using System;
using System.Drawing;
using System.Windows.Forms;

public partial class Form1 : Form
{
    private TextBox txtEntrada;
    private Button btnInverter;
    private Label lblResultado;

    public Form1()
    {
        ConfigurarComponentes();
    }

    private void ConfigurarComponentes()
    {
        this.Text = "Inversor de Strings";
        this.Size = new Size(300, 200);

        txtEntrada = new TextBox { Location = new Point(20, 20), Width = 240 };
        btnInverter = new Button { Location = new Point(20, 50), Text = "Inverter Texto", Width = 240 };
        lblResultado = new Label { Location = new Point(20, 90), Width = 240, Height = 40, Text = "O resultado aparecerá aqui." };

        // Evento de clique
        btnInverter.Click += (s, e) => {
            string textoOriginal = txtEntrada.Text;
            char[] arrayChar = textoOriginal.ToCharArray();
            Array.Reverse(arrayChar);
            lblResultado.Text = new string(arrayChar);
        };

        this.Controls.Add(txtEntrada);
        this.Controls.Add(btnInverter);
        this.Controls.Add(lblResultado);
    }
}