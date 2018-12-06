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
    public partial class ErdapfelButton : Button
    {
        public ErdapfelButton()
        {
            this.FlatStyle = FlatStyle.Flat;

            InitializeComponent();

            string filepath = System.Environment.CurrentDirectory + "\\..\\..\\resources\\img\\ButtonBg.png";
            //string filepath = System.Environment.CurrentDirectory + "resources\\img\\textBoxBg.png";
            if (System.IO.File.Exists(filepath) == false)
            {
                // TODO: log
                //MessageBox.Show("Invalid filepath: " + filepath);
                //Application.Exit();
            }
            else
            {
                this.BackgroundImage = Image.FromFile(filepath);
            }
            this.Invalidate();
        }

        protected override void OnPaint (PaintEventArgs e)
        {
            base.OnPaint(e);
            /*if (this.BackgroundImage != null)
            {
                e.Graphics.DrawImage(BackgroundImage, this.ClientRectangle);
                //e.Graphics.DrawString(this.Text, this.Font, System.Drawing.Brushes.Black, 2, m_textOffset_h);
            }*/
        }
    }
}
