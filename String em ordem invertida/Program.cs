using System;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        // Inicia o loop de mensagens da aplicação com o Form1
        Application.Run(new Form1());
    }
}