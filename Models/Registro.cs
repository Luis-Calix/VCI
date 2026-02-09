using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VCI.Models
{
    public partial class Registro : ObservableObject
    {
        [ObservableProperty]
        private int numero;

        [ObservableProperty]
        private string nombre;

        [ObservableProperty]
        private string correo;

        public Registro() { }

        public Registro(int numero, string nombre, string correo)
        {
            Numero = numero;
            Nombre = nombre;
            Correo = correo;
        }
    }
}
