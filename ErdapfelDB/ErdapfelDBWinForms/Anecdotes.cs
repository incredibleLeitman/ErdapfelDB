using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public partial class Anecdotes : Form
    {
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern IntPtr LoadCursorFromFile(string filename);

        public Anecdotes()
        {
            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();

            // setting default cursor to something more amazing:
            try
            {
                // TODO: use ressource file
                Bitmap bmp = (Bitmap)Bitmap.FromFile("..\\..\\resources\\icon\\lupe_small.png");
                //bmp.MakeTransparent(Color.Black);
                this.Cursor = new Cursor(bmp.GetHicon());
            }
            catch (Exception e)
            {
                MessageBox.Show("Exception: " + e.ToString());
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath wantedshape = new System.Drawing.Drawing2D.GraphicsPath();
            //wantedshape.AddEllipse(0, 0, this.Width, this.Height);
            wantedshape.AddRectangle(new Rectangle(0, 0, this.Width, this.Height));
            this.Region = new Region(wantedshape);
        }
    }
}
