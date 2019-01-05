using ErdapfelDBWinForms.Models;
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;

namespace ErdapfelDBWinForms
{
    public partial class Sortes : BasicForm
    {
        public Sortes (Sorte i_sorte)
        {
            this.CursorImage = "..\\..\\resources\\icon\\fork_small.png";
            InitializeComponent();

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

            //fillEditMask(DBConnection.GetSorteForID(((Sorte)listBox1.Items[listBox1.SelectedIndex]).Id));
            fillEditMask((Sorte)DBConnection.GetItemForID(typeof(Sorte), ((Sorte)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Sorte i_sorte)
        {
            this.label2.Text = Sorte.ToString(i_sorte);
        }
    }
}
