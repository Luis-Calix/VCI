using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using VCI.Models;

namespace VCI.Repositories
{
    public class RegistroRepository : IRegistroInterface
    {
        private readonly string ruta = "registros.json";

        public List<Registro> ObtenerTodos()
        {
            if (!File.Exists(ruta))
                return new List<Registro>();

            var json = File.ReadAllText(ruta);
            return JsonSerializer.Deserialize<List<Registro>>(json) ?? new();
        }

        public void GuardarRegistro(Registro registro)
        {
            var lista = ObtenerTodos();
            lista.Add(registro);
            GuardarArchivo(lista);
        }

        public void ActualizarRegistro(Registro registro)
        {
            var lista = ObtenerTodos();
            var index = lista.FindIndex(r => r.Numero == registro.Numero);
            if (index >= 0)
            {
                lista[index] = registro;
                GuardarArchivo(lista);
            }
        }

        public void EliminarRegistro(Registro registro)
        {
            var lista = ObtenerTodos();
            lista.RemoveAll(r => r.Numero == registro.Numero);
            GuardarArchivo(lista);
        }

        private void GuardarArchivo(List<Registro> lista)
        {
            var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(ruta, json);
        }
    }
}
