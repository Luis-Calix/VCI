using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VCI.Models;

namespace VCI.Repositories
{
    public interface IRegistroInterface
    {
        List<Registro> ObtenerTodos();
        void GuardarRegistro(Registro registro);
        void ActualizarRegistro(Registro registro);
        void EliminarRegistro(Registro registro);
    }
}
