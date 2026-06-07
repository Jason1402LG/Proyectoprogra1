namespace Proyectoprogra1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            SQLitePCL.Batteries_V2.Init();
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}