using SampleProgramDelegate.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SampleProgramDelegate
{
    public partial class Form1 : Form
    {
        GetAnswer delegateAddition;
        DisplayOutput<string> displayOutput;
        private int num1, num2;
        private string message;

        public Form1()
        {
            InitializeComponent();
            delegateAddition = new GetAnswer(Formula.getSum);
            displayOutput = new DisplayOutput<string>(GenericDelegates.getMessage);
        }

        private void btn_Display_Click(object sender, EventArgs e)
        {
            message = txtBoxMsg.Text;
            MessageBox.Show(displayOutput(message), "Putanginaka!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtBoxMsg.Clear();
        }

        private void btn_Compute_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty($"{txtNum1.Text}") && string.IsNullOrEmpty($"{txtNum2.Text}"))
            {
                MessageBox.Show("Empty" , "Tanga ka ba!!!" , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            num1 = Int32.Parse(txtNum1.Text);
            num2 = Int32.Parse(txtNum2.Text);
            MessageBox.Show($"{delegateAddition(num1, num2)}", "Tangina mo eto sagot!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
