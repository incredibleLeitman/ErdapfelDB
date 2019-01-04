using ErdapfelDBWinForms.Forms;
using ErdapfelDBWinForms.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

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
            if (listBox1.SelectedIndex == -1)
            {
                m_buttonEdit.Enabled = false;
                return;
            }

            m_buttonEdit.Enabled = true;
            fillEditMask((Recipe)DBConnection.GetItemForID(typeof(Recipe), ((Recipe)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Recipe i_recipe)
        {
            this.label2.Text = Recipe.ToString(i_recipe);

            // update modell to include id
            //listBox1.Items[listBox1.SelectedIndex] = i_recipe; // causes invalidation to StackOverflow
            groupBox1.Tag = i_recipe;
        }

        private void m_buttonAdd_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            Recipe recipe = null;
            if (button == m_buttonEdit)
            {
                //recipe = ((Recipe)listBox1.Items[listBox1.SelectedIndex]);
                recipe = (Recipe)groupBox1.Tag;
            }

            RecipesAdd add = new RecipesAdd(recipe);
            add.ShowDialog();
            if (add.DialogResult == DialogResult.OK)
            {
                if (add.Recipe.Id == 0)
                {
                    DBConnection.InsertRecipe(add.Recipe);
                    //listBox1.Items.Add(add.Recipe); // has no valid ID
                    listBox1.Items.Clear();
                    List<BasicModel> list = DBConnection.GetAllModelsOfType(typeof(Recipe));
                    listBox1.Items.AddRange(list.ToArray());
                    listBox1.SelectedIndex = listBox1.Items.Count - 1;
                }
                else
                {
                    DBConnection.UpdateRecipe(add.Recipe);
                    listBox1.Items[listBox1.SelectedIndex] = add.Recipe;
                }
            }
        }
    }
}
