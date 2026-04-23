using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace WF_Do_An
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (Control c in tableLayoutPanel1.Controls)
            {
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    RoundButton(btn, 20); 
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void RoundButton(Button btn, int radius = 20)
        {
            GraphicsPath path = new GraphicsPath();
            Rectangle rect = new Rectangle(0, 0, btn.Width, btn.Height);

            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();

            btn.Region = new Region(path);
        }
        private bool justCalculated = false;
        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string value = btn.Text;

            if (value == "C")
            {
                pheptinh.Text = "";
                ketqua.Text = "";
                justCalculated = false;
            }
            else if (value == "⌫")
            {
                if (!justCalculated && pheptinh.Text.Length > 0)
                    pheptinh.Text = pheptinh.Text.Substring(0, pheptinh.Text.Length - 1);
            }
            else if (value == "=")
            {
                try
                {
                    double result = Solve.Result(pheptinh.Text);
                    ketqua.Text = result.ToString();
                    justCalculated = true; 
                }
                catch
                {
                    ketqua.Text = "Error";
                }
            }
            else
            {
                
                if (justCalculated)
                {
                    pheptinh.Text = ketqua.Text;
                    justCalculated = false;
                }

              
                if (value == "×") value = "*";
                else if (value == "÷") value = "/";
                else if (value == "−") value = "-";

                pheptinh.Text += value;
            }
        }
    }
}
