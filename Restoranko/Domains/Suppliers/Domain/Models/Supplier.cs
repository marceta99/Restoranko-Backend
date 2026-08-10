namespace Restoranko.Domains.Suppliers.Domain.Models;

public sealed class Supplier
{
    public Guid Id { get; private set; }
    public Guid ChainId { get; private set; }
    public string CompanyName { get; private set; } = null!;
    public SupplierCategory Category { get; private set; }
    public TimeOnly? OrderCutoffTime { get; private set; }
    public bool IsAllDay { get; private set; }
    public PriceReminderSchedule PriceReminderSchedule { get; private set; } = null!;
    public Guid PriceUpdateToken { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Supplier() { }

    public Supplier(
        Guid chainId,
        string companyName,
        SupplierCategory category,
        bool isAllDay,
        TimeOnly? orderCutoffTime,
        PriceReminderSchedule priceReminderSchedule)
    {
        Id = Guid.CreateVersion7();
        ChainId = chainId;
        CompanyName = companyName;
        Category = category;
        IsAllDay = isAllDay;
        OrderCutoffTime = orderCutoffTime;
        PriceReminderSchedule = priceReminderSchedule;
        // Random, not CreateVersion7 - this is a magic-link auth token, not a primary key.
        // V7 embeds a timestamp, which would make it partially predictable.
        PriceUpdateToken = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string companyName,
        SupplierCategory category,
        bool isAllDay,
        TimeOnly? orderCutoffTime,
        PriceReminderSchedule priceReminderSchedule)
    {
        CompanyName = companyName;
        Category = category;
        IsAllDay = isAllDay;
        OrderCutoffTime = orderCutoffTime;
        PriceReminderSchedule = priceReminderSchedule;
    }

    public void SetRemindersEnabled(bool remindersEnabled)
    {
        PriceReminderSchedule = PriceReminderSchedule with { RemindersEnabled = remindersEnabled };
    }

    public void RegenerateToken()
    {
        PriceUpdateToken = Guid.NewGuid();
    }

    public bool IsAcceptingOrdersAt(TimeOnly currentTime) =>
        IsAllDay || (OrderCutoffTime is not null && currentTime <= OrderCutoffTime);
}
