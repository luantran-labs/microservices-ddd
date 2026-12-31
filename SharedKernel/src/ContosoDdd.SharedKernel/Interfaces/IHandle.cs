using System.Threading.Tasks;

namespace ContosoDdd.SharedKernel.Interfaces
{
  public interface IHandle<T> where T : BaseDomainEvent
  {
    Task HandleAsync(T args);
  }
}
