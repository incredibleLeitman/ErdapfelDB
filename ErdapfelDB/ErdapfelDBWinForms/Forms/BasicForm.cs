using ErdapfelDBWinForms.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ErdapfelDBWinForms
{
    public class BasicForm : Form
    {
        private Point m_dragStart;
        private string m_cursor;

        [Browsable(true)]
        [Category("Appearance")]
        public string CursorImage // {get; set;}
        {
            get
            {
                return m_cursor;
            }

            set
            {
                m_cursor = value;
                SetCursor();
            }
        }

        // needed for custom cursor
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern IntPtr LoadCursorFromFile(string filename);

        public void SetCursor()
        {
            // setting default cursor to something more amazing:
            if (/*String.IsNullOrWhiteSpace(CursorImage) == false && */System.IO.File.Exists(CursorImage))
            {
                try
                {
                    // TODO: use ressource file
                    Bitmap bmp = (Bitmap)Bitmap.FromFile(CursorImage);
                    //bmp.MakeTransparent(Color.Black);
                    this.Cursor = new Cursor(bmp.GetHicon());
                }
                catch (Exception e)
                {
                    MessageBox.Show("Exception: " + e.ToString());
                }
            }
        }

        public BasicForm()
        {
            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.BackColor = System.Drawing.Color.BurlyWood;
            this.TransparencyKey = this.BackColor;

            InitializeComponent();
        }

        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            m_dragStart = e.Location;
        }

        private void OnMouseUp(object sender, MouseEventArgs e)
        {
            m_dragStart = new Point(0, 0);
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (m_dragStart.IsEmpty == false)
            {
                this.Location = new Point(
                    this.Location.X - (m_dragStart.X - e.X),
                    this.Location.Y - (m_dragStart.Y - e.Y));
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // BasicForm
            // 
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Name = "BasicForm";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OnMouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.OnMouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.OnMouseUp);
            this.ResumeLayout(false);
        }

        protected void Button_Click(object sender, EventArgs e)
        {
            if (sender.GetType().IsAssignableFrom(typeof(Button)))
            {
                Button button = (Button)sender;
                if (button.Text == "Schließen")
                {
                    this.Close();
                }
                else if (button.Text == "Anbaugebiete")
                {
                    new Areas(null).Show();
                }
                else if (button.Text == "Anekdoten")
                {
                    new Anecdotes(null).Show();
                }
                else if (button.Text == "Geschäfte")
                {
                    new Shops(null).Show();
                }
                else if (button.Text == "Gerichte")
                {
                    new Recipes(null).Show();
                }
                else if (button.Text == "Sorten")
                {
                    new Sortes(null).Show();
                }
                else if (button.Text == "Geschmäcker")
                {
                    new Tastes(null).Show();
                }
            }
            else if (sender.GetType().IsAssignableFrom(typeof(Label)))
            {
                Label label = (Label)sender;
                if (label.Tag.GetType() == typeof(Area))
                {
                    new Areas((Area)label.Tag).Show();
                }
                else if (label.Tag.GetType() == typeof(Anecdote))
                {
                    new Anecdotes((Anecdote)label.Tag).Show();
                }
                else if (label.Tag.GetType() == typeof(Recipe))
                {
                    new Recipes((Recipe)label.Tag).Show();
                }
                else if (label.Tag.GetType() == typeof(Shop))
                {
                    new Shops((Shop)label.Tag).Show();
                }
                else if (label.Tag.GetType() == typeof(Sorte))
                {
                    new Sortes((Sorte)label.Tag).Show();
                }
                else if (label.Tag.GetType() == typeof(Taste))
                {
                    new Tastes((Taste)label.Tag).Show();
                }
            }
        }

        protected void GroupBox_MouseClicked(object sender, MouseEventArgs e)
        {
            GroupBox group = (GroupBox)sender;
            SetVisibility(group, group.Text.Contains(Constants.ARR_UP));
            ResizeGroups();
        }

        protected void AddReferences(GroupBox i_group, List<BasicModel> i_list)
        {
            i_group.Controls.Clear();
            Point loc = new Point(10, 21);
            foreach (BasicModel model in i_list)
            {
                Label label = new Label();
                label.AutoSize = true;
                label.Tag = model;
                label.Text = model.ToString();
                label.Location = loc;
                label.Click += new EventHandler(this.Button_Click);
                i_group.Controls.Add(label);

                loc = new Point(loc.X, loc.Y + 25);
            }
            SetVisibility(i_group, !i_group.Text.Contains(Constants.ARR_UP));
        }
        
        protected void SetVisibility(GroupBox i_group, bool i_isVisible)
        {
            i_group.Size = new Size(i_group.Width, i_isVisible ? 23 : (i_group.Controls.Count * 25 + 23));
            i_group.Text = i_group.Text.Substring(0, i_group.Text.Length - 2) + (i_isVisible ? Constants.ARR_DOWN : Constants.ARR_UP);
        }

        protected virtual void ResizeGroups()
        {
        }

        protected void ResizeGroups(int i_panelHeight, GroupBox i_main, List<GroupBox> i_depending)
        {
            i_main.Height = i_panelHeight - i_depending.Sum(item => item.Height + 10);
            int to = i_main.Location.Y + i_main.Height + 10;
            foreach (GroupBox group in i_depending)
            {
                group.Location = new Point(group.Location.X, to);
                to = group.Location.Y + group.Height + 10;
            }
        }
    }
}
