using Ardalis.Specification;

namespace ContosoDdd.SharedKernel.Interfaces
{
  public interface IReadRepository<T> : IReadRepositoryBase<T> where T : class, IAggregateRoot
  {
  }
}
