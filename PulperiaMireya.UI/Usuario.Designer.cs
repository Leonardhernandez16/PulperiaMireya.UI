namespace PulperiaMireya.UI
{
    partial class Usuario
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
            grbDatosUsuario = new GroupBox();
            label5 = new Label();
            txtPrecio = new TextBox();
            txtStock = new TextBox();
            label1 = new Label();
            label6 = new Label();
            txtNombreProducto = new TextBox();
            txtDescripcion = new TextBox();
            label4 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            btnEliminar = new Button();
            btnCancelar = new Button();
            btnEditar = new Button();
            dgvDatos = new DataGridView();
            btnVisualizar = new Button();
            btnRegistrar = new Button();
            label3 = new Label();
            textBox2 = new TextBox();
            btnAgregar = new Button();
            grbDatosUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // grbDatosUsuario
            // 
            grbDatosUsuario.Controls.Add(textBox2);
            grbDatosUsuario.Controls.Add(label3);
            grbDatosUsuario.Controls.Add(textBox1);
            grbDatosUsuario.Controls.Add(label5);
            grbDatosUsuario.Controls.Add(txtPrecio);
            grbDatosUsuario.Controls.Add(txtStock);
            grbDatosUsuario.Controls.Add(label1);
            grbDatosUsuario.Controls.Add(label6);
            grbDatosUsuario.Controls.Add(txtNombreProducto);
            grbDatosUsuario.Controls.Add(txtDescripcion);
            grbDatosUsuario.Controls.Add(label4);
            grbDatosUsuario.Controls.Add(label2);
            grbDatosUsuario.Location = new Point(45, 12);
            grbDatosUsuario.Name = "grbDatosUsuario";
            grbDatosUsuario.Size = new Size(719, 203);
            grbDatosUsuario.TabIndex = 9;
            grbDatosUsuario.TabStop = false;
            grbDatosUsuario.Text = "Datos del Usuario";
            grbDatosUsuario.Enter += grbDatosProductos_Enter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 123);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 6;
            label5.Text = "Dirección";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(20, 148);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(204, 27);
            txtPrecio.TabIndex = 5;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(249, 148);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(204, 27);
            txtStock.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 35);
            label1.Name = "label1";
            label1.Size = new Size(143, 20);
            label1.TabIndex = 2;
            label1.Text = "Nombre del Usuario";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(249, 123);
            label6.Name = "label6";
            label6.Size = new Size(83, 20);
            label6.TabIndex = 8;
            label6.Text = "Contraseña";
            // 
            // txtNombreProducto
            // 
            txtNombreProducto.Location = new Point(20, 60);
            txtNombreProducto.Name = "txtNombreProducto";
            txtNombreProducto.Size = new Size(204, 27);
            txtNombreProducto.TabIndex = 1;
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
            label4.Size = new Size(67, 20);
            label4.TabIndex = 6;
            label4.Text = "Telefono";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(249, 35);
            label2.Name = "label2";
            label2.Size = new Size(132, 20);
            label2.TabIndex = 4;
            label2.Text = "Correo electronico";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(459, 60);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(204, 27);
            textBox1.TabIndex = 11;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(638, 249);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(127, 36);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(371, 249);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(127, 36);
            btnCancelar.TabIndex = 17;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(505, 249);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(127, 36);
            btnEditar.TabIndex = 16;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(45, 312);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(720, 237);
            dgvDatos.TabIndex = 15;
            // 
            // btnVisualizar
            // 
            btnVisualizar.Location = new Point(659, 555);
            btnVisualizar.Name = "btnVisualizar";
            btnVisualizar.Size = new Size(105, 49);
            btnVisualizar.TabIndex = 20;
            btnVisualizar.Text = "Ver Usuarios";
            btnVisualizar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(44, 555);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(111, 49);
            btnRegistrar.TabIndex = 19;
            btnRegistrar.Text = "Registrar Usuario";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(468, 123);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 12;
            label3.Text = "Id Rol";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(459, 148);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(204, 27);
            textBox2.TabIndex = 13;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(45, 249);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(135, 36);
            btnAgregar.TabIndex = 21;
            btnAgregar.Text = "Agregar a la lista";
            btnAgregar.UseVisualStyleBackColor = true;
            // 
            // Usuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(812, 630);
            Controls.Add(btnAgregar);
            Controls.Add(btnVisualizar);
            Controls.Add(btnRegistrar);
            Controls.Add(btnEliminar);
            Controls.Add(btnCancelar);
            Controls.Add(btnEditar);
            Controls.Add(dgvDatos);
            Controls.Add(grbDatosUsuario);
            Name = "Usuario";
            Text = "Usuario";
            Load += Usuario_Load;
            grbDatosUsuario.ResumeLayout(false);
            grbDatosUsuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grbDatosUsuario;
        private Label label5;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private Label label1;
        private Label label6;
        private TextBox txtNombreProducto;
        private TextBox txtDescripcion;
        private Label label4;
        private Label label2;
        private TextBox textBox1;
        private Button btnEliminar;
        private Button btnCancelar;
        private Button btnEditar;
        private DataGridView dgvDatos;
        private Button btnVisualizar;
        private Button btnRegistrar;
        private TextBox textBox2;
        private Label label3;
        private Button btnAgregar;
    }
}