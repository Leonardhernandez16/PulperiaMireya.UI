namespace PulperiaMireya.UI
{
    partial class frmProductos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnVisualizar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            btnEditar = new Button();
            btnRegistrar = new Button();
            dgvDatos = new DataGridView();
            btnAgregar = new Button();
            grbDatosProductos = new GroupBox();
            label5 = new Label();
            txtPrecio = new TextBox();
            cbModelo = new ComboBox();
            txtStock = new TextBox();
            label1 = new Label();
            label6 = new Label();
            cbMarca = new ComboBox();
            txtNombreProducto = new TextBox();
            label3 = new Label();
            txtDescripcion = new TextBox();
            label4 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            grbDatosProductos.SuspendLayout();
            SuspendLayout();
            // 
            // btnVisualizar
            // 
            btnVisualizar.Location = new Point(627, 536);
            btnVisualizar.Name = "btnVisualizar";
            btnVisualizar.Size = new Size(105, 35);
            btnVisualizar.TabIndex = 15;
            btnVisualizar.Text = "Ver Registros";
            btnVisualizar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(605, 226);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(127, 36);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(339, 226);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(127, 36);
            btnCancelar.TabIndex = 13;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(472, 226);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(127, 36);
            btnEditar.TabIndex = 12;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(13, 536);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(111, 35);
            btnRegistrar.TabIndex = 11;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(12, 293);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(720, 237);
            dgvDatos.TabIndex = 10;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(13, 226);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(135, 36);
            btnAgregar.TabIndex = 9;
            btnAgregar.Text = "Agregar a la lista";
            btnAgregar.UseVisualStyleBackColor = true;
            // 
            // grbDatosProductos
            // 
            grbDatosProductos.Controls.Add(label5);
            grbDatosProductos.Controls.Add(txtPrecio);
            grbDatosProductos.Controls.Add(cbModelo);
            grbDatosProductos.Controls.Add(txtStock);
            grbDatosProductos.Controls.Add(label1);
            grbDatosProductos.Controls.Add(label6);
            grbDatosProductos.Controls.Add(cbMarca);
            grbDatosProductos.Controls.Add(txtNombreProducto);
            grbDatosProductos.Controls.Add(label3);
            grbDatosProductos.Controls.Add(txtDescripcion);
            grbDatosProductos.Controls.Add(label4);
            grbDatosProductos.Controls.Add(label2);
            grbDatosProductos.Location = new Point(13, 17);
            grbDatosProductos.Name = "grbDatosProductos";
            grbDatosProductos.Size = new Size(719, 203);
            grbDatosProductos.TabIndex = 8;
            grbDatosProductos.TabStop = false;
            grbDatosProductos.Text = "Datos del Producto";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(249, 123);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 6;
            label5.Text = "Precio";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(249, 148);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(123, 27);
            txtPrecio.TabIndex = 5;
            // 
            // cbModelo
            // 
            cbModelo.FormattingEnabled = true;
            cbModelo.Items.AddRange(new object[] { "S26", "S26 Ultra", "Pro Max 15", "Redmi A18" });
            cbModelo.Location = new Point(20, 146);
            cbModelo.Name = "cbModelo";
            cbModelo.Size = new Size(198, 28);
            cbModelo.TabIndex = 10;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(478, 148);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(129, 27);
            txtStock.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 35);
            label1.Name = "label1";
            label1.Size = new Size(153, 20);
            label1.TabIndex = 2;
            label1.Text = "Nombre del Producto";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(478, 123);
            label6.Name = "label6";
            label6.Size = new Size(89, 20);
            label6.TabIndex = 8;
            label6.Text = "Stock nuevo";
            // 
            // cbMarca
            // 
            cbMarca.FormattingEnabled = true;
            cbMarca.Items.AddRange(new object[] { "Samsumg", "IPhone", "Xiaomi", "DELL", "HP", "Asus" });
            cbMarca.Location = new Point(474, 58);
            cbMarca.Name = "cbMarca";
            cbMarca.Size = new Size(198, 28);
            cbMarca.TabIndex = 9;
            // 
            // txtNombreProducto
            // 
            txtNombreProducto.Location = new Point(20, 60);
            txtNombreProducto.Name = "txtNombreProducto";
            txtNombreProducto.Size = new Size(204, 27);
            txtNombreProducto.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 123);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 8;
            label3.Text = "Modelo";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(249, 60);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(204, 27);
            txtDescripcion.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(468, 35);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 6;
            label4.Text = "Marca";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(249, 35);
            label2.Name = "label2";
            label2.Size = new Size(87, 20);
            label2.TabIndex = 4;
            label2.Text = "Descripción";
            // 
            // frmProductos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(752, 587);
            Controls.Add(btnVisualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnCancelar);
            Controls.Add(btnEditar);
            Controls.Add(btnRegistrar);
            Controls.Add(dgvDatos);
            Controls.Add(btnAgregar);
            Controls.Add(grbDatosProductos);
            Name = "frmProductos";
            Text = "Producto";
            Load += frmProductos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            grbDatosProductos.ResumeLayout(false);
            grbDatosProductos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnVisualizar;
        private Button btnEliminar;
        private Button btnCancelar;
        private Button btnEditar;
        private Button btnRegistrar;
        private DataGridView dgvDatos;
        private Button btnAgregar;
        private GroupBox grbDatosProductos;
        private Label label5;
        private TextBox txtPrecio;
        private ComboBox cbModelo;
        private TextBox txtStock;
        private Label label1;
        private Label label6;
        private ComboBox cbMarca;
        private TextBox txtNombreProducto;
        private Label label3;
        private TextBox txtDescripcion;
        private Label label4;
        private Label label2;
    }
}