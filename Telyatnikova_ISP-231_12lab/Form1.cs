using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Telyatnikova_ISP_231_12lab
{
    public partial class Form1 : Form
    {
        private int clicks = 0;
        private int time = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void resetBTN_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            clicks = 0;
            time = 0;
            clickLBL.Text = "Нажатий: 0";
            timeLBL.Text = "Время: 0";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time += 1;
            timeLBL.Text = $"Время: {time}";
        }

        private void clickBTN_Click(object sender, EventArgs e)
        {
            timer1.Start();
            clicks++;
            clickLBL.Text = $"Нажатий: {clicks}";
        }
    }
}
