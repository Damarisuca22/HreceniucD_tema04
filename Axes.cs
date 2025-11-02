using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Drawing;

namespace ConsoleApp3_1
{
    /// <summary>
    /// Clasa care deseneaza axele XYZ in scena 3D.
    /// </summary>
    class AxeCoordonate
    {
        private bool esteVizibil = true;
        private const int LungimeAxa = 90;

        /// <summary>
        /// Constructor care poate seta daca axele sunt vizibile la start.
        /// </summary>
        public AxeCoordonate(bool pornit = true)
        {
            esteVizibil = pornit;
        }

        /// <summary>
        /// Deseneaza axele in scena, daca sunt vizibile.
        /// </summary>
        public void Deseneaza()
        {
            if (!esteVizibil) return;

            GL.LineWidth(2.0f);

            GL.Begin(PrimitiveType.Lines);

            // X - mov
            GL.Color3(Color.MediumPurple);
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(LungimeAxa, 0, 0);

            // Y - galben
            GL.Color3(Color.Gold);
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(0, LungimeAxa, 0);

            // Z - turcoaz
            GL.Color3(Color.DarkCyan);
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(0, 0, LungimeAxa);

            GL.End();
        }

        /// <summary>Arata axele.</summary>
        public void Arata() => esteVizibil = true;

        /// <summary>Ascunde axele.</summary>
        public void Ascunde() => esteVizibil = false;

        /// <summary>Comuta vizibilitatea axelor.</summary>
        public void ComutaVizibilitate() => esteVizibil = !esteVizibil;
    }
}
