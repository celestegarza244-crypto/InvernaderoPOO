using System.Drawing.Text;
using System.Reflection;
using System.Xml.Linq;

namespace InvernaderoPOO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<ModuloInvernadero> listaInvernaderos = new List<ModuloInvernadero>();
        private void ActualizarTabla()
        {
            dgvModulos.Rows.Clear(); // Limpiamos la tabla
            foreach (var m in listaInvernaderos)
            {
                dgvModulos.Rows.Add(m.Nombre, m.Temperatura, m.Humedad, m.Luz, "OK");
            }
        }
        private void RefrescarTabla()
        {
            dgvModulos.Rows.Clear();
            foreach (var modulo in listaInvernaderos)
            {
                dgvModulos.Rows.Add(modulo.Nombre, modulo.Temperatura, modulo.Humedad, modulo.Luz, "OK");
            }
        }
        private void dgvModulos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Si la columna es "Estado" (o la columna 4)
            if (this.dgvModulos.Columns[e.ColumnIndex].Name == "Estado")
            {
                if (e.Value != null && e.Value.ToString() == "ALERTA")
                {
                    e.CellStyle.BackColor = Color.Red;
                    e.CellStyle.ForeColor = Color.White;
                }
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var nuevo = new ModuloInvernadero(
                txtNombre.Text,
                (double)nudTenp.Value,
                (double)nudHum.Value,
                (double)nudLuz.Value
            );
            txtNombre.Clear();             // Borra el texto
            nudTenp.Value = 0;    // Regresa a 0
            nudHum.Value = 0;       // Regresa a 0
            nudLuz.Value = 0;          // Regresa a 0

            

            listaInvernaderos.Add(nuevo);
            ActualizarTabla();
            txtNombre.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvModulos.SelectedRows.Count > 0)
            {
                int index = dgvModulos.SelectedRows[0].Index;
                listaInvernaderos.RemoveAt(index);
                ActualizarTabla();
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una fila primero");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvModulos.Rows.Clear();
            string terminoBusqueda = txtBuscar.Text.ToLower();
            foreach (var modulo in listaInvernaderos)
            {
                if (modulo.Nombre.ToLower().Contains(terminoBusqueda))
                {
                    dgvModulos.Rows.Add(
                        modulo.Nombre,
                        modulo.Temperatura.ToString() + "°C",
                        modulo.Humedad.ToString() + "%",
                        modulo.Luz.ToString() + "%",
                        modulo.Estado
                    );
                }
            }
        }

    }
}

