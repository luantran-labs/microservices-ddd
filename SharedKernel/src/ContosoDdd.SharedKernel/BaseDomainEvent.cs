using System;
using MediatR;

namespace ContosoDdd.SharedKernel
{
  public abstract class BaseDomainEvent : INotification
  {
    public DateTimeOffset DateOccurred { get; protected set; } = DateTimeOffset.UtcNow;
  }
}
