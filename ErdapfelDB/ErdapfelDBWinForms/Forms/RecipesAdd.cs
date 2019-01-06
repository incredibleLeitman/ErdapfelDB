using ErdapfelDBWinForms.Models;
using System;
using System.Windows.Forms;

namespace ErdapfelDBWinForms.Forms
{
    public partial class RecipesAdd : Form
    {
        public Recipe Recipe { get; set; }

        public RecipesAdd (Recipe i_recipe)
        {
            InitializeComponent();

            Recipe = i_recipe;
            string text = (i_recipe == null) ? "Hinzufügen" : "Bearbeiten";
            Text = Text.Replace("%type", text);
            button1.Text = button1.Text.Replace("%type", text);

            button3.Text += "\U00002BC4";
            button4.Text += "\U00002BC7";

            if (i_recipe != null)
            {
                textBox1.Text = i_recipe.Name;
                numericUpDown1.Value = i_recipe.Duration;
                numericUpDown2.Value = i_recipe.Difficulty;
                textBox2.Text = i_recipe.Instructions;
            }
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
                    Instructions = textBox2.Text
                };
            }
            Close();
        }
    }
}
