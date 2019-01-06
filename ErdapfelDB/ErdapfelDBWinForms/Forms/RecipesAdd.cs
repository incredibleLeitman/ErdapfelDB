using ErdapfelDBWinForms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ErdapfelDBWinForms.Forms
{
    public partial class RecipesAdd : Form
    {
        public Recipe Recipe { get; set; }

        public RecipesAdd(Recipe i_recipe)
        {
            InitializeComponent();

            Recipe = i_recipe;
            string text = (i_recipe == null) ? "Hinzufügen" : "Bearbeiten";
            Text = Text.Replace("%type", text);
            button1.Text = button1.Text.Replace("%type", text);

            button3.Text = Constants.ARR_RIGHT;
            button4.Text = Constants.ARR_LEFT;

            button5.Text = Constants.ARR_RIGHT;
            button6.Text = Constants.ARR_LEFT;

            List<Anecdote> doteAvail = DBConnection.GetAllModelsOfType<Anecdote>();
            List<Anecdote> doteUsed = new List<Anecdote>();

            List<Sorte> sorteAvail = DBConnection.GetAllModelsOfType<Sorte>();
            List<Sorte> sorteUsed = new List<Sorte>();

            if (i_recipe != null)
            {
                textBox1.Text = i_recipe.Name;
                numericUpDown1.Value = i_recipe.Duration;
                numericUpDown2.Value = i_recipe.Difficulty;
                textBox2.Text = i_recipe.Instructions;

                // TODO: check for RemoveAll -> Predicate?
                foreach (Anecdote dote in i_recipe.Anecdotes)
                {
                    Anecdote last = null;
                    foreach (Anecdote avail in doteAvail)
                    {
                        if (dote.Id == avail.Id)
                        {
                            last = avail;
                            break;
                        }
                    }

                    if (last != null)
                    {
                        doteUsed.Add(last);
                        doteAvail.Remove(last);
                    }
                }

                foreach (Sorte sorte in i_recipe.Sortes)
                {
                    Sorte last = null;
                    foreach (Sorte avail in sorteAvail)
                    {
                        if (sorte.Id == avail.Id)
                        {
                            last = avail;
                            break;
                        }
                    }

                    if (last != null)
                    {
                        sorteUsed.Add(last);
                        sorteAvail.Remove(last);
                    }
                }
            }

            listBox1.Items.AddRange(doteAvail.ToArray());
            listBox2.Items.AddRange(doteUsed.ToArray());

            listBox3.Items.AddRange(sorteAvail.ToArray());
            listBox4.Items.AddRange(sorteUsed.ToArray());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (button.DialogResult == DialogResult.OK)
            {
                Recipe = new Recipe()
                {
                    Id = (Recipe != null) ? Recipe.Id : 0,
                    Name = textBox1.Text,
                    Duration = (int)numericUpDown1.Value,
                    Difficulty = (int)numericUpDown2.Value,
                    Instructions = textBox2.Text,
                    Anecdotes = listBox2.Items.Cast<Anecdote>().ToList(),
                    Sortes = listBox4.Items.Cast<Sorte>().ToList()
                };
            }
            Close();
        }

        private void button_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            ListBox listFrom = null;
            ListBox listTo = null;
            if (button == button3)
            {
                listFrom = listBox1;
                listTo = listBox2;
            }
            else if (button == button4)
            {
                listFrom = listBox2;
                listTo = listBox1;
            }
            else if (button == button5)
            {
                listFrom = listBox3;
                listTo = listBox4;
            }
            else if (button == button6)
            {
                listFrom = listBox4;
                listTo = listBox3;
            }

            MoveSelectedItem(listFrom, listTo);
        }

        private void MoveSelectedItem(ListBox i_listFrom, ListBox i_listTo)
        {
            object item = i_listFrom.Items[i_listFrom.SelectedIndex];
            i_listTo.Items.Add(item);
            i_listFrom.Items.Remove(item);
        }

        private void listBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListBox listBox = (ListBox)sender;
            Button button = null;
            if (listBox == listBox1)
            {
                button = button3;
            }
            else if (listBox == listBox2)
            {
                button = button4;
            }
            else if (listBox == listBox3)
            {
                button = button5;
            }
            else if (listBox == listBox4)
            {
                button = button6;
            }

            //button.Enabled = (listBox.Items[listBox.SelectedIndex] != null);
            button.Enabled = (listBox.SelectedIndex > -1);
        }
    }
}
