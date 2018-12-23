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
            this.CursorImage = "..\\..\\resources\\icon\\lupe_small.png";
            this.SetCursor();

            InitializeComponent();
        }

        private void button_click(object sender, EventArgs e)
        {
            base.Button_Click(sender, e);
        }
    }
}
