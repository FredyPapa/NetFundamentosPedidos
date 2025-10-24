using PedidosWinApp.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PedidosWinApp
{
    public partial class FrmListClientes : Form
    {
        public FrmListClientes()
        {
            InitializeComponent();

            this.Load += (x, r) => Cargar();
            this.Shown += (s, e) =>
            {
                clienteDtoBindingSource.DataSource = _lista;
                clienteDtoBindingSource.ResetBindings(false);
            };
        }

        private List<ClienteDto> _lista = new();

        private event Action CargaCompletaEvent = delegate { };  

        private void RecargarGrid()
        {
            Console.WriteLine("Evento ejecutado");
            clienteDtoBindingSource.DataSource = _lista;
            clienteDtoBindingSource.ResetBindings(false);
        }

        private void Cargar()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(Program.BaseURL);

            var request = new HttpRequestMessage(HttpMethod.Get, "api/clientes");

            var response =  httpClient.Send(request);

            if (response.IsSuccessStatusCode)
            {
                try
                {
                    Task.Run(async()=>{
                        var result = await response.Content.ReadFromJsonAsync<RespuestaData<List<ClienteDto>>>();

                        if (result is { Resultado: true, Data: not null })
                        {
                            _lista = result.Data;
                        }
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var frm = new FrmEditCliente();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                //MessageBox.Show(frm.Result.Nombres);
                try
                {
                    Cursor = Cursors.WaitCursor;
                    var httpClient = new HttpClient()
                    {
                        BaseAddress = new Uri(Program.BaseURL)
                    };

                    var request = new HttpRequestMessage(HttpMethod.Post, "api/clientes");
                    request.Content = new StringContent(JsonSerializer.Serialize(frm.Result), Encoding.UTF8, "application/json");

                    var response = httpClient.Send(request);

                    response.EnsureSuccessStatusCode();

                    Cargar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, @"Error");
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                Cargar();
                RecargarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(Program.BaseURL);

            var request = new HttpRequestMessage(HttpMethod.Get, $"api/clientes/filtrar?filtro={txtFiltro.Text}");

            var response = httpClient.Send(request);

            if (response.IsSuccessStatusCode)
            {
                var tarea = Task.Run(async () =>
                {
                    try
                    {
                        var result = await response.Content.ReadFromJsonAsync<RespuestaData<List<ClienteDto>>>();

                        if (result is { Resultado: true, Data: not null })
                        {
                            _lista = result.Data;
                            CargaCompletaEvent();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                });
            }
        }
    }
}
