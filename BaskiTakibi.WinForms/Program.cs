namespace BaskiTakibi.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var giris = new BaglantiFormu();
        if (giris.ShowDialog() == DialogResult.OK && giris.AnaForm is { } form)
        {
            Application.Run(form);
        }
    }
}
