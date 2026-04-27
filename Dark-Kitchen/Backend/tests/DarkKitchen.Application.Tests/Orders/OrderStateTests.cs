using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;

namespace DarkKitchen.Application.Tests.Orders;

[TestClass]
public class OrderStateTests
{
  [TestMethod]
  public void TransitionTo_WhenPendingToPrepared_ShouldSetStatusPrepared()
  {
    var order = new Order();
    order.TransitionTo(OrderStatus.Prepared);
    Assert.AreEqual(OrderStatus.Prepared, order.Status);
  }
}
