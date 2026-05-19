using PulperiaMireya.BLL.Services;
using PulperiaMireya.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;




namespace PulperiaMireya.UI
{
    public partial class frmRol : Form
    {
        //Definir una  instancia de tipo lista de roles
        List<Rol> ListaRolesTemp = new List<Rol>();

        RolServices rolServices = new RolServices();
        public frmRol()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            //Instancia de la clase roles
            Rol roles = new Rol();

            roles.Nombre = txtNombreRol.Text;

            //Agregar el producto a la ListaProductos
            ListaRolesTemp.Add(roles);

            //Agregar el nuevo Producto a la DataGridView

            dgvDatos.DataSource = null;
            dgvDatos.DataSource = ListaRolesTemp;
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            rolServices.RegistrarLista(ListaRolesTemp);
        }

        private void MostrarLista()
        {
            ListaRolesTemp.Clear();
            try
            {
                // Hacemos la llamada al servicio 
                var ListaNueva = rolServices.ObtenerLista();
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = ListaNueva;
            }
            catch(Exception ex)
            {
                m
            }
        }
    }
}
