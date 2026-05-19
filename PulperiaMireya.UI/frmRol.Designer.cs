namespace PulperiaMireya.UI
{
    partial class frmRol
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
            grbDatosRol = new GroupBox();
            label1 = new Label();
            txtNombreRol = new TextBox();
            btnVisualizar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            btnEditar = new Button();
            btnRegistrar = new Button();
            dgvDatos = new DataGridView();
            btnAgregar = new Button();
            grbDatosRol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // grbDatosRol
            // 
            grbDatosRol.Controls.Add(label1);
            grbDatosRol.Controls.Add(txtNombreRol);
            grbDatosRol.Location = new Point(77, 12);
            grbDatosRol.Name = "grbDatosRol";
            grbDatosRol.Size = new Size(655, 105);
            grbDatosRol.TabIndex = 9;
            grbDatosRol.TabStop = false;
            grbDatosRol.Text = "Roles";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 35);
            label1.Name = "label1";
            label1.Size = new Size(115, 20);
            label1.TabIndex = 2;
            label1.Text = "Nombre del Rol";
            // 
            // txtNombreRol
            // 
            txtNombreRol.Location = new Point(20, 60);
            txtNombreRol.Name = "txtNombreRol";
            txtNombreRol.Size = new Size(204, 27);
            txtNombreRol.TabIndex = 1;
            // 
            // btnVisualizar
            // 
            btnVisualizar.Location = new Point(661, 450);
            btnVisualizar.Name = "btnVisualizar";
            btnVisualizar.Size = new Size(105, 35);
            btnVisualizar.TabIndex = 22;
            btnVisualizar.Text = "Ver ROLES";
            btnVisualizar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(639, 140);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(127, 36);
            btnEliminar.TabIndex = 21;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(373, 140);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(127, 36);
            btnCancelar.TabIndex = 20;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(506, 140);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(127, 36);
            btnEditar.TabIndex = 19;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(47, 450);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(111, 35);
            btnRegistrar.TabIndex = 18;
            btnRegistrar.Text = "Registrar ROL";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += this.btnRegistrar_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(46, 207);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(720, 237);
            dgvDatos.TabIndex = 17;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(47, 140);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(135, 36);
            btnAgregar.TabIndex = 16;
            btnAgregar.Text = "Agregar a la lista";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // frmRol
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(813, 625);
            Controls.Add(btnVisualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnCancelar);
            Controls.Add(btnEditar);
            Controls.Add(btnRegistrar);
            Controls.Add(dgvDatos);
            Controls.Add(btnAgregar);
            Controls.Add(grbDatosRol);
            IsMdiContainer = true;
            Name = "frmRol";
            Text = "Rol";
            grbDatosRol.ResumeLayout(false);
            grbDatosRol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grbDatosRol;
        private Label label1;
        private TextBox txtNombreRol;
        private Button btnVisualizar;
        private Button btnEliminar;
        private Button btnCancelar;
        private Button btnEditar;
        private Button btnRegistrar;
        private DataGridView dgvDatos;
        private Button btnAgregar;
    }
}