using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz_Game_Project
{
    public partial class Form4 : Form
    {
        int seconds = 0;

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            seconds = 5;
            countdownTimer1.Start();
        }

        private void countdownTimer1_Tick(object sender, EventArgs e)
        {
            lblScreenTimer1.Text = seconds--.ToString();
            if (seconds < 0)
            {
                countdownTimer1.Stop();
                this.Hide();              
                Form1 Form1 = new Form1();            
                Form1.ShowDialog();

            }
        }

    }
}
