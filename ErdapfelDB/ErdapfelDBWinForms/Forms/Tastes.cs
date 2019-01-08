using ErdapfelDBWinForms.Models;
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace ErdapfelDBWinForms
{
    public partial class Tastes : BasicForm
    {
        public Tastes (Taste i_taste)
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

            FillList(DBConnection.GetAllModelsOfType(typeof(Taste)));

            //listBox1.SelectedItem = i_taste;
            if (i_taste != null)
            {
                foreach (object item in listBox1.Items)
                {
                    if (item.ToString().Equals(i_taste.Name))
                    {
                        listBox1.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void FillList (List<BasicModel> i_list)
        {
            listBox1.Items.Clear();
            listBox1.Items.AddRange(i_list.ToArray());
        }

        private void button_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (button == button10) // search
            {
                if (String.IsNullOrEmpty(textBox1.Text) == false)
                {
                    FillList(DBConnection.SearchForTaste(textBox1.Text));
                    button11.Visible = true;
                }
            }
            else if (button == button11) // delete search
            {
                FillList(DBConnection.GetAllModelsOfType(typeof(Taste)));
                button11.Visible = false;
            }
            else
            {
                Button_Click(sender, e);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1) return;

            fillEditMask(DBConnection.GetItemForID<Taste>(((BasicModel)listBox1.Items[listBox1.SelectedIndex]).Id));
        }

        private void fillEditMask(Taste i_taste)
        {
            groupBox1.Tag = i_taste; // update modell to include id

#if DEV_MODE
            textBox2.Text = Taste.ToString(i_area);
#else
            textBox2.Text = i_taste.Name + "\r\n";
            AddReferences(groupBox2, i_taste.Sortes.Cast<BasicModel>().ToList());
            this.ResizeGroups();
#endif
        }

        protected override void ResizeGroups()
        {
            base.ResizeGroups(panel1.Height - 10, groupBox1, new List<GroupBox> { groupBox2 });
        }
    }
}
