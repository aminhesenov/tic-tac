namespace tic_tac
{
    public partial class Form1 : Form
    {
        bool xNovbesi = true;
        int gedis = 0;
        public Form1()
        {
            InitializeComponent();


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label2.Text = "X";
        }
        private void Button_Click(object sender, EventArgs e)
        {

        }
        int kontrol = 0;
        void Klik(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (b.Text != "")
            {
                return;
            }

            b.Text = xNovbesi ? "X" : "O";
            gedis++;

            if (xNovbesi == true)
            {
                xNovbesi = false;
                label2.Text = "O";
            }
            else
            {
                xNovbesi = true;
                label2.Text = "X";
            }
            if (Qalib())
            {
                
                MessageBox.Show((!xNovbesi ? "X" : "O") + " qalib");
                if (!xNovbesi)
                {
                    label2.Text = "X";
                }
                else
                {
                    label2.Text = "O";
                }
                Reset();
                return;
            }
            else if (gedis == 9)
            {
                MessageBox.Show("Heç-heçə");
                Reset();
                return;
            }
        }

        void Reset()
        {
            foreach (Control c in Controls)
            {
                if (c is Button b && b != button10)
                {
                   
                    c.BackColor = Color.White;
                    b.Text = "";
                }
            }
            if(xNovbesi == true){
                xNovbesi = false;
            }
            else
            {
                xNovbesi = true;
            }
                gedis = 0;
        }
        bool Yoxla(Button a, Button b, Button c)
        {
            if(a.Text != "" && a.Text == b.Text && b.Text == c.Text)
            {
               
                    a.BackColor = Color.Cyan;
                    b.BackColor = Color.Cyan;
                    c.BackColor = Color.Cyan;
                
                return true;
            }
            else
            {
                return false;
            }
        }

        bool Qalib()
        {
            return Yoxla(button1, button2, button3) ||
                   Yoxla(button4, button5, button6) ||
                   Yoxla(button7, button8, button9) ||
                   Yoxla(button1, button6, button9) ||
                   Yoxla(button2, button5, button8) ||
                   Yoxla(button3, button4, button7) ||
                   Yoxla(button1, button5, button7) ||
                   Yoxla(button3, button5, button9);
        }
        private void button10_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Klik(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Klik(sender, e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Klik(sender, e);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Klik(sender, e);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Klik(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Klik(sender, e);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Klik(sender, e);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Klik(sender, e);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Klik(sender, e);
        }
    }
}
