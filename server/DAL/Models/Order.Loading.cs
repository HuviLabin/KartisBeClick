using Microsoft.EntityFrameworkCore.Infrastructure;

namespace DAL.Models;

public partial class Order
{
    private readonly ILazyLoader? loader;

    public Order() { }

    protected Order(ILazyLoader loader) => this.loader = loader;

    // Lazy loading for order details without synchronous database access.
    public Task LoadEventAsync() =>
        loader?.LoadAsync(this, default, nameof(Event)) ?? Task.CompletedTask;
}
