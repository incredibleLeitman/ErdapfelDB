using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public partial class Form1 : Form
    {
        public Form1 ()
        {
            InitializeComponent();
        }

        protected override void OnPaint (PaintEventArgs e)
        {
        }

        public void refreshGui ()
        {
            listBox1.Items.Clear();
            try
            {
                List<Recipe> recipes = DBConnection.GetAllRecipes();
                /*foreach (Recipe r in recipes)
                {
                    listBox1.Items.Add(r);
                }*/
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
    }
}
