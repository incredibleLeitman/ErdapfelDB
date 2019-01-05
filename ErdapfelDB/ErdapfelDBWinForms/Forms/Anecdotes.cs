using ErdapfelDBWinForms.Models;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ErdapfelDBWinForms
{
    public partial class Anecdotes : BasicForm
    {
        public Anecdotes (Anecdote i_dote)
        {
            CursorImage = "..\\..\\resources\\icon\\lupe_small.png";

            InitializeComponent();
            label2.MaximumSize = new Size(groupBox1.Width - 14, groupBox1.Height - 29);

            List<BasicModel> list = DBConnection.GetAllModelsOfType(typeof(Anecdote));
            listBox1.Items.AddRange(list.ToArray());

            //listBox1.SelectedItem = i_dote;
            if (i_dote != null)
            {
                foreach (object item in listBox1.Items)
                {
                    if (item.ToString().Equals(i_dote.Title))
                    {
                        listBox1.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void button_click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1) return;

            //fillEditMask(DBConnection.GetAnecdoteForID(((Anecdote)listBox1.Items[listBox1.SelectedIndex]).Id));
            fillEditMask((Anecdote)DBConnection.GetItemForID(typeof(Anecdote), ((Anecdote)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask (Anecdote i_dote)
        {
            this.label2.Text = Anecdote.ToString(i_dote);
        }
    }
}
