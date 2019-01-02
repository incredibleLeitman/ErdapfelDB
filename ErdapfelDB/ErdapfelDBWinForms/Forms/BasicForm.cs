using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public class BasicForm : Form
    {
        private Point m_dragStart;
        private string m_cursor;

        [Browsable(true)]
        [Category("Appearance")]
        public string CursorImage // {get; set;}
        {
            get
            {
                return m_cursor;
            }

            set
            {
                m_cursor = value;
                SetCursor();
            }
        }

        // needed for custom cursor
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern IntPtr LoadCursorFromFile(string filename);

        public void SetCursor()
        {
            // setting default cursor to something more amazing:
            if (/*String.IsNullOrWhiteSpace(CursorImage) == false && */System.IO.File.Exists(CursorImage))
            {
                try
                {
                    // TODO: use ressource file
                    Bitmap bmp = (Bitmap)Bitmap.FromFile(CursorImage);
                    //bmp.MakeTransparent(Color.Black);
                    this.Cursor = new Cursor(bmp.GetHicon());
                }
                catch (Exception e)
                {
                    MessageBox.Show("Exception: " + e.ToString());
                }
            }
        }

        public BasicForm()
        {
            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.BackColor = System.Drawing.Color.BurlyWood;
            this.TransparencyKey = this.BackColor;

            InitializeComponent();
        }

        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            m_dragStart = e.Location;
        }

        private void OnMouseUp(object sender, MouseEventArgs e)
        {
            m_dragStart = new Point(0, 0);
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (m_dragStart.IsEmpty == false)
            {
                this.Location = new Point(
                    this.Location.X - (m_dragStart.X - e.X),
                    this.Location.Y - (m_dragStart.Y - e.Y));
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // BasicForm
            // 
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Name = "BasicForm";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OnMouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.OnMouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.OnMouseUp);
            this.ResumeLayout(false);

        }

        protected void Button_Click(object sender, EventArgs e)
        {
            if (sender.GetType().IsAssignableFrom(typeof(Button)))
            {
                Button button = (Button)sender;
                if (button.Text == "Schließen")
                {
                    this.Close();
                }
                else if (button.Text == "Anbaugebiete")
                {
                    Areas areas = new Areas(null);
                    areas.Show();
                }
                else if (button.Text == "Anekdoten")
                {
                    Anecdotes anecdotes = new Anecdotes(null);
                    anecdotes.Show();
                }
                else if (button.Text == "Geschäfte")
                {
                    Shops shops = new Shops(null);
                    shops.Show();
                }
                else if (button.Text == "Gerichte")
                {
                    Recipes recipes = new Recipes(null);
                    recipes.Show();
                }
                else if (button.Text == "Sorten")
                {
                    Sortes sortes = new Sortes(null);
                    sortes.Show();
                }
                else if (button.Text == "Geschmäcker")
                {
                    throw new NotImplementedException("Geschmäcker not implemented yet");
                }
            }
        }
    }
}
