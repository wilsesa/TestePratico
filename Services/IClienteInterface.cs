using TestePratico.Models;

namespace TestePratico.Services
{
    public interface IClienteInterface
    {
        Task<IEnumerable<Cliente>> GetAll();
        Task<Cliente> GetById(int id);
        Task<Cliente> Add(Cliente cliente);
        Task<Cliente> Update(int id, Cliente clienteAtualizado);
        Task<Cliente> Delete(int id);
    }
}
