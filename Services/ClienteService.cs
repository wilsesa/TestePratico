using System.Text.Json;
using TestePratico.Models;

namespace TestePratico.Services
{
    public class ClienteService 
    {        
        private readonly string _filePach;

        public ClienteService(IWebHostEnvironment env)
        {
            _filePach = Path.Combine(env.ContentRootPath, "Data", "clientes.json");
        }


        public List<Cliente> GetAll()
        {
            if (!File.Exists(_filePach))
                return new List<Cliente>();

            var json = File.ReadAllText(_filePach);            
            return JsonSerializer.Deserialize<List<Cliente>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<Cliente>();
        }

        public Cliente? GetById(int id)
        {
            return GetAll().FirstOrDefault(c => c.Id == id);
        }

        public Cliente Add(Cliente cliente)
        {
            var clientes = GetAll();

            cliente.Id = clientes.Count == 0 ? 1 : clientes.Max(c => c.Id) + 1;

            if (cliente.Contatos != null)
            {
                int contatoId = 1;
                foreach (var c in cliente.Contatos)
                    c.Id = contatoId++;
            }

            if (cliente.Enderecos != null)
            {
                int enderecoId = 1;
                foreach (var e in cliente.Enderecos)
                    e.Id = enderecoId++;
            }

            clientes.Add(cliente);
            Save(clientes);
            return cliente;
        }

        public void Update(int id, Cliente clienteAtualizado)
        {
            var clientes = GetAll();
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null) return;

            cliente.Nome = clienteAtualizado.Nome;
            cliente.Email = clienteAtualizado.Email;
            cliente.CPF = clienteAtualizado.CPF;
            cliente.RG = clienteAtualizado.RG;
            cliente.Contatos = clienteAtualizado.Contatos;
            cliente.Enderecos = clienteAtualizado.Enderecos;

            Save(clientes);
        }

        public void Delete(int id)
        {
            var clientes = GetAll();
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente != null)
            {
                clientes.Remove(cliente);
                Save(clientes);
            }
        }

        private void Save(List<Cliente> clientes)
        {
            var json = JsonSerializer.Serialize(clientes, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePach, json);
        }
    }
}
