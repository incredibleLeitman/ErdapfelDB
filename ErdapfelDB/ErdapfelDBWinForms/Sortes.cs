using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices; // for DLL Import
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public partial class Sortes : Form
    {
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern IntPtr LoadCursorFromFile(string filename);

        public Sortes ()
        {
            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();

            // setting default cursor to something more amazing:
            try
            {
                // TODO: use ressource file
                Bitmap bmp = (Bitmap)Bitmap.FromFile("..\\..\\resources\\icon\\fork_small.png");
                //bmp.MakeTransparent(Color.Black);
                this.Cursor = new Cursor(bmp.GetHicon());
            }
            catch (Exception e)
            {
                MessageBox.Show("Exception: " + e.ToString());
            }

            refreshGui(); // show all DB entries
        }

        protected override void OnPaint (PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath wantedshape = new System.Drawing.Drawing2D.GraphicsPath();
            wantedshape.AddEllipse(0, 0, this.Width, this.Height);
            this.Region = new Region(wantedshape);
        }

        public void refreshGui ()
        {
            listBox1.Items.Clear();
            try
            {
                List<Recipe> recipes = DBConnection.GetAllRecipes();
                listBox1.Items.AddRange(recipes.ToArray());
            }
            catch (System.Exception e) // TODO: correct exception handling
            {
                System.Windows.Forms.MessageBox.Show("Exception: " + e.ToString());
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("TODO: implement Insert!");
            DBConnection.Insert(textBox1.Text);
            refreshGui();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("TODO: implement Modify!");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("TODO: implement Delete!");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            refreshGui();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //Sortes sortes = new Sortes();
            //sortes.Show();
            Anecdotes anecdotes = new Anecdotes();
            anecdotes.Show();
        }

        /*const int WM_CTLCOLOREDIT = 0x0133;
        const int TRANSPARENT = 0x1;
        const int NULL_BRUSH = 0x5;

        [DllImport("gdi32")]
        static extern int SetBkMode(IntPtr hdc, int bkMode);
        [DllImport("gdi32")]
        static extern int SetTextColor(IntPtr hdc, int color);
        [DllImport("gdi32")]
        static extern IntPtr GetStockObject(int fnobject);

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_CTLCOLOREDIT && m.LParam == m_erdText.Handle)//Type is EDIT(TextBox)
            {
                SetBkMode(m.WParam, TRANSPARENT);//Set background transparent
                //SetTextColor(m.WParam, 0xFF);     //font color is red
                m.Result = GetStockObject(NULL_BRUSH);
                return;
            }
            else base.WndProc(ref m);
        }*/
    }
}
