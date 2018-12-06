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
        int m_textOffset_h = 0;

        public ErdapfelTextbox()
        {
            this.SetStyle(ControlStyles.UserPaint, true);
            this.BorderStyle = BorderStyle.None;
            this.Multiline = true;
            this.Size = new System.Drawing.Size(75, 23);

            InitializeComponent();

            // set Text offset depending on Font
            m_textOffset_h = (this.Height - 9)/2; // TODO: get Font Height in pixel

            string filepath = System.Environment.CurrentDirectory + "\\..\\..\\resources\\img\\textBoxBg.png";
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
            //this.Invalidate();
        }

        protected override void OnPaint (PaintEventArgs e)
        {
            //base.OnPaint(e);
            if (this.BackgroundImage != null)
            {
                e.Graphics.DrawImage(BackgroundImage, this.ClientRectangle);
                e.Graphics.DrawString(this.Text, this.Font, System.Drawing.Brushes.Black, 2, m_textOffset_h);
            }
        }

        /*const int WM_ERASEBKGND = 0x0014;

        private Image backImage;

        [DisplayName("picture")]
        public Image BackImage
        {
            get { return backImage; }
            set { backImage = value; }
        }

        protected void OnEraseBkgnd(Graphics gs)
        {
            gs.FillRectangle(Brushes.White, 0, 0, this.Width, this.Height); //fill in white color in order to be void painting double image
            if (backImage != null) gs.DrawImage(backImage, 0, 0); //draw background
            gs.Dispose();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_ERASEBKGND) //draw background
            {
                OnEraseBkgnd(Graphics.FromHdc(m.WParam));
                m.Result = (IntPtr)1;
            }
            base.WndProc(ref m);
        }*/

        private void ErdapfelTextbox_TextChanged(object sender, EventArgs e)
        {
            Invalidate();
        }
    }
}
