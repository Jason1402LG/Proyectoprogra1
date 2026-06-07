
namespace Proyectoprogra1
{
    partial class Form1
    {
        /// <summary>
        ///  Variable necesaria del diseñador.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados deben desecharse; en caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        ///  Método requerido para admitir el Diseñador.
        /// </summary>
        private void InitializeComponent()
        {
            btnRegistrar = new Button();
            lblVendedor = new Label();
            txtMonto = new TextBox();
            grpDatos = new GroupBox();
            lblComision = new Label();
            lblComisionTitulo = new Label();
            txtVendedor = new TextBox();
            lblMonto = new Label();
            btnLimpiar = new Button();
            btnResumen = new Button();
            btnMostrar = new Button();
            dgvVentas = new DataGridView();
            grpResumen = new GroupBox();
            txtResumen = new TextBox();
            lblBaseDatos = new Label();
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            grpResumen.SuspendLayout();
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(16, 153);
            btnRegistrar.Margin = new Padding(3, 2, 3, 2);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(82, 35);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // lblVendedor
            // 
            lblVendedor.AutoSize = true;
            lblVendedor.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblVendedor.Location = new Point(33, 35);
            lblVendedor.Name = "lblVendedor";
            lblVendedor.Size = new Size(127, 15);
            lblVendedor.TabIndex = 1;
            lblVendedor.Text = "Nombre del vendedor";
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(175, 61);
            txtMonto.Margin = new Padding(3, 2, 3, 2);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(233, 26);
            txtMonto.TabIndex = 2;
            txtMonto.TextChanged += txtMonto_TextChanged;
            // 
            // grpDatos
            // 
            grpDatos.BackColor = SystemColors.Info;
            grpDatos.Controls.Add(lblComision);
            grpDatos.Controls.Add(lblComisionTitulo);
            grpDatos.Controls.Add(txtVendedor);
            grpDatos.Controls.Add(lblMonto);
            grpDatos.Controls.Add(btnLimpiar);
            grpDatos.Controls.Add(btnResumen);
            grpDatos.Controls.Add(btnMostrar);
            grpDatos.Controls.Add(txtMonto);
            grpDatos.Controls.Add(lblVendedor);
            grpDatos.Controls.Add(btnRegistrar);
            grpDatos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDatos.ForeColor = SystemColors.ActiveCaptionText;
            grpDatos.Location = new Point(10, 9);
            grpDatos.Margin = new Padding(3, 2, 3, 2);
            grpDatos.Name = "grpDatos";
            grpDatos.Padding = new Padding(3, 2, 3, 2);
            grpDatos.Size = new Size(520, 188);
            grpDatos.TabIndex = 0;
            grpDatos.TabStop = false;
            grpDatos.Text = "Registro de ventas";
            grpDatos.Enter += grpDatos_Enter;
            // 
            // lblComision
            // 
            lblComision.AutoSize = true;
            lblComision.Location = new Point(175, 99);
            lblComision.Name = "lblComision";
            lblComision.Size = new Size(52, 19);
            lblComision.TabIndex = 9;
            lblComision.Text = "Q 0.00";
            // 
            // lblComisionTitulo
            // 
            lblComisionTitulo.AutoSize = true;
            lblComisionTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblComisionTitulo.Location = new Point(33, 99);
            lblComisionTitulo.Name = "lblComisionTitulo";
            lblComisionTitulo.Size = new Size(118, 15);
            lblComisionTitulo.TabIndex = 8;
            lblComisionTitulo.Text = "Comisión calculada";
            // 
            // txtVendedor
            // 
            txtVendedor.Location = new Point(175, 30);
            txtVendedor.Margin = new Padding(3, 2, 3, 2);
            txtVendedor.Name = "txtVendedor";
            txtVendedor.Size = new Size(233, 26);
            txtVendedor.TabIndex = 1;
            txtVendedor.TextChanged += txtVendedor_TextChanged;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblMonto.Location = new Point(33, 63);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(93, 15);
            lblMonto.TabIndex = 7;
            lblMonto.Text = "Monto de venta";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(395, 153);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(82, 31);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(250, 153);
            btnResumen.Margin = new Padding(3, 2, 3, 2);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(139, 31);
            btnResumen.TabIndex = 5;
            btnResumen.Text = "Mostrar resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(109, 153);
            btnMostrar.Margin = new Padding(3, 2, 3, 2);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(130, 31);
            btnMostrar.TabIndex = 4;
            btnMostrar.Text = "Mostrar ventas";
            btnMostrar.UseVisualStyleBackColor = true;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // dgvVentas
            // 
            dgvVentas.BackgroundColor = SystemColors.ButtonHighlight;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Location = new Point(10, 201);
            dgvVentas.Margin = new Padding(3, 2, 3, 2);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.RowHeadersWidth = 51;
            dgvVentas.Size = new Size(517, 219);
            dgvVentas.TabIndex = 1;
            // 
            // grpResumen
            // 
            grpResumen.Controls.Add(txtResumen);
            grpResumen.Location = new Point(546, 148);
            grpResumen.Margin = new Padding(3, 2, 3, 2);
            grpResumen.Name = "grpResumen";
            grpResumen.Padding = new Padding(3, 2, 3, 2);
            grpResumen.Size = new Size(351, 272);
            grpResumen.TabIndex = 2;
            grpResumen.TabStop = false;
            grpResumen.Text = "Resumen general";
            // 
            // txtResumen
            // 
            txtResumen.Location = new Point(14, 22);
            txtResumen.Margin = new Padding(3, 2, 3, 2);
            txtResumen.Multiline = true;
            txtResumen.Name = "txtResumen";
            txtResumen.ReadOnly = true;
            txtResumen.ScrollBars = ScrollBars.Vertical;
            txtResumen.Size = new Size(323, 238);
            txtResumen.TabIndex = 0;
            // 
            // lblBaseDatos
            // 
            lblBaseDatos.AutoSize = true;
            lblBaseDatos.Location = new Point(10, 432);
            lblBaseDatos.Name = "lblBaseDatos";
            lblBaseDatos.Size = new Size(119, 15);
            lblBaseDatos.TabIndex = 3;
            lblBaseDatos.Text = "Base de datos: SQLite";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(930, 458);
            Controls.Add(lblBaseDatos);
            Controls.Add(grpResumen);
            Controls.Add(dgvVentas);
            Controls.Add(grpDatos);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Sistema de Ventas por Vendedor";
            Load += Form1_Load;
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            grpResumen.ResumeLayout(false);
            grpResumen.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrar;
        private Label lblVendedor;
        private TextBox txtMonto;
        private GroupBox grpDatos;
        private DataGridView dgvVentas;
        private Button btnLimpiar;
        private Button btnResumen;
        private Button btnMostrar;
        private Label lblComision;
        private Label lblComisionTitulo;
        private TextBox txtVendedor;
        private Label lblMonto;
        private GroupBox grpResumen;
        private TextBox txtResumen;
        private Label lblBaseDatos;
    }
}