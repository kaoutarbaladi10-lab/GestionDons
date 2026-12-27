namespace GestionDons;

public static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        // dotnet run -- --seed votre@email.com
        if (args.Length == 2 && args[0] == "--seed")
            MessageBox.Show(Data.DbSeeder.Remplir(args[1]), "DonsApp");

        Data.DbSeeder.AlegerPhotos();

        Application.Run(new Views.LoginView());
    }
}
