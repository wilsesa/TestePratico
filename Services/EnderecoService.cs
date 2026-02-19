using System.Text.Json;
using TestePratico.Models;

namespace TestePratico.Services
{
    public class EnderecoService
    {
        private readonly string _filePach;

        public EnderecoService(IWebHostEnvironment env)
        {
            _filePach = Path.Combine(env.ContentRootPath, "Data", "clientes.json");
        }


        public List<Endereco> GetAll()
        {
            if (!File.Exists(_filePach))
                return new List<Endereco>();

            var json = File.ReadAllText(_filePach);
            return JsonSerializer.Deserialize<List<Endereco>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<Endereco>();
        }

        public Endereco? GetById(int id)
        {
            return GetAll().FirstOrDefault(c => c.Id == id);
        }

        public Endereco Add(Endereco endereco)
        {
            var enderecos = GetAll();

            endereco.Id = enderecos.Count == 0 ? 1 : enderecos.Max(c => c.Id) + 1;

            enderecos.Add(endereco);
            Save(enderecos);
            return endereco;
        }

        public void Update(int id, Endereco enderecoAtualizado)
        {
            var enderecos = GetAll();
            var endereco = enderecos.FirstOrDefault(c => c.Id == id);

            if (endereco == null) return;

            endereco.Tipo = enderecoAtualizado.Tipo;
            endereco.CEP = enderecoAtualizado.CEP;
            endereco.Logradouro = enderecoAtualizado.Logradouro;
            endereco.Numero = enderecoAtualizado.Numero;
            endereco.Bairro = enderecoAtualizado.Bairro;
            endereco.Complemento = enderecoAtualizado.Complemento;
            endereco.Estado = enderecoAtualizado.Estado;
            endereco.Referencia = enderecoAtualizado.Referencia;

            Save(enderecos);
        }

        public void Delete(int id)
        {
            var enderecos = GetAll();
            var endereco = enderecos.FirstOrDefault(c => c.Id == id);

            if (endereco != null)
            {
                enderecos.Remove(endereco);
                Save(enderecos);
            }
        }

        private void Save(List<Endereco> enderecos)
        {
            var json = JsonSerializer.Serialize(enderecos, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePach, json);
        }
    }
}
