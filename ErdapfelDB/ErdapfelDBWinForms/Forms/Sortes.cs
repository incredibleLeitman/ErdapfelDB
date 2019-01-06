using ErdapfelDBWinForms.Models;
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace ErdapfelDBWinForms
{
    public partial class Sortes : BasicForm
    {
        public Sortes (Sorte i_sorte)
        {
            this.CursorImage = "..\\..\\resources\\icon\\fork_small.png";
            InitializeComponent();

            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl == groupBox1 || ctrl.GetType() != typeof(GroupBox)) continue;

                GroupBox group = (GroupBox)ctrl;
                group.Text += Constants.ARR_DOWN;
                group.MouseClick += new MouseEventHandler(base.GroupBox_MouseClicked);
            }

            List<BasicModel> list = DBConnection.GetAllModelsOfType(typeof(Sorte));
            listBox1.Items.AddRange(list.ToArray());

            //listBox1.SelectedItem = i_sorte;
            if (i_sorte != null)
            {
                foreach (object item in listBox1.Items)
                {
                    if (item.ToString().Equals(i_sorte.Name))
                    {
                        listBox1.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        protected override void OnPaint (PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath wantedshape = new System.Drawing.Drawing2D.GraphicsPath();
            wantedshape.AddEllipse(0, 0, this.Width, this.Height);
            this.Region = new Region(wantedshape);
        }

        private void button_Click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1) return;

            fillEditMask(DBConnection.GetItemForID<Sorte>(((BasicModel)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Sorte i_sorte)
        {
            groupBox1.Tag = i_sorte; // update modell to include id

#if DEV_MODE
            textBox2.Text = Sorte.ToString(i_sorte);
#else
            textBox2.Text = i_sorte.Name + "\r\n" +
                "Attribute: " + i_sorte.Attribute + "\r\n" +
                "Gewicht: " + i_sorte.Weight + "\r\n" +
                "Größe: " + i_sorte.Size;
            AddReferences(groupBox2, i_sorte.Anecdotes.Cast<BasicModel>().ToList());
            AddReferences(groupBox3, i_sorte.Areas.Cast<BasicModel>().ToList());
            AddReferences(groupBox4, i_sorte.Recipes.Cast<BasicModel>().ToList());
            AddReferences(groupBox5, i_sorte.Shops.Cast<BasicModel>().ToList());
            AddReferences(groupBox6, i_sorte.Tastes.Cast<BasicModel>().ToList());
            this.ResizeGroups();
#endif
        }

        protected override void ResizeGroups()
        {
            base.ResizeGroups(panel1.Height - 10, groupBox1, new List<GroupBox> { groupBox2, groupBox3, groupBox4, groupBox5, groupBox6 });
        }
    }
}
