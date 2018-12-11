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
    public partial class Sortes : BasicForm
    {
        public Sortes ()
        {
            this.CursorImage = "..\\..\\resources\\icon\\fork_small.png";
            this.setCursor();
            InitializeComponent();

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
                //List<Recipe> recipes = DBConnection.GetAllRecipes();
                //listBox1.Items.AddRange(recipes.ToArray());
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
            //Application.Exit();
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Anecdotes anecdotes = new Anecdotes();
            anecdotes.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Areas areas = new Areas();
            areas.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Shops shops = new Shops();
            shops.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Recipes recipes = new Recipes();
            recipes.Show();
        }
    }
}
