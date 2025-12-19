using System;
using System.Windows.Forms;
using System.Threading;

namespace Graphics
{
    public partial class GraphicsForm : Form
    {
        Renderer renderer = new Renderer();

        public GraphicsForm()
        {
            InitializeComponent();

            // تهيئة OpenGL
            simpleOpenGlControl1.InitializeContexts();

            // تهيئة Renderer
            renderer.Initialize();

            // خلي الـ OpenGL Control يستقبل الـ KeyPress
            simpleOpenGlControl1.Focus();

            // تشغيل الـ Timer
            programTimer.Enabled = true;
        }

        private void GraphicsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            renderer.CleanUp();
        }

        private void simpleOpenGlControl1_Paint(object sender, PaintEventArgs e)
        {
            renderer.Update();
            renderer.Draw();
        }

        private void programTimer_Tick(object sender, EventArgs e)
        {
            simpleOpenGlControl1.Refresh();
        }

        private void simpleOpenGlControl1_KeyPress(object sender, KeyPressEventArgs e)
        {
            float move = 0.05f;
            if (e.KeyChar == 'd') renderer.translationX += move;
            if (e.KeyChar == 'a') renderer.translationX -= move;
            if (e.KeyChar == 'w') renderer.translationY += move;
            if (e.KeyChar == 's') renderer.translationY -= move;
            if (e.KeyChar == 'z') renderer.translationZ += move;
            if (e.KeyChar == 'c') renderer.translationZ -= move;
            if (e.KeyChar == 'q') renderer.rotationSpeed = (renderer.rotationSpeed == 0 ? 1f : 0);
            simpleOpenGlControl1.Refresh();

        }
        private void simpleOpenGlControl1_Load(object sender, EventArgs e)
        {
        }
    }
}
