using ErdapfelDBWinForms.Models;
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;

namespace ErdapfelDBWinForms
{
    public partial class Tastes : BasicForm
    {
        public Tastes (Taste i_taste)
        {
            this.CursorImage = "..\\..\\resources\\icon\\fork_small.png";
            InitializeComponent();

            List<BasicModel> list = DBConnection.GetAllModelsOfType(typeof(Taste));
            listBox1.Items.AddRange(list.ToArray());

            listBox1.SelectedItem = i_taste;
        }

        private void button_Click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1) return;
            
            fillEditMask((Taste)DBConnection.GetItemForID(typeof(Taste), ((Taste)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Taste i_taste)
        {
            this.label2.Text = Taste.ToString(i_taste);
        }
    }
}
