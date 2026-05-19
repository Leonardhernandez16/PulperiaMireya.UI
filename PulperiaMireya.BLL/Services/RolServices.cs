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

        public List<Rol> ObtenerLista()
        {
            var lista = _repository.ObtenerLista();
            if (lista.Count == 0)
                throw new Exception("No Hay Registros que mostrar");
            return lista;
        }

        public void Editar(Rol rol)
        {
            if (rol == null)
                throw new ArgumentNullException(nameof(rol));

            if (rol.IdRol <= 0)
                throw new Exception("El rol seleccionado no es válido.");

            if (string.IsNullOrWhiteSpace(rol.Nombre))
                throw new Exception("El nombre del rol no puede estar vacío.");

            _repository.Editar(rol);
        }

        public void Eliminar(int idRol)
        {
            if (idRol <= 0)
                throw new Exception("El rol seleccionado no es válido.");

            _repository.Eliminar(idRol);
        }
    }
}
