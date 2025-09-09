namespace exercicio04Hudson0809
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //ENTRADA DE DADOS DO USUARIO:
            double altura = double.Parse(textBox3.Text);
            double peso = double.Parse(textBox2.Text);
            double calculo;

            //PROCESSAMENTO DOS DADOS:
            calculo = peso / (altura * altura);

            //SAIDA DE DADOS DO USUARIO:
            textBox4.Text = calculo.ToString("F2");

        }
    }
}
