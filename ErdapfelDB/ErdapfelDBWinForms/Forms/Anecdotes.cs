using ErdapfelDBWinForms.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public partial class Anecdotes : BasicForm
    {
        public Anecdotes (Anecdote i_dote)
        {
            CursorImage = "..\\..\\resources\\icon\\lupe_small.png";

            InitializeComponent();

            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl == groupBox1 || ctrl.GetType() != typeof(GroupBox)) continue;

                GroupBox group = (GroupBox)ctrl;
                group.Text += Constants.ARR_DOWN;
                group.MouseClick += new MouseEventHandler(base.GroupBox_MouseClicked);
            }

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

            fillEditMask(DBConnection.GetItemForID<Anecdote>(((BasicModel)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Anecdote i_dote)
        {
            groupBox1.Tag = i_dote; // update modell to include id

#if DEV_MODE
            textBox2.Text = Anecdote.ToString(i_shop);
#else
            textBox2.Text = i_dote.Title + "\r\n" +
                "Lore: " + i_dote.Lore + "\r\n" +
                "Autor: " + i_dote.Author + "\r\n" +
                "Herkunft: " + i_dote.Origin;
            AddReferences(groupBox2, i_dote.Sortes.Cast<BasicModel>().ToList());
            this.ResizeGroups();
#endif
        }

        protected override void ResizeGroups()
        {
            base.ResizeGroups(panel1.Height - 10, groupBox1, new List<GroupBox> { groupBox2 });
        }
    }
}
