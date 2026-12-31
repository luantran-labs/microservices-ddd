using System.Threading.Tasks;
using ContosoDdd.SharedKernel;

namespace ClinicManagement.Core.Interfaces
{
  public interface IMessagePublisher
  {
    Task Publish(object applicationEvent);
  }
}
