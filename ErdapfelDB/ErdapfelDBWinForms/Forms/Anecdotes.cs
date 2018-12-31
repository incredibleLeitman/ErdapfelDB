using ErdapfelDBWinForms.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public partial class Anecdotes : BasicForm
    {
        public Anecdotes()
        {
            CursorImage = "..\\..\\resources\\icon\\lupe_small.png";

            InitializeComponent();
            label2.MaximumSize = new Size(groupBox1.Width - 14, groupBox1.Height - 29);

            List<BasicModel> list = DBConnection.GetAllModelsOfType(typeof(Anecdote));
            listBox1.Items.AddRange(list.ToArray());
        }

        private void button_click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1) return;

            fillEditMask(DBConnection.GetAnecdoteForID(((Anecdote)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask (Anecdote i_dote)
        {
            this.label2.Text = Anecdote.ToString(i_dote);
        }
    }
}
