using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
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

            //listBox1.SelectedItem = i_area;
            if (i_area != null)
            {
                foreach (object item in listBox1.Items)
                {
                    if (item.ToString().Equals(i_area.Region))
                    {
                        listBox1.SelectedItem = item;
                        break;
                    }
                }
            }

            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl == groupBox1 || ctrl.GetType() != typeof(GroupBox)) continue;

                GroupBox group = (GroupBox)ctrl;
                group.Text += Constants.ARR_DOWN;
                group.MouseClick += new MouseEventHandler(base.GroupBox_MouseClicked);
            }
        }

        private void button_Click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1) return;

            fillEditMask(DBConnection.GetItemForID<Area>(((BasicModel)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Area i_area)
        {
            groupBox1.Tag = i_area; // update modell to include id

#if DEV_MODE
            textBox2.Text = Area.ToString(i_area);
#else
            textBox2.Text = i_area.Region + "\r\n" +
                "Land: " + i_area.Country + "\r\n" +
                "Zugehörigkeit: " + i_area.Affinity;
            AddReferences(groupBox2, i_area.Sortes.Cast<BasicModel>().ToList());
            this.ResizeGroups();
#endif
        }

        protected override void ResizeGroups()
        {
            base.ResizeGroups(panel1.Height - 10, groupBox1, new List<GroupBox> { groupBox2 });
        }
    }
}
