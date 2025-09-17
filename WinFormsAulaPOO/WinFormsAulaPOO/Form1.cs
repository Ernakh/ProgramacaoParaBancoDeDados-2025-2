namespace WinFormsAulaPOO
{
    public partial class Form1 : Form
    {
        Carro c = new Carro();

        ContaBancaria cb = new ContaBancaria();

        List<Pessoa> pessoas = new List<Pessoa>();

        public Form1()
        {
            InitializeComponent();

            c.ano = 2020;
            c.modelo = "Fusca";
            c.motor = 2.2;
            c.marca = "VW";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Pessoa p = new Pessoa();
            p.nome = "Fabrício";
            p.idade = 35;
            p.altura = 178;

            MessageBox.Show(p.nome + " foi cadastrado com sucesso!");

            Pessoa p2 = new Pessoa();
            p2.nome = "Maria";
            p2.altura = 174;
            p2.setPeso(60);

            MessageBox.Show(p2.nome + " foi cadastrado com sucesso!");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("O veículo " + c.modelo + " esta " + (c.RetornaStatus() ? "ligado" : "desligado"));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //c.ligado = true;
            c.Ligar();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //c.ligado = false;
            c.Desligar();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            cb.sacar(double.Parse(txbValor.Text));
        }

        private void button6_Click(object sender, EventArgs e)
        {
            cb.depositar(double.Parse(txbValor.Text));
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Saldo atual: " + cb.getSaldo());
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Pessoa p = new Pessoa();
            p.nome = txbNome.Text;

            pessoas.Add(p);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            foreach (Pessoa p in pessoas)
            {
                listBox1.Items.Add(p.nome);
            }
        }
    }
}
