using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
        {
                Robot.robot[] robots = new Robot.robot[3];
                for (int i = 0; i < 3; i++) robots[i] = new Robot.robot();

                robots[0].kollife = Convert.ToInt32(textBox1.Text);
                robots[1].kollife = Convert.ToInt32(textBox2.Text);
                robots[2].kollife = Convert.ToInt32(textBox3.Text);

                int startLife1 = robots[0].kollife;

                label1.Text = "Р1 до: " + robots[0].kollife;
                label2.Text = "Р2 до: " + robots[1].kollife;
                label3.Text = "Р3 до: " + robots[2].kollife;

                robots[0].Min(startLife1);
                robots[0].ApplyLogic(startLife1, new Robot.robot[] { robots[1], robots[2] });

                label7.Text = "Р1 после: " + robots[0].getlife();
                label8.Text = "Р2 после: " + robots[1].getlife();
                label9.Text = "Р3 после: " + robots[2].getlife();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
}
namespace Robot
{
    public class robot
    {
        public int kollife;

        public int getlife()
        {
            return kollife;
        }

        public void Min(int a)
        {
            this.kollife = a / 2;
        }

        public void ApplyLogic(int startValue, robot[] others)
        {
            if (startValue <= 0) return;

            double diff = startValue - this.kollife;
            double percent = (diff / (double)startValue) * 100;

            if (percent >= 50)
            {
                foreach (var r in others) r.kollife += 30;
            }
            else if (percent >= 30)
            {
                foreach (var r in others) r.kollife += 20;
            }
        }
    }
}