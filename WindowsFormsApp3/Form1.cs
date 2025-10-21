using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        //se declaran las variables dentro de la partial class

        private Timer timer;
        private Random random;
        private bool preparado;
   
        public Form1()
        {
            InitializeComponent();

            // se instancia a timer
            timer = new Timer();
            // se declara el .Interval (30 ms)
            timer.Interval = 30;
            // el método Timer_Tick declara lo que sucede a cada tick
            timer.Tick += Timer_Tick;

            random = new Random();

        }

        // método que define que sucede a cada tick del timer
        public void Timer_Tick(object Sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(
                    random.Next(256),
                    random.Next(256),
                    random.Next(256)
                    );
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "aaaaaaaaaaaaaaaaaaaaaa",
                "<p>texto</p>",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                 );

            if (resultado == DialogResult.Yes)
            {
                MessageBox.Show(
                    "okey...",
                    "a",
                    MessageBoxButtons.OK
                    );
            }
            else 
            {
                timer.Start();
            }
        }
    }
}
