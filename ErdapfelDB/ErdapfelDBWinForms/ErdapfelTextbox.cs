using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public partial class ErdapfelTextbox : TextBox
    {
        public ErdapfelTextbox()
        {
            InitializeComponent();
            this.BackgroundImage = Image.FromFile("resources\\img\\textBoxBg.png");
        }

        //public Image BackgroundImage;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (this.BackgroundImage != null)
            {
                e.Graphics.DrawImage(BackgroundImage, this.ClientRectangle);
            }
        }
    }
}
