using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dz_12
{
    public partial class Form1 : Form
    {
        private int score = 0;
        private int OneClic = 1;
        private int AutoClic = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (score >= 100)
            {
                score -= 100;
                AutoClic++;
                label1.Text = "Очки: " + score;
                timer1.Start();
            }
            else
            {
                MessageBox.Show("Нужно 100 очков!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            score += OneClic;
            label1.Text = "Очки: " + score;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (score >= 50)
            {
                score -= 50;
                OneClic++;
                label1.Text = "Очки: " + score;
                button_1.Text = "Клик (+ " + OneClic + ")";
            }
            else
            {
                MessageBox.Show("Нужно 50 очков!");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            score += AutoClic;
            label1.Text = "Очки: " + score;
        }
    }
}
