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

            groupBox2.Text += Constants.ARR_DOWN;
            Console.WriteLine("groupBox2.Text: " + groupBox2.Text.Length);
            groupBox3.Text += Constants.ARR_DOWN;
            //groupBox1.MouseClick += new MouseEventHandler(this.groupBox_MouseClicked);
            groupBox2.MouseClick += new MouseEventHandler(this.groupBox_MouseClicked);
            groupBox3.MouseClick += new MouseEventHandler(this.groupBox_MouseClicked);
        }

        private void groupBox_MouseClicked(object sender, MouseEventArgs e)
        {
            GroupBox group = (GroupBox)sender;
            bool isVisible = group.Text.Contains(Constants.ARR_UP);
            group.Size = new System.Drawing.Size(group.Width, isVisible ? 23 : 90);
            group.Text = group.Text.Substring(0, group.Text.Length - 2) + (isVisible ? Constants.ARR_DOWN : Constants.ARR_UP);
            resize();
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
            // update modell to include id
            //listBox1.Items[listBox1.SelectedIndex] = i_recipe; // causes invalidation to StackOverflow
            groupBox1.Tag = i_recipe;

#if DEV_MODE
            textBox2.Text = Recipe.ToString(i_recipe);
#else
            textBox2.Text = i_recipe.Name + "\r\n" +
                "Dauer: " + i_recipe.Duration + "\r\n" +
                "Schwierigkeit: " + i_recipe.Difficulty + "\r\n" +
                "Anleitung: " + i_recipe.Instructions;

            groupBox2.Controls.Clear();
            System.Drawing.Point loc = new System.Drawing.Point(10, 21);
            foreach (Anecdote dote in i_recipe.Anecdotes)
            {
                Label label = new Label();
                label.AutoSize = true;
                label.Tag = dote;
                label.Text = dote.Title;
                label.Location = loc;
                label.Click += new EventHandler(this.label_anecdoteClick);
                groupBox2.Controls.Add(label);

                loc = new System.Drawing.Point(loc.X, loc.Y + 25);
            }

            groupBox3.Controls.Clear();
            loc = new System.Drawing.Point(10, 21);
            foreach (Sorte sorte in i_recipe.Sortes)
            {
                Label label = new Label();
                label.AutoSize = true;
                label.Tag = sorte;
                label.Text = sorte.Name;
                label.Location = loc;
                label.Click += new EventHandler(this.label_sorteClick);
                groupBox3.Controls.Add(label);

                loc = new System.Drawing.Point(loc.X, loc.Y + 25);
            }
#endif
        }

        private void label_anecdoteClick(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            new Anecdotes((Anecdote)label.Tag).Show();
        }

        private void label_sorteClick(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            new Sortes((Sorte)label.Tag).Show();
        }

        private void resize()
        {
            groupBox1.Height = 260 /*panel Height*/ -
                (groupBox2.Height + 10) -
                (groupBox3.Height + 10);

            groupBox2.Location = new System.Drawing.Point(groupBox2.Location.X,
                groupBox1.Location.Y + groupBox1.Height + 10);
            groupBox3.Location = new System.Drawing.Point(groupBox3.Location.X,
                groupBox2.Location.Y + groupBox2.Height + 10);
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
