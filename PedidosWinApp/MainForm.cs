namespace PedidosWinApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void btnClientes_Click(object sender, EventArgs e)
        {
            using(var frm = new FrmListClientes())
            {
                frm.ShowDialog();
            }
        }
    }
}
