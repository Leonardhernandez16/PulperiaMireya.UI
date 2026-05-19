using PulperiaMireya.DAL.Entities;
using PulperiaMireya.DAL.Repository;
using System;
using System.Collections.Generic;

namespace PulperiaMireya.BLL.Services
{
    public class MarcaServices
    {
        private Marca_Repository _repository;

        public MarcaServices()
        {
            _repository = new Marca_Repository();
        }

        public void RegistrarLista(List<Marca> lista)
        {
            if (lista == null || lista.Count == 0)
                throw new Exception("Debe enviar al menos una marca para registrar.");

            foreach (var marca in lista)
            {
                if (string.IsNullOrWhiteSpace(marca.Nombre))
                    throw new Exception("El nombre de la marca no puede estar vacío.");
            }

            _repository.RegistrarLista(lista);
        }

        public List<Marca> ObtenerLista()
        {
            var lista = _repository.ObtenerLista();
            if (lista.Count == 0)
                throw new Exception("No hay marcas para mostrar.");
            return lista;
        }

        public void Editar(Marca marca)
        {
            if (marca == null)
                throw new ArgumentNullException(nameof(marca));

            if (marca.IdMarca <= 0)
                throw new Exception("La marca seleccionada no es válida.");

            if (string.IsNullOrWhiteSpace(marca.Nombre))
                throw new Exception("El nombre de la marca no puede estar vacío.");

            _repository.Editar(marca);
        }

        public void Eliminar(int idMarca)
        {
            if (idMarca <= 0)
                throw new Exception("La marca seleccionada no es válida.");

            _repository.Eliminar(idMarca);
        }
    }
}
