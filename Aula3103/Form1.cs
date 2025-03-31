namespace Aula3103
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {

            if (txtUsuario.Text == "fiap" && txtSenha.Text == "123456")
            {
                TelaMenu telaMenu = new TelaMenu();
                telaMenu.Show();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos!");
            }

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = "";
            txtSenha.Text = "";
        }
    }
}
