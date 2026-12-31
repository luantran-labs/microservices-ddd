using ContosoDdd.SharedKernel;
using ContosoDdd.SharedKernel.Interfaces;

namespace FrontDesk.Core.SyncedAggregates
{
  public class Doctor : BaseEntity<int>, IAggregateRoot
  {
    public Doctor(int id, string name)
    {
      Id = id;
      Name = name;
    }

    public string Name { get; private set; }

    public override string ToString()
    {
      return Name.ToString();
    }
  }
}
