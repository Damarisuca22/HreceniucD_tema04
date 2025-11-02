using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace ConsoleApp3_1
{
    /// <summary>
    /// Clasa pentru camera izometrica. Permite miscarea camerei in 3D.
    /// </summary>
    class CameraIso
    {
        private Vector3 pozitie;
        private Vector3 tinta;
        private Vector3 sus;


        private const float PAS = 1.5f;

        /// <summary>
        /// Constructor: seteaza pozitia initiala a camerei si unde priveste.
        /// </summary>
        public CameraIso()
        {
            pozitie = new Vector3(180, 150, 60);
            tinta = new Vector3(0, 0, 0);
            sus = new Vector3(0, 1, 0);
        }

        /// <summary>
        /// Aplica camera in OpenGL.
        /// </summary>
        public void SetCamera()
        {
            Matrix4 cam = Matrix4.LookAt(pozitie, tinta, sus);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref cam);
        }

        /// <summary>Muta camera la dreapta.</summary>
        public void Dreapta() { 
            pozitie.Z += PAS; tinta.Z += PAS; SetCamera(); }

        /// <summary>Muta camera la stanga.</summary>
        public void Stanga() {
            pozitie.Z -= PAS; tinta.Z -= PAS; SetCamera(); }

        /// <summary>Muta camera inainte.</summary>
        public void Inainte() {
            pozitie.X -= PAS; tinta.X -= PAS; SetCamera(); }

        /// <summary>Muta camera inapoi.</summary>
        public void Inapoi() { 
            pozitie.X += PAS; tinta.X += PAS; SetCamera(); }

        /// <summary>Muta camera in sus.</summary>
        public void Sus() {
            pozitie.Y += PAS; tinta.Y += PAS; SetCamera(); }

        /// <summary>Muta camera in jos.</summary>
        public void Jos() {
            pozitie.Y -= PAS; tinta.Y -= PAS; SetCamera(); }
    }
}
