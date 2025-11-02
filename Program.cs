using System;

namespace ConsoleApp3_1
{
    /// <summary>
    /// Clasa principală a aplicației.
    /// Conține metoda Main, punctul de intrare în program.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Punctul de intrare în aplicație.
        /// Creează și rulează fereastra 3D principală.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // Crează o instanță a ferestrei 3D
            using (Window3D win = new Window3D())
            {
                // Rulează aplicația cu aproximativ 55 cadre pe secundă
                win.Run(55.0);
            }
        }
    }
}
