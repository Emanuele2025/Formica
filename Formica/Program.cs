namespace Formica
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();


            //Gestione del database nella cartella utente
            string dataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Formica");
            Directory.CreateDirectory(dataDir);

            string dbPath = Path.Combine(dataDir, "Formica.db");
            string dbOrigine = Path.Combine(Application.StartupPath,"Database","formica.db");

            if (!File.Exists(dbPath))
            {
                File.Copy(dbOrigine, dbPath);
            }
            Utility.PercorsoDatabase = dbPath;

            Application.Run(new Form1());
        }
    }
}