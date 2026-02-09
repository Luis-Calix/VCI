using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VCI.Models;
using VCI.Repositories;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace VCI.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IRegistroInterface _repo;

        public ObservableCollection<Registro> Registros { get; }

        [ObservableProperty] private Registro registroSeleccionado;
        [ObservableProperty] private int numero;
        [ObservableProperty] private string nombre;
        [ObservableProperty] private string correo;

        public int TotalRegistros => Registros.Count;

        public MainViewModel(IRegistroInterface repo)
        {
            _repo = repo;
            Registros = new ObservableCollection<Registro>(_repo.ObtenerTodos());
            Registros.CollectionChanged += (_, __) => OnPropertyChanged(nameof(TotalRegistros));
        }


        [RelayCommand(CanExecute = nameof(CanAgregar))]
        private void Agregar()
        {
            var nuevo = new Registro(Numero, Nombre, Correo);
            _repo.GuardarRegistro(nuevo);
            Registros.Add(nuevo);
            Limpiar();
            RegistroSeleccionado = null;
        }

        private bool CanAgregar()
        {
            return !string.IsNullOrWhiteSpace(Nombre)
                   && !string.IsNullOrWhiteSpace(Correo)
                   && Numero != 0;
        }

        [RelayCommand(CanExecute = nameof(CanEditar))]
        private void Editar()
        {
            if (RegistroSeleccionado == null) return;

            RegistroSeleccionado.Numero = Numero;
            RegistroSeleccionado.Nombre = Nombre;
            RegistroSeleccionado.Correo = Correo;

            _repo.ActualizarRegistro(RegistroSeleccionado);

            var index = Registros.IndexOf(RegistroSeleccionado);
            Registros[index] = RegistroSeleccionado;
        }

        private bool CanEditar()
        {
            return RegistroSeleccionado != null;
        }

        [RelayCommand(CanExecute = nameof(CanEliminar))]
        private void Eliminar()
        {
            if (RegistroSeleccionado == null) return;

            _repo.EliminarRegistro(RegistroSeleccionado);
            Registros.Remove(RegistroSeleccionado);
            RegistroSeleccionado = null;
        }

        private bool CanEliminar()
        {
            return RegistroSeleccionado != null;
        }

        private void Limpiar()
        {
            Numero = 0;
            Nombre = string.Empty;
            Correo = string.Empty;
        }

        partial void OnRegistroSeleccionadoChanged(Registro value)
        {
            if (value != null)
            {
                Numero = value.Numero;
                Nombre = value.Nombre;
                Correo = value.Correo;
            }

            AgregarCommand.NotifyCanExecuteChanged();
            EditarCommand.NotifyCanExecuteChanged();
            EliminarCommand.NotifyCanExecuteChanged();
        }

        partial void OnNumeroChanged(int value)
        {
            AgregarCommand.NotifyCanExecuteChanged();
        }

        partial void OnNombreChanged(string value)
        {
            AgregarCommand.NotifyCanExecuteChanged();
        }

        partial void OnCorreoChanged(string value)
        {
            AgregarCommand.NotifyCanExecuteChanged();
        }
    }
}
