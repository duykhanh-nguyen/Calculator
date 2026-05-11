using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WF_Do_An.Solve;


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
            pictureHistory.SizeMode = PictureBoxSizeMode.Zoom; 
            pictureHistory.BackColor = Color.Transparent;      
            pictureHistory.Image = Properties.Resources.clockIcon;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private bool justCalculated = false;
        bool isError = false;
        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string value = btn.Text;

            if (value == "AC")
            {
                pheptinh.Text = "";
                ketqua.Text = "0";
                justCalculated = false;
                Solve.History.Clear();
                listHistory.Items.Clear();
                return;
            }
            if (isError)
            {
                ketqua.Text = ""; 
                pheptinh.Text = "";
                isError = false;
            }
            else if (value == "CE")
            {
                pheptinh.Text = "";
                ketqua.Text = "0";
                justCalculated = false;
                return;
            }
            else if (value == "⌫")
            {
                if (!justCalculated)
                    pheptinh.Text = Solve.BackspaceHelper.Backspace(pheptinh.Text);
            }
            else if (value == "=")
            {
                string result = Solve.ResultString(pheptinh.Text);

            
                if (result == "Lỗi" || result == "Error"
                    || result == "Không thể chia 0"
                    || result == "Căn âm")
                {
                    ketqua.Text = result;
                    justCalculated = true;
                    isError = true;
                }
                else
                {
                    ketqua.Text = result;
                    justCalculated = true;
                    UpdateHistory();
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

                if (value == "1/x")
                {
                    if (pheptinh.Text.Length == 0 || justCalculated)
                    {
                        pheptinh.Text += "1/(";
                    }
                    else
                    {
                        pheptinh.Text = "1/(" + pheptinh.Text + ")";
                    }

                    justCalculated = false;
                    return;
                }

                if (value == "^2")
                {
                    if (pheptinh.Text.Length > 0)
                    {
                        pheptinh.Text = "(" + pheptinh.Text + ")^2";
                    }
                    return;
                }
                if (value == "!")
                {
                    if (pheptinh.Text.Length > 0)
                    {
                        pheptinh.Text += "!";
                    }
                    return;
                }

                pheptinh.Text += value;
            }
        }
        private void UpdateHistory()
        {
            listHistory.Items.Clear();

            for (int i = 0; i < Solve.History.Count; i++)
            {
                listHistory.Items.Add(Solve.History[i]);
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            listHistory.Visible = !listHistory.Visible;
        }
        private void listHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listHistory.SelectedItem != null)
            {
                string item = listHistory.SelectedItem.ToString();
                string[] parts = item.Split('=');

                if (parts.Length >= 1)
                {
                    pheptinh.Text = parts[0].Trim();
                    ketqua.Text = "";
                    justCalculated = false;
                }
            }
        }
    }
}

