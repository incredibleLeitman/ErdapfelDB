using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public partial class Shops : BasicForm
    {
        public Shops()
        {
            this.CursorImage = "..\\..\\resources\\icon\\basket_small.png";
            this.SetCursor();

            InitializeComponent();
        }

        private void button_Click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }

        private void button_click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }
    }
}
