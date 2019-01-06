using ErdapfelDBWinForms.Forms;
using ErdapfelDBWinForms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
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

            //listBox1.SelectedItem = i_recipe;
            if (i_recipe != null)
            {
                foreach (object item in listBox1.Items)
                {
                    if (item.ToString().Equals(i_recipe.Name))
                    {
                        listBox1.SelectedItem = item;
                        break;
                    }
                }
            }

            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl == groupBox1 || ctrl.GetType() != typeof(GroupBox)) continue;

                GroupBox group = (GroupBox)ctrl;
                group.Text += Constants.ARR_DOWN;
                group.MouseClick += new MouseEventHandler(base.GroupBox_MouseClicked);
            }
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
            fillEditMask(DBConnection.GetItemForID<Recipe>(((BasicModel)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Recipe i_recipe)
        {
            groupBox1.Tag = i_recipe; // update modell to include id

#if DEV_MODE
            textBox2.Text = Recipe.ToString(i_recipe);
#else
            textBox2.Text = i_recipe.Name + "\r\n" +
                "Dauer: " + i_recipe.Duration + "\r\n" +
                "Schwierigkeit: " + i_recipe.Difficulty + "\r\n" +
                "Anleitung: " + i_recipe.Instructions;
            AddReferences(groupBox2, i_recipe.Anecdotes.Cast<BasicModel>().ToList());
            AddReferences(groupBox3, i_recipe.Sortes.Cast<BasicModel>().ToList());
            this.ResizeGroups();
#endif
        }

        protected override void ResizeGroups()
        {
            base.ResizeGroups(panel1.Height - 10, groupBox1, new List<GroupBox> { groupBox2, groupBox3 } );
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
