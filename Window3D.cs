using OpenTK;
using OpenTK.Graphics;
using OpenTK.Input;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ConsoleApp3_1
{
    /// <summary>
    /// Fereastra principală 3D a aplicației.
    /// Gestionează proiecția, camera, inputul de la tastatură și mouse,
    /// randarea cuburilor și grilei, și logica de gravitație.
    /// </summary>
    class Window3D : GameWindow
    {
        // Stările anterioare ale tastaturii și mouse-ului pentru detectarea inputului
        private KeyboardState prevKb;
        private MouseState prevMs;

        // Generator de valori aleatoare pentru culori și poziții
        private readonly Aleator gen;

        // Obiectele de scenă: axe, grilă și cameră
        private readonly AxeCoordonate axe;
        private readonly Plasa3D plasa;
        private readonly CameraIso cam;

        // Lista cuburilor din scenă
        private readonly List<Cubulet> cuburi;

        // Gravitația este activă/inactivă
        private bool grav = true;

        // Culoarea de fundal implicită
        private readonly Color BkgDefault = Color.FromArgb(40, 42, 44);

        /// <summary>
        /// Constructor. Inițializează fereastra, VSync, generatorul de valori aleatoare,
        /// obiectele de scenă și lista de cuburi.
        /// </summary>
        public Window3D()
            : base(1280, 768, new GraphicsMode(32, 24, 0, 8))
        {
            VSync = VSyncMode.On;

            gen = new Aleator();
            axe = new AxeCoordonate();
            plasa = new Plasa3D();
            cam = new CameraIso();
            cuburi = new List<Cubulet>();

            Ajutor();
        }

        /// <summary>
        /// Apelată la încărcarea ferestrei.
        /// Setează OpenGL DepthTest și culoarea de fundal.
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.ClearColor(BkgDefault);
        }

        /// <summary>
        /// Apelată când fereastra se redimensionează.
        /// Actualizează viewport-ul și proiecția 3D.
        /// </summary>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            GL.Viewport(0, 0, Width, Height);

            Matrix4 proj = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.PiOver4, Width / (float)Height, 1f, 600f);

            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref proj);

            cam.SetCamera();
        }

        /// <summary>
        /// Apelata în fiecare cadru pentru a actualiza starea jocului.
        /// Gestionază input-ul, mișcarea camerei, adăugarea/ștergerea cuburilor
        /// și actualizarea gravitației.
        /// </summary>
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            KeyboardState kb = Keyboard.GetState();
            MouseState ms = Mouse.GetState();

            // Ieșire și afișare ajutor
            if (kb[Key.Escape]) Exit();
            if (kb[Key.H] && !prevKb[Key.H]) Ajutor();

            // Resetare scenă
            if (kb[Key.R] && !prevKb[Key.R])
            {
                GL.ClearColor(BkgDefault);
                cuburi.Clear();
                plasa.Afiseaza();
                axe.Arata();
            }

            // Comutarea vizibilității grilei și axelor
            if (kb[Key.M] && !prevKb[Key.M]) plasa.Comuta();
            if (kb[Key.X] && !prevKb[Key.X]) axe.ComutaVizibilitate();

            // Culoare fundal aleatoare și gravitație ON/OFF
            if (kb[Key.C] && !prevKb[Key.C]) GL.ClearColor(gen.CuloareLaIntamplare());
            if (kb[Key.G] && !prevKb[Key.G]) grav = !grav;

            // Controlul camerei
            if (kb[Key.W]) cam.Inainte();
            if (kb[Key.S]) cam.Inapoi();
            if (kb[Key.A]) cam.Stanga();
            if (kb[Key.D]) cam.Dreapta();
            if (kb[Key.Q]) cam.Sus();
            if (kb[Key.E]) cam.Jos();

            // Mouse: adaugă cub / șterge cuburi
            if (ms.LeftButton == ButtonState.Pressed && prevMs.LeftButton == ButtonState.Released)
                AdaugaCub();
            if (ms.RightButton == ButtonState.Pressed && prevMs.RightButton == ButtonState.Released)
                cuburi.Clear();

            // Actualizeaza fiecare cub cu gravitatie
            for (int i = 0; i < cuburi.Count; i++)
                cuburi[i].Update((float)e.Time, grav);

            // Salveaza starile curente pentru următorul cadru
            prevKb = kb;
            prevMs = ms;
        }

        /// <summary>
        /// Apelata pentru a desena scena în fiecare cadru.
        /// Include grila, axele și toate cuburile.
        /// </summary>
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            plasa.Deseneaza();
            axe.Deseneaza();

            foreach (Cubulet c in cuburi)
                c.Deseneaza();

            SwapBuffers();
        }

        /// <summary>
        /// Afiseaza în consola lista de comenzi disponibile pentru utilizator.
        /// </summary>
        private void Ajutor()
        {
            Console.WriteLine("");
            Console.WriteLine("=== CONTROALE ===");
            Console.WriteLine("Esc - iesire");
            Console.WriteLine("H   - ajutor");
            Console.WriteLine("M   - grid ON/OFF");
            Console.WriteLine("X   - axe ON/OFF");
            Console.WriteLine("C   - fundal random");
            Console.WriteLine("R   - reset scena");
            Console.WriteLine("G   - gravitate ON/OFF");
            Console.WriteLine("Click stanga  - adauga cub");
            Console.WriteLine("Click dreapta - sterge cuburi");
        }

        /// <summary>
        /// Creeaza un cub nou la o inăltime aleatoare si il adauga în lista de cuburi.
        /// </summary>
        private void AdaugaCub()
        {
            Vector3 p = gen.PunctRandom();
            p.Y = gen.IntRandom(25, 90);
            cuburi.Add(new Cubulet(p, 7f));
        }
    }
}
