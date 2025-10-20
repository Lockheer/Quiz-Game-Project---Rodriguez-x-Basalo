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
    public partial class Form3 : Form
    {
        

        public Form3()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Text = null;
        }

        private void btnEnter_Click_1(object sender, EventArgs e)
        {           
            if (String.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Field is Empty", "Try again", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
    
            else 
            {               
                this.Hide();
                Form4 Form4 = new Form4();
                Form2 Form1 = new Form2();
                Form4.ShowDialog();
                Form1.ShowDialog();
            }
        }
    }
}
