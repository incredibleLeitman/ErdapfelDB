using ErdapfelDBWinForms.Models;
using System;
using System.Collections.Generic;

namespace ErdapfelDBWinForms
{
    public partial class Recipes : BasicForm
    {
        public Recipes(Recipe i_recipe)
        {
            this.CursorImage = "..\\..\\resources\\icon\\kochlöffel_small.png";

            InitializeComponent();

            List<BasicModel> list = DBConnection.GetAllModelsOfType(typeof(Recipe));
            listBox1.Items.AddRange(list.ToArray());

            listBox1.SelectedItem = i_recipe;
        }

        private void button_click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1) return;

            fillEditMask((Recipe)DBConnection.GetItemForID(typeof(Recipe), ((Recipe)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Recipe i_recipe)
        {
            this.label2.Text = Recipe.ToString(i_recipe);
        }
    }
}
