using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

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

    [TestMethod]
    [ExpectedException(typeof(InvalidStateTransitionException))]
    public void TransitionTo_WhenPendingToInTransit_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderStatus.InTransit);
    }

    [TestMethod]
    public void TransitionTo_WhenPendingToCancelled_ShouldSetStatusCancelled()
    {
        var order = new Order();
        order.TransitionTo(OrderStatus.Cancelled);
        Assert.AreEqual(OrderStatus.Cancelled, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenPreparedToInTransit_ShouldSetStatusInTransit()
    {
        var order = new Order();
        order.TransitionTo(OrderStatus.Prepared);
        order.TransitionTo(OrderStatus.InTransit);
        Assert.AreEqual(OrderStatus.InTransit, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenInTransitToDelivered_ShouldSetStatusDelivered()
    {
        var order = new Order();
        order.TransitionTo(OrderStatus.Prepared);
        order.TransitionTo(OrderStatus.InTransit);
        order.TransitionTo(OrderStatus.Delivered);
        Assert.AreEqual(OrderStatus.Delivered, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenInTransitToNotDelivered_ShouldSetStatusNotDelivered()
    {
        var order = new Order();
        order.TransitionTo(OrderStatus.Prepared);
        order.TransitionTo(OrderStatus.InTransit);
        order.TransitionTo(OrderStatus.NotDelivered);
        Assert.AreEqual(OrderStatus.NotDelivered, order.Status);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidStateTransitionException))]
    public void TransitionTo_WhenPreparedToCancelled_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderStatus.Prepared);
        order.TransitionTo(OrderStatus.Cancelled);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidStateTransitionException))]
    public void TransitionTo_WhenCancelledToAny_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderStatus.Cancelled);
        order.TransitionTo(OrderStatus.Prepared);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidStateTransitionException))]
    public void TransitionTo_WhenDeliveredToAny_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderStatus.Prepared);
        order.TransitionTo(OrderStatus.InTransit);
        order.TransitionTo(OrderStatus.Delivered);
        order.TransitionTo(OrderStatus.NotDelivered);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidStateTransitionException))]
    public void TransitionTo_WhenInTransitToInvalid_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderStatus.Prepared);
        order.TransitionTo(OrderStatus.InTransit);
        order.TransitionTo(OrderStatus.Pending);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidStateTransitionException))]
    public void TransitionTo_WhenNotDeliveredToAny_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderStatus.Prepared);
        order.TransitionTo(OrderStatus.InTransit);
        order.TransitionTo(OrderStatus.NotDelivered);
        order.TransitionTo(OrderStatus.Delivered);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void TransitionTo_WhenUnknownStatus_ShouldThrowInvalidOperationException()
    {
        var order = new Order();
        order.Status = (OrderStatus)999;
        order.TransitionTo(OrderStatus.Pending);
    }
}
