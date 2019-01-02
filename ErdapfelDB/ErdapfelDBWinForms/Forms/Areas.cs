using System;
using System.Collections.Generic;
using ErdapfelDBWinForms.Models;

namespace ErdapfelDBWinForms
{
    public partial class Areas : BasicForm
    {
        public Areas (Area i_area)
        {
            this.CursorImage = "..\\..\\resources\\icon\\pitchfork_small.png";

            InitializeComponent();

            List<BasicModel> list = DBConnection.GetAllModelsOfType(typeof(Area));
            listBox1.Items.AddRange(list.ToArray());

            listBox1.SelectedItem = i_area;
        }

        private void button_Click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1) return;

            fillEditMask((Area)DBConnection.GetItemForID(typeof(Area), ((Area)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Area i_area)
        {
            this.label2.Text = Area.ToString(i_area);
        }
    }
}
