using System.Text.Json;
using TestePratico.Models;

namespace TestePratico.Services
{
    public class ContatoService
    {
        private readonly string _filePach;

        public ContatoService(IWebHostEnvironment env)
        {
            _filePach = Path.Combine(env.ContentRootPath, "Data", "clientes.json");
        }


        public List<Contato> GetAll()
        {
            if (!File.Exists(_filePach))
                return new List<Contato>();

            var json = File.ReadAllText(_filePach);
            return JsonSerializer.Deserialize<List<Contato>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<Contato>();
        }

        public Contato? GetById(int id)
        {
            return GetAll().FirstOrDefault(c => c.Id == id);
        }

        public Contato Add(Contato contato)
        {
            var contatos = GetAll();

            contato.Id = contatos.Count == 0 ? 1 : contatos.Max(c => c.Id) + 1;

            contatos.Add(contato);
            Save(contatos);

            return contato;
            
        }

        public void Update(int id, Contato contatoAtualizado)
        {
            var contatos = GetAll();
            var contato = contatos.FirstOrDefault(c => c.Id == id);

            if (contato == null) return;

            contato.Tipo = contatoAtualizado.Tipo;
            contato.DDD = contatoAtualizado.DDD;
            contato.Telefone = contatoAtualizado.Telefone;            

            Save(contatos);
        }

        public void Delete(int id)
        {
            var contatos = GetAll();
            var contato = contatos.FirstOrDefault(c => c.Id == id);

            if (contato != null)
            {
                contatos.Remove(contato);
                Save(contatos);
            }
        }

        private void Save(List<Contato> contatos)
        {
            var json = JsonSerializer.Serialize(contatos, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePach, json);
        }
    }
}
