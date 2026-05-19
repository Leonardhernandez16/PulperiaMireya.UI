using PulperiaMireya.DAL.Entities;
using PulperiaMireya.DAL.Repository;
using System;
using System.Collections.Generic;
using System.Text;


namespace PulperiaMireya.BLL.Services
{
    public class RolServices
    {
        private Rol_Repository _repository;
        public RolServices()
        {
            _repository = new Rol_Repository();
        }
        public void RegistrarLista(List<Rol> lista)
        {
            // Validacion
            foreach (var rol in lista)
            {
                if (string.IsNullOrEmpty(rol.Nombre))
                {
                    throw new Exception("Error: Las categorias no pueden llevar nombres vacios");
                }
            }

            // invocamos al metodo para registrar la lista de categorias
            _repository.RegistrarLista(lista);
        }

    }
}
