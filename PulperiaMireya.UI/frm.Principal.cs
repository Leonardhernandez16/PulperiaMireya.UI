namespace PulperiaMireya.UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tsmiRol_Click(object sender, EventArgs e)
        {
            //Crea una instancia del rol del proyecto
            var frmProducto = new frmRol();
   
            frmProducto.Show();
            tsmiRol.Enabled = true;
        }

    }
}
