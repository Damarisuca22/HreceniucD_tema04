using OpenTK;
using System;
using System.Drawing;

namespace ConsoleApp3_1
{
    /// <summary>
    /// Clasa Aleator oferă funcționalități pentru generarea de valori aleatoare.
    /// Include culori RGB, puncte 3D și numere întregi.
    /// </summary>
    class Aleator
    {
        // Generator de numere aleatoare
        private readonly Random gen = new Random();

        // Interval pentru coordonate 3D
        private const int MinCoord = -35;
        private const int MaxCoord = 36;

        // Interval pentru componentele RGB ale culorii
        private const int CulMin = 50;
        private const int CulMax = 255;

        /// <summary>
        /// Generează o culoare RGB aleatoare.
        /// </summary>
        /// <returns>Un obiect Color cu valori random pentru R, G și B</returns>
        public Color CuloareLaIntamplare()
        {
            return Color.FromArgb(gen.Next(CulMin, CulMax),
                                  gen.Next(CulMin, CulMax),
                                  gen.Next(CulMin, CulMax));
        }

        /// <summary>
        /// Generează un punct 3D cu coordonate întregi aleatoare.
        /// </summary>
        /// <returns>Vector3 cu valori aleatoare pentru X, Y și Z</returns>
        public Vector3 PunctRandom()
        {
            return new Vector3(
                gen.Next(MinCoord, MaxCoord),
                gen.Next(MinCoord, MaxCoord),
                gen.Next(MinCoord, MaxCoord)
            );
        }

        /// <summary>
        /// Returnează un număr întreg aleator între -20 și 20 inclusiv.
        /// </summary>
        public int IntRandom()
        {
            return gen.Next(-20, 21);
        }

        /// <summary>
        /// Returnează un număr întreg aleator între 0 și max-1.
        /// </summary>
        /// <param name="max">Valoarea maximă exclusă</param>
        public int IntRandom(int max)
        {
            return gen.Next(max);
        }

        /// <summary>
        /// Returnează un număr întreg aleator între min și max-1.
        /// </summary>
        /// <param name="min">Valoarea minimă inclusă</param>
        /// <param name="max">Valoarea maximă exclusă</param>
        public int IntRandom(int min, int max)
        {
            return gen.Next(min, max);
        }
    }
}
