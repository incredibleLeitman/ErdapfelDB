using ErdapfelDBWinForms.Models;
using System;
using System.Collections.Generic;

namespace ErdapfelDBWinForms
{
    public partial class Shops : BasicForm
    {
        public Shops (Shop i_shop)
        {
            this.CursorImage = "..\\..\\resources\\icon\\basket_small.png";

            InitializeComponent();

            List<BasicModel> list = DBConnection.GetAllModelsOfType(typeof(Shop));
            listBox1.Items.AddRange(list.ToArray());

            listBox1.SelectedItem = i_shop;
        }

        private void button_Click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }

        private void button_click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1) return;

            fillEditMask((Shop)DBConnection.GetItemForID(typeof(Shop), ((Shop)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Shop i_shop)
        {
            this.label2.Text = Shop.ToString(i_shop);
        }
    }
}
