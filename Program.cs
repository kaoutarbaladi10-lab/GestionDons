namespace GestionDons;

public static class Program
{
    [STAThread]
    static void Main()
    {
        try
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Views.LoginView());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur au démarrage :\n\n{ex.Message}\n\n{ex.StackTrace}",
                "DonsApp - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
