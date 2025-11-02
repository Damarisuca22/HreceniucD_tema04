using OpenTK.Graphics.OpenGL;
using System.Drawing;

namespace ConsoleApp3_1
{
    /// <summary>
    /// Clasa care deseneaza grila pe planul XZ.
    /// Este utilă pentru orientarea în scenă și poziționarea obiectelor.
    /// </summary>
    class Plasa3D
    {
        // Determină dacă grila este vizibilă
        private bool vizibil = true;

        // Culoarea liniilor grilei
        private readonly Color culoareLinii = Color.LightSteelBlue;

        // Pasul între linii și numărul de unități
        private const int Pas = 12;
        private const int NrUnitati = 60;

        // Distanța maximă pe care se desenează grila
        private const int Distanta = Pas * NrUnitati;

        /// <summary>
        /// Afișează grila (set vizibil la true).
        /// </summary>
        public void Afiseaza() => vizibil = true;

        /// <summary>
        /// Ascunde grila (set vizibil la false).
        /// </summary>
        public void Ascunde() => vizibil = false;

        /// <summary>
        /// Comută vizibilitatea grilei între ON și OFF.
        /// </summary>
        public void Comuta() => vizibil = !vizibil;

        /// <summary>
        /// Desenează grila pe planul XZ folosind OpenGL.
        /// Se desenează linii paralele cu axele X și Z.
        /// </summary>
        public void Deseneaza()
        {
            if (!vizibil) return;

            GL.Begin(PrimitiveType.Lines);
            GL.Color3(culoareLinii);

            for (int p = -Distanta; p <= Distanta; p += Pas)
            {
                // Linii pe direcția Z
                GL.Vertex3(p, 0, -Distanta);
                GL.Vertex3(p, 0, Distanta);

                // Linii pe direcția X
                GL.Vertex3(-Distanta, 0, p);
                GL.Vertex3(Distanta, 0, p);
            }

            GL.End();
        }
    }
}
