using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace Proyectoprogra1
{
    public partial class Form1 : Form
    {
        private readonly string connectionString = "Data Source=ventas.db";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CrearBaseDeDatos();
            ConfigurarGrid();
            CargarVentas();
            MostrarResumen();
        }

        private void CrearBaseDeDatos()
        {
            using (SqliteConnection conexion = new SqliteConnection(connectionString))
            {
                conexion.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Ventas (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Vendedor TEXT NOT NULL,
                        Monto REAL NOT NULL,
                        Comision REAL NOT NULL
                    );";

                using (SqliteCommand comando = new SqliteCommand(sql, conexion))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }

        private void ConfigurarGrid()
        {
            dgvVentas.ReadOnly = true;
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.MultiSelect = false;
        }

        private double CalcularComision(double monto)
        {
            if (monto <= 5000)
                return monto * 0.05; // 5%

            if (monto <= 10000)
                return monto * 0.08; // 8%

            return monto * 0.10; // 10%
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                string vendedor = txtVendedor.Text.Trim();
                string textoMonto = txtMonto.Text.Trim().Replace(",", ".");

                if (string.IsNullOrWhiteSpace(vendedor))
                {
                    MessageBox.Show("Ingrese el nombre del vendedor.");
                    txtVendedor.Focus();
                    return;
                }

                if (!double.TryParse(textoMonto, NumberStyles.Any, CultureInfo.InvariantCulture, out double monto))
                {
                    MessageBox.Show("Ingrese un monto válido.");
                    txtMonto.Focus();
                    return;
                }

                if (monto < 0)
                {
                    MessageBox.Show("El monto no puede ser negativo.");
                    txtMonto.Focus();
                    return;
                }

                double comision = CalcularComision(monto);

                using (SqliteConnection conexion = new SqliteConnection(connectionString))
                {
                    conexion.Open();

                    string sql = "INSERT INTO Ventas (Vendedor, Monto, Comision) VALUES (@vendedor, @monto, @comision)";

                    using (SqliteCommand comando = new SqliteCommand(sql, conexion))
                    {
                        comando.Parameters.AddWithValue("@vendedor", vendedor);
                        comando.Parameters.AddWithValue("@monto", monto);
                        comando.Parameters.AddWithValue("@comision", comision);
                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Venta registrada correctamente.");

                LimpiarCampos();
                CargarVentas();
                MostrarResumen();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message);
            }
        }

        private void CargarVentas()
        {
            try
            {
                using (SqliteConnection conexion = new SqliteConnection(connectionString))
                {
                    conexion.Open();

                    string sql = "SELECT Id, Vendedor, Monto, Comision FROM Ventas ORDER BY Id DESC";

                    using (SqliteCommand comando = new SqliteCommand(sql, conexion))
                    using (SqliteDataReader reader = comando.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dgvVentas.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar ventas: " + ex.Message);
            }
        }

        private void MostrarResumen()
        {
            try
            {
                int cantidadRegistros = 0;
                double totalVentas = 0;
                double totalComisiones = 0;
                string mejorVendedor = "Sin datos";
                double mejorMonto = 0;

                using (SqliteConnection conexion = new SqliteConnection(connectionString))
                {
                    conexion.Open();

                    string sqlResumen = @"
                        SELECT 
                            COUNT(*) AS Cantidad,
                            IFNULL(SUM(Monto), 0) AS TotalVentas,
                            IFNULL(SUM(Comision), 0) AS TotalComisiones
                        FROM Ventas";

                    using (SqliteCommand comandoResumen = new SqliteCommand(sqlResumen, conexion))
                    using (SqliteDataReader reader = comandoResumen.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            cantidadRegistros = Convert.ToInt32(reader["Cantidad"]);
                            totalVentas = Convert.ToDouble(reader["TotalVentas"]);
                            totalComisiones = Convert.ToDouble(reader["TotalComisiones"]);
                        }
                    }

                    string sqlMejor = @"
                        SELECT Vendedor, SUM(Monto) AS TotalVendido
                        FROM Ventas
                        GROUP BY Vendedor
                        ORDER BY TotalVendido DESC
                        LIMIT 1";

                    using (SqliteCommand comandoMejor = new SqliteCommand(sqlMejor, conexion))
                    using (SqliteDataReader readerMejor = comandoMejor.ExecuteReader())
                    {
                        if (readerMejor.Read())
                        {
                            mejorVendedor = readerMejor["Vendedor"].ToString();
                            mejorMonto = Convert.ToDouble(readerMejor["TotalVendido"]);
                        }
                    }
                }

                txtResumen.Text =
                    "Cantidad de registros: " + cantidadRegistros + Environment.NewLine +
                    "Total vendido: Q " + totalVentas.ToString("N2") + Environment.NewLine +
                    "Total comisiones: Q " + totalComisiones.ToString("N2") + Environment.NewLine +
                    "Mejor vendedor: " + mejorVendedor + Environment.NewLine +
                    "Monto del mejor vendedor: Q " + mejorMonto.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar resumen: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtVendedor.Clear();
            txtMonto.Clear();
            lblComision.Text = "Q 0.00";
            txtVendedor.Focus();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            CargarVentas();
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            MostrarResumen();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void txtMonto_TextChanged(object sender, EventArgs e)
        {
            string textoMonto = txtMonto.Text.Trim().Replace(",", ".");

            if (double.TryParse(textoMonto, NumberStyles.Any, CultureInfo.InvariantCulture, out double monto) && monto >= 0)
            {
                double comision = CalcularComision(monto);
                lblComision.Text = "Q " + comision.ToString("N2");
            }
            else
            {
                lblComision.Text = "Q 0.00";
            }
        }

        private void grpDatos_Enter(object sender, EventArgs e)
        {

        }

        private void txtVendedor_TextChanged(object sender, EventArgs e)
        {

        }
    }
}