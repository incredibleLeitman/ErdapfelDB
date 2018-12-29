using System;
using System.Drawing;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public partial class Sortes : BasicForm
    {
        public Sortes ()
        {
            this.CursorImage = "..\\..\\resources\\icon\\fork_small.png";
            this.SetCursor();
            InitializeComponent();

            RefreshGui(); // show all DB entries
        }

        protected override void OnPaint (PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath wantedshape = new System.Drawing.Drawing2D.GraphicsPath();
            wantedshape.AddEllipse(0, 0, this.Width, this.Height);
            this.Region = new Region(wantedshape);
        }

        public void RefreshGui ()
        {
            listBox1.Items.Clear();
            try
            {
                //List<Recipe> recipes = DBConnection.GetAllRecipes();
                //listBox1.Items.AddRange(recipes.ToArray());
            }
            catch (System.Exception e) // TODO: correct exception handling
            {
                MessageBox.Show("Exception: " + e.ToString());
            }

        }

        private void button_Click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }
    }
}
