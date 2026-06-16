using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Tests.Orders;

[TestClass]
public class OrderStateTests
{
    [TestMethod]
    public void TransitionTo_WhenPendingAndPrepare_ShouldSetStatusPrepared()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Prepare);
        Assert.AreEqual(OrderStatus.Prepared, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenPendingAndDispatch_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();

        var ex = Assert.ThrowsException<InvalidStateTransitionException>(
            () => order.TransitionTo(OrderAction.Dispatch));

        Assert.AreEqual("Invalid action 'Dispatch' from state 'Pending'", ex.Message);
    }

    [TestMethod]
    public void TransitionTo_WhenPendingAndCancel_ShouldSetStatusCancelled()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Cancel);
        Assert.AreEqual(OrderStatus.Cancelled, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenPreparedAndDispatch_ShouldSetStatusInTransit()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Prepare);
        order.TransitionTo(OrderAction.Dispatch);
        Assert.AreEqual(OrderStatus.InTransit, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenInTransitAndDeliver_ShouldSetStatusDelivered()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Prepare);
        order.TransitionTo(OrderAction.Dispatch);
        order.TransitionTo(OrderAction.Deliver);
        Assert.AreEqual(OrderStatus.Delivered, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenInTransitAndNotDeliver_ShouldSetStatusNotDelivered()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Prepare);
        order.TransitionTo(OrderAction.Dispatch);
        order.TransitionTo(OrderAction.NotDeliver);
        Assert.AreEqual(OrderStatus.NotDelivered, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenPreparedAndCancel_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Prepare);

        var ex = Assert.ThrowsException<InvalidStateTransitionException>(
            () => order.TransitionTo(OrderAction.Cancel));

        Assert.AreEqual("Invalid action 'Cancel' from state 'Prepared'", ex.Message);
    }

    [TestMethod]
    public void TransitionTo_WhenCancelledAndAnyAction_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Cancel);

        var ex = Assert.ThrowsException<InvalidStateTransitionException>(
            () => order.TransitionTo(OrderAction.Prepare));

        Assert.AreEqual("Invalid action 'Prepare' from state 'Cancelled'", ex.Message);
    }

    [TestMethod]
    public void TransitionTo_WhenDeliveredAndAnyAction_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Prepare);
        order.TransitionTo(OrderAction.Dispatch);
        order.TransitionTo(OrderAction.Deliver);

        var ex = Assert.ThrowsException<InvalidStateTransitionException>(
            () => order.TransitionTo(OrderAction.Deliver));

        Assert.AreEqual("Invalid action 'Deliver' from state 'Delivered'", ex.Message);
    }

    [TestMethod]
    public void TransitionTo_WhenInTransitAndInvalidAction_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Prepare);
        order.TransitionTo(OrderAction.Dispatch);

        var ex = Assert.ThrowsException<InvalidStateTransitionException>(
            () => order.TransitionTo(OrderAction.Prepare));

        Assert.AreEqual("Invalid action 'Prepare' from state 'InTransit'", ex.Message);
    }

    [TestMethod]
    public void TransitionTo_WhenNotDeliveredAndAnyAction_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Prepare);
        order.TransitionTo(OrderAction.Dispatch);
        order.TransitionTo(OrderAction.NotDeliver);

        var ex = Assert.ThrowsException<InvalidStateTransitionException>(
            () => order.TransitionTo(OrderAction.Deliver));

        Assert.AreEqual("Invalid action 'Deliver' from state 'NotDelivered'", ex.Message);
    }

    [TestMethod]
    public void TransitionTo_WhenUnknownStatus_ShouldThrowInvalidOperationException()
    {
        var order = new Order();
        order.Status = (OrderStatus)999;

        var ex = Assert.ThrowsException<InvalidOperationException>(
            () => order.TransitionTo(OrderAction.Prepare));

        Assert.AreEqual("Unknown status: 999", ex.Message);
    }

    [TestMethod]
    public void TransitionTo_WhenPendingAndDelay_ShouldSetStatusDelayed()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Delay);
        Assert.AreEqual(OrderStatus.Delayed, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenDelayedAndPrepare_ShouldSetStatusPrepared()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Delay);
        order.TransitionTo(OrderAction.Prepare);
        Assert.AreEqual(OrderStatus.Prepared, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenDelayedAndCancel_ShouldSetStatusCancelled()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Delay);
        order.TransitionTo(OrderAction.Cancel);
        Assert.AreEqual(OrderStatus.Cancelled, order.Status);
    }

    [TestMethod]
    public void TransitionTo_WhenDelayedAndInvalidAction_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        order.TransitionTo(OrderAction.Delay);

        var ex = Assert.ThrowsException<InvalidStateTransitionException>(
            () => order.TransitionTo(OrderAction.Dispatch));

        Assert.AreEqual("Invalid action 'Dispatch' from state 'Delayed'", ex.Message);
    }
}
