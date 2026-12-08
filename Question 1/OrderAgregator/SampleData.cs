using System.Collections.Generic;

namespace OrderAggregator;

public static class SampleData
{
    public static List<OrderEvent> GetEvents()
    {
        return new List<OrderEvent>
        {
            new OrderEvent
            {
                OrderId = "A",
                EventId = "e2",
                Type = "ITEM_ADDED",
                Sku = "P1",
                Qty = 5,
                Timestamp = 2
            },
            new OrderEvent
            {
                OrderId = "A",
                EventId = "e1",
                Type = "CREATED",
                Timestamp = 1
            },
            new OrderEvent
            {
                OrderId = "A",
                EventId = "e2",
                Type = "ITEM_ADDED",
                Sku = "P1",
                Qty = 5,
                Timestamp = 2
            },
            new OrderEvent
            {
                OrderId = "A",
                EventId = "e3",
                Type = "ITEM_ADDED",
                Sku = "P2",
                Qty = 3,
                Timestamp = 3
            },
            new OrderEvent
            {
                OrderId = "A",
                EventId = "e4",
                Type = "ITEM_REMOVED",
                Sku = "P1",
                Qty = 2,
                Timestamp = 4
            },
            new OrderEvent
            {
                OrderId = "A",
                EventId = "e5",
                Type = "PAID",
                Timestamp = 5
            },
            new OrderEvent
            {
                OrderId = "A",
                EventId = "e6",
                Type = "ITEM_ADDED",
                Sku = "P1",
                Qty = 10,
                Timestamp = 6
            },
            new OrderEvent
            {
                OrderId = "B",
                EventId = "e7",
                Type = "CREATED",
                Timestamp = 1
            },
            new OrderEvent
            {
                OrderId = "B",
                EventId = "e8",
                Type = "ITEM_ADDED",
                Sku = "P3",
                Qty = 4,
                Timestamp = 2
            },
            new OrderEvent
            {
                OrderId = "B",
                EventId = "e9",
                Type = "CANCELLED",
                Timestamp = 3
            },
            new OrderEvent
            {
                OrderId = "B",
                EventId = "e10",
                Type = "PAID",
                Timestamp = 4
            }
        };
    }
}