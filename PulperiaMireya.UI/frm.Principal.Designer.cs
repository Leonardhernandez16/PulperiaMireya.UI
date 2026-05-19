namespace PulperiaMireya.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            inicioToolStripMenuItem = new ToolStripMenuItem();
            tsmiCatalogos = new ToolStripMenuItem();
            cátegoriasToolStripMenuItem = new ToolStripMenuItem();
            marcaToolStripMenuItem = new ToolStripMenuItem();
            unidadDeMedidaToolStripMenuItem = new ToolStripMenuItem();
            productosToolStripMenuItem = new ToolStripMenuItem();
            tsmiRol = new ToolStripMenuItem();
            gestionDeProcesosToolStripMenuItem = new ToolStripMenuItem();
            compraToolStripMenuItem = new ToolStripMenuItem();
            ventaToolStripMenuItem = new ToolStripMenuItem();
            inventarioToolStripMenuItem = new ToolStripMenuItem();
            gestionDeReportesToolStripMenuItem = new ToolStripMenuItem();
            detalleVentaToolStripMenuItem = new ToolStripMenuItem();
            detalleCompraToolStripMenuItem = new ToolStripMenuItem();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.Info;
            menuStrip1.Dock = DockStyle.None;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { inicioToolStripMenuItem, tsmiCatalogos, gestionDeProcesosToolStripMenuItem, gestionDeReportesToolStripMenuItem });
            menuStrip1.Location = new Point(9, 9);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(695, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // inicioToolStripMenuItem
            // 
            inicioToolStripMenuItem.Name = "inicioToolStripMenuItem";
            inicioToolStripMenuItem.Size = new Size(59, 24);
            inicioToolStripMenuItem.Text = "Inicio";
            // 
            // tsmiCatalogos
            // 
            tsmiCatalogos.DropDownItems.AddRange(new ToolStripItem[] { cátegoriasToolStripMenuItem, marcaToolStripMenuItem, unidadDeMedidaToolStripMenuItem, productosToolStripMenuItem, tsmiRol });
            tsmiCatalogos.Name = "tsmiCatalogos";
            tsmiCatalogos.Size = new Size(165, 24);
            tsmiCatalogos.Text = "Gestion de Catalógos";
            // 
            // cátegoriasToolStripMenuItem
            // 
            cátegoriasToolStripMenuItem.Name = "cátegoriasToolStripMenuItem";
            cátegoriasToolStripMenuItem.Size = new Size(224, 26);
            cátegoriasToolStripMenuItem.Text = "Cátegorias";
            // 
            // marcaToolStripMenuItem
            // 
            marcaToolStripMenuItem.Name = "marcaToolStripMenuItem";
            marcaToolStripMenuItem.Size = new Size(224, 26);
            marcaToolStripMenuItem.Text = "Marca";
            // 
            // unidadDeMedidaToolStripMenuItem
            // 
            unidadDeMedidaToolStripMenuItem.Name = "unidadDeMedidaToolStripMenuItem";
            unidadDeMedidaToolStripMenuItem.Size = new Size(224, 26);
            unidadDeMedidaToolStripMenuItem.Text = "Unidad de Medida";
            // 
            // productosToolStripMenuItem
            // 
            productosToolStripMenuItem.Name = "productosToolStripMenuItem";
            productosToolStripMenuItem.Size = new Size(224, 26);
            productosToolStripMenuItem.Text = "Productos";
            // 
            // tsmiRol
            // 
            tsmiRol.Name = "tsmiRol";
            tsmiRol.Size = new Size(224, 26);
            tsmiRol.Text = "Rol";
            tsmiRol.Click += tsmiRol_Click;
            // 
            // gestionDeProcesosToolStripMenuItem
            // 
            gestionDeProcesosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { compraToolStripMenuItem, ventaToolStripMenuItem, inventarioToolStripMenuItem });
            gestionDeProcesosToolStripMenuItem.Name = "gestionDeProcesosToolStripMenuItem";
            gestionDeProcesosToolStripMenuItem.Size = new Size(156, 24);
            gestionDeProcesosToolStripMenuItem.Text = "Gestion de Procesos";
            // 
            // compraToolStripMenuItem
            // 
            compraToolStripMenuItem.Name = "compraToolStripMenuItem";
            compraToolStripMenuItem.Size = new Size(158, 26);
            compraToolStripMenuItem.Text = "Compra";
            // 
            // ventaToolStripMenuItem
            // 
            ventaToolStripMenuItem.Name = "ventaToolStripMenuItem";
            ventaToolStripMenuItem.Size = new Size(158, 26);
            ventaToolStripMenuItem.Text = "Venta";
            // 
            // inventarioToolStripMenuItem
            // 
            inventarioToolStripMenuItem.Name = "inventarioToolStripMenuItem";
            inventarioToolStripMenuItem.Size = new Size(158, 26);
            inventarioToolStripMenuItem.Text = "Inventario";
            // 
            // gestionDeReportesToolStripMenuItem
            // 
            gestionDeReportesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { detalleVentaToolStripMenuItem, detalleCompraToolStripMenuItem });
            gestionDeReportesToolStripMenuItem.Name = "gestionDeReportesToolStripMenuItem";
            gestionDeReportesToolStripMenuItem.Size = new Size(157, 24);
            gestionDeReportesToolStripMenuItem.Text = "Gestion de Reportes";
            // 
            // detalleVentaToolStripMenuItem
            // 
            detalleVentaToolStripMenuItem.Name = "detalleVentaToolStripMenuItem";
            detalleVentaToolStripMenuItem.Size = new Size(197, 26);
            detalleVentaToolStripMenuItem.Text = "Detalle Venta";
            // 
            // detalleCompraToolStripMenuItem
            // 
            detalleCompraToolStripMenuItem.Name = "detalleCompraToolStripMenuItem";
            detalleCompraToolStripMenuItem.Size = new Size(197, 26);
            detalleCompraToolStripMenuItem.Text = "Detalle Compra";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(1034, 567);
            Controls.Add(menuStrip1);
            ForeColor = SystemColors.AppWorkspace;
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem inicioToolStripMenuItem;
        private ToolStripMenuItem tsmiCatalogos;
        private ToolStripMenuItem cátegoriasToolStripMenuItem;
        private ToolStripMenuItem marcaToolStripMenuItem;
        private ToolStripMenuItem unidadDeMedidaToolStripMenuItem;
        private ToolStripMenuItem productosToolStripMenuItem;
        private ToolStripMenuItem gestionDeProcesosToolStripMenuItem;
        private ToolStripMenuItem compraToolStripMenuItem;
        private ToolStripMenuItem ventaToolStripMenuItem;
        private ToolStripMenuItem inventarioToolStripMenuItem;
        private ToolStripMenuItem gestionDeReportesToolStripMenuItem;
        private ToolStripMenuItem detalleVentaToolStripMenuItem;
        private ToolStripMenuItem detalleCompraToolStripMenuItem;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private ToolStripMenuItem tsmiRol;
    }
}
