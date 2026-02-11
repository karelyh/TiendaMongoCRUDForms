using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TiendaMongoCRUD.Models;
using TiendaMongoCRUD.Repositories;

namespace TiendaMongoCRUD
{
    public partial class Form1 : Form
    {
        ProductoRepository _repo = new ProductoRepository();
        int? _idSeleccionado = null; // Usamos int nuleable para el seguimiento

        public Form1()
        {
            InitializeComponent();
            RefrescarGrid();
            txtId.MaxLength = 5;
        }
        private void RefrescarGrid()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = _repo.LeerTodo();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
        // VALIDACIÓN 1: Solo números en el campo ID
        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // VALIDACIÓN 2: Solo números y un punto decimal en el campo Precio
        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
            // Solo permite un punto decimal
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que los campos no estén vacíos
                if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El ID y el Nombre son obligatorios.");
                    return;
                }

                int idManual = int.Parse(txtId.Text);

                // VALIDACIÓN 3: Verificar duplicados
                if (_repo.ExisteId(idManual))
                {
                    MessageBox.Show("Error: El ID " + idManual + " ya existe. Usa uno distinto.");
                    return;
                }

                var p = new Producto
                {
                    Id = idManual,
                    Nombre = txtNombre.Text,
                    Precio = double.Parse(txtPrecio.Text),
                    Categoria = cmbCategoria.Text,
                    Stock = (int)numStock.Value,
                    Proveedor = txtProveedor.Text,
                    Disponible = chkDisponible.Checked
                };

                _repo.Crear(p);
                MessageBox.Show("Producto guardado exitosamente.");
                LimpiarPantalla();
                RefrescarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Selecciona un producto de la tabla para editar.");
                return;
            }

            var p = new Producto
            {
                Id = (int)_idSeleccionado, // El ID no se cambia en una actualización
                Nombre = txtNombre.Text,
                Precio = double.Parse(txtPrecio.Text),
                Categoria = cmbCategoria.Text,
                Stock = (int)numStock.Value,
                Proveedor = txtProveedor.Text,
                Disponible = chkDisponible.Checked
            };

            _repo.Actualizar((int)_idSeleccionado, p);
            MessageBox.Show("Producto actualizado.");
            RefrescarGrid();
            LimpiarPantalla();
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarPantalla();

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProductos.CurrentRow != null)
            {
                _idSeleccionado = Convert.ToInt32(dgvProductos.CurrentRow.Cells["Id"].Value);
                txtId.Text = _idSeleccionado.ToString();
                txtId.Enabled = false; // Bloqueamos el ID al editar para evitar inconsistencias
                
                txtNombre.Text = dgvProductos.CurrentRow.Cells["Nombre"].Value.ToString();
                txtPrecio.Text = dgvProductos.CurrentRow.Cells["Precio"].Value.ToString();
                cmbCategoria.Text = dgvProductos.CurrentRow.Cells["Categoria"].Value.ToString();
                numStock.Value = Convert.ToInt32(dgvProductos.CurrentRow.Cells["Stock"].Value);
                txtProveedor.Text = dgvProductos.CurrentRow.Cells["Proveedor"].Value.ToString();
                chkDisponible.Checked = dgvProductos.CurrentRow.Cells["Disponible"].Value != null && (bool)dgvProductos.CurrentRow.Cells["Disponible"].Value;
            }
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado != null)
            {
                _repo.Eliminar((int)_idSeleccionado);
                RefrescarGrid();
                LimpiarPantalla();
                MessageBox.Show("Producto eliminado.");
            }
        }
        private void LimpiarPantalla()
        {
            _idSeleccionado = null;
            txtId.Clear();
            txtId.Enabled = true; // Volver a habilitar para nuevos registros
            txtNombre.Clear();
            txtPrecio.Clear();
            txtProveedor.Clear();
            cmbCategoria.SelectedIndex = -1;
            numStock.Value = 0;
            chkDisponible.Checked = false;
        }
    }
}
