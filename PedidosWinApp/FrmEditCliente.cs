using PedidosWinApp.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PedidosWinApp
{
    public partial class FrmEditCliente : Form
    {
        private ClienteDto _entity = new();

        public ClienteDto Result => _entity;
        public FrmEditCliente()
        {
            InitializeComponent();

            clienteDtoBindingSource.DataSource = _entity;
            clienteDtoBindingSource.ResetBindings(false);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            clienteDtoBindingSource.EndEdit();

            _entity.TipoCliente = cboTipoCliente.SelectedIndex;

            DialogResult = DialogResult.OK;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
