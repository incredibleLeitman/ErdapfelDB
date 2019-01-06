using ErdapfelDBWinForms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public partial class Shops : BasicForm
    {
        public Shops (Shop i_shop)
        {
            this.CursorImage = "..\\..\\resources\\icon\\basket_small.png";

            InitializeComponent();

            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl == groupBox1 || ctrl.GetType() != typeof(GroupBox)) continue;

                GroupBox group = (GroupBox)ctrl;
                group.Text += Constants.ARR_DOWN;
                group.MouseClick += new MouseEventHandler(base.GroupBox_MouseClicked);
            }

            List<BasicModel> list = DBConnection.GetAllModelsOfType(typeof(Shop));
            listBox1.Items.AddRange(list.ToArray());

            //listBox1.SelectedItem = i_shop;
            if (i_shop != null)
            {
                foreach (object item in listBox1.Items)
                {
                    if (item.ToString().Equals(i_shop.Name))
                    {
                        listBox1.SelectedItem = item;
                        break;
                    }
                }
            }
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

            fillEditMask(DBConnection.GetItemForID<Shop>(((BasicModel)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Shop i_shop)
        {
            groupBox1.Tag = i_shop; // update modell to include id

#if DEV_MODE
            textBox2.Text = Shop.ToString(i_shop);
#else
            textBox2.Text = i_shop.Name + "\r\n" +
                "Verträglichkeit: " + i_shop.Tolerance + "\r\n";
            AddReferences(groupBox2, i_shop.Sortes.Cast<BasicModel>().ToList());
            this.ResizeGroups();
#endif
        }

        protected override void ResizeGroups()
        {
            base.ResizeGroups(panel1.Height - 10, groupBox1, new List<GroupBox> { groupBox2 });
        }
    }
}
