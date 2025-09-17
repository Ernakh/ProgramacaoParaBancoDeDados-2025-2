namespace WinFormsJogoDaVelha
{
    public partial class Form1 : Form
    {
        private bool vez = false; //false = O, true = X
        private bool temVencedor = false;
        private int jogadas = 0;
        public Form1()
        {
            InitializeComponent();
        }

        public void ClickBotoes(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.Enabled = false;
            btn.Text = vez ? "X" : "O";

            temVencedor = verificaVencedor();
            if (temVencedor)
            {
                MessageBox.Show("O vencedor é o " + (vez ? "X" : "O"));
                btnRecomecar_Click(null, null);
                return;
            }

            vez = !vez;//inverte vez
            lblVez.Text = vez ? "X" : "O";
            jogadas++;
            lblJogadas.Text = jogadas.ToString();

            if(jogadas >= 9 && !temVencedor)
            {
                MessageBox.Show("Deu velha!!!");
                btnRecomecar_Click(null, null);
            }
        }

        private bool verificaVencedor()
        {
            if (button1.Text == button2.Text && button1.Text == button3.Text && button1.Text != "")
            {
                return true;
            }

            if (button4.Text == button5.Text && button4.Text == button6.Text && button4.Text != "")
            {
                return true;
            }

            if (button7.Text == button8.Text && button7.Text == button9.Text && button7.Text != "")
            {
                return true;
            }

            if (button1.Text == button6.Text && button1.Text == button9.Text && button1.Text != "")
            {
                return true;
            }

            if (button2.Text == button5.Text && button2.Text == button8.Text && button2.Text != "")
            {
                return true;
            }

            if (button3.Text == button4.Text && button3.Text == button7.Text && button3.Text != "")
            {
                return true;
            }

            if (button1.Text == button5.Text && button1.Text == button7.Text && button1.Text != "")
            {
                return true;
            }

            if (button3.Text == button5.Text && button3.Text == button9.Text && button3.Text != "")
            {
                return true;
            }

            return false;
        }

        private void btnRecomecar_Click(object sender, EventArgs e)
        {
            vez = false;
            lblVez.Text = "O";

            jogadas = 0;
            lblJogadas.Text = "0";
            temVencedor = false;

            button1.Text = "";
            button2.Text = "";
            button3.Text = "";
            button4.Text = "";
            button5.Text = "";
            button6.Text = "";
            button7.Text = "";
            button8.Text = "";
            button9.Text = "";

            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button9.Enabled = true;
        }
    }
}
