namespace lol
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

            private void button1_Click(object sender, EventArgs e)
        {
            double numero;

            if (double.TryParse(textBox1.Text, out numero))
            {
                MessageBox.Show(" Felicationes @@@ ");
            }
            else
            {
                MessageBox.Show(" Mal Ahí: Bro, hablamos de numeros... ");
            }
        }

    }
}
