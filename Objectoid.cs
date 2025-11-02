using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Drawing;

namespace ConsoleApp3_1
{
    /// <summary>
    /// Cub care poate cadea sub actiunea gravitatiei si poate fi desenat.
    /// </summary>
    class Cubulet
    {
        private static readonly Random rnd = new Random();

        private bool vizibil;
        private Color culoare;
        private Vector3 poz;
        private float dim;
        private float vitezaY;
        private bool peSol;

        /// <summary>
        /// Constructor cu pozitie, dimensiune si culoare.
        /// </summary>
        public Cubulet(Vector3 p, float d, Color c)
        {
            poz = p;
            dim = d;
            culoare = c;
            vizibil = true;
            vitezaY = 0f;
            peSol = false;
        }

        /// <summary>
        /// Constructor fara culoare: genereaza random.
        /// </summary>
        public Cubulet(Vector3 p, float d)
            : this(p, d, Color.FromArgb(rnd.Next(80, 255), rnd.Next(80, 255), rnd.Next(80, 255))) { }

        /// <summary>
        /// Constructor default: pozitie sus si dimensiune 8.
        /// </summary>
        public Cubulet() : this(new Vector3(0f, 40f, 0f), 8f) { }

        /// <summary>Comuta vizibilitatea cubului.</summary>
        public void Comuta() => vizibil = !vizibil;

        /// <summary>Ascunde cubul.</summary>
        public void Ascunde() => vizibil = false;

        /// <summary>Arata cubul.</summary>
        public void Arata() => vizibil = true;

        /// <summary>Updateaza pozitia cubului cu gravitatea daca este activata.</summary>
        public void Update(float timp, bool gravOn)
        {
            if (!gravOn || peSol) return;

            float grav = -18f;
            vitezaY += grav * timp;
            poz.Y += vitezaY * timp;

            float limita = dim * 0.5f;
            if (poz.Y <= limita)
            {
                poz.Y = limita;
                vitezaY = 0f;
                peSol = true;
            }
        }

        /// <summary>Deseneaza cubul in OpenGL.</summary>
        public void Deseneaza()
        {
            if (!vizibil) return;

            float r = dim * 0.5f;

            GL.PushMatrix();
            GL.Translate(poz);
            GL.Color3(culoare);

            GL.Begin(PrimitiveType.Quads);

            // jos
            GL.Normal3(0, -1, 0);
            GL.Vertex3(-r, -r, -r); GL.Vertex3(+r, -r, -r);
            GL.Vertex3(+r, -r, +r); GL.Vertex3(-r, -r, +r);

            // sus
            GL.Normal3(0, 1, 0);
            GL.Vertex3(-r, +r, +r); GL.Vertex3(+r, +r, +r);
            GL.Vertex3(+r, +r, -r); GL.Vertex3(-r, +r, -r);

            // fata
            GL.Normal3(0, 0, 1);
            GL.Vertex3(-r, -r, +r); GL.Vertex3(-r, +r, +r);
            GL.Vertex3(+r, +r, +r); GL.Vertex3(+r, -r, +r);

            // spate
            GL.Normal3(0, 0, -1);
            GL.Vertex3(+r, -r, -r); GL.Vertex3(+r, +r, -r);
            GL.Vertex3(-r, +r, -r); GL.Vertex3(-r, -r, -r);

            // stanga
            GL.Normal3(-1, 0, 0);
            GL.Vertex3(-r, -r, -r); GL.Vertex3(-r, +r, -r);
            GL.Vertex3(-r, +r, +r); GL.Vertex3(-r, -r, +r);

            // dreapta
            GL.Normal3(1, 0, 0);
            GL.Vertex3(+r, -r, +r); GL.Vertex3(+r, +r, +r);
            GL.Vertex3(+r, +r, -r); GL.Vertex3(+r, -r, -r);

            GL.End();
            GL.PopMatrix();
        }
    }
}
