using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace OrderAggregator;

public class OrderEvent
{
    public string OrderId { get; set; } = "";
    public string EventId { get; set; } = "";
    public string Type { get; set; } = "";
    public string? Sku { get; set; }
    public int Qty { get; set; }
    public long Timestamp { get; set; }
}


public class OrderSummary
{
    public string OrderId { get; set; } = "";
    public string Status { get; set; } = "CREATED";

    public Dictionary<string, long> Items { get; set; } = new();
}


public class Program
{
    public static void Main(string[] args)
    {
        List<OrderEvent> events = SampleData.GetEvents();

        List<OrderSummary> result = SummariseOrders(events);

        Console.WriteLine(result);
    }

    public static List<OrderSummary> SummariseOrders(
        List<OrderEvent> events)
    {
        List<OrderSummary> result = new List<OrderSummary>();

        var orders = events
            .DistinctBy(x => x.EventId)
            .GroupBy(x => x.OrderId)
            .OrderBy(x => x.Key, StringComparer.Ordinal);

        foreach (var order in orders)
        {
            OrderSummary summary = new OrderSummary
            {
                OrderId = order.Key
            };

            var sortedEvents = order
                .OrderBy(x => x.Timestamp)
                .ThenBy(x => x.EventId, StringComparer.Ordinal);

            foreach (OrderEvent e in sortedEvents)
            {
                switch (e.Type)
                {
                    case "CREATED":
                        break;

                    case "ITEM_ADDED":

                        if (summary.Status != "CREATED")
                            break;

                        if (string.IsNullOrWhiteSpace(e.Sku) ||
                            e.Qty <= 0)
                            break;

                        summary.Items.TryGetValue(e.Sku, out long addedQty);

                        summary.Items[e.Sku] = addedQty + e.Qty;

                        break;

                    case "ITEM_REMOVED":

                        if (summary.Status != "CREATED")
                            break;

                        if (string.IsNullOrWhiteSpace(e.Sku) ||
                            e.Qty <= 0)
                            break;

                        summary.Items.TryGetValue(e.Sku, out long removedQty);

                        long remaining = Math.Max(0L, removedQty - e.Qty);

                        if (remaining == 0)
                            summary.Items.Remove(e.Sku);
                        else
                            summary.Items[e.Sku] = remaining;

                        break;

                    case "PAID":

                        if (summary.Status != "CANCELLED")
                            summary.Status = "PAID";

                        break;

                    case "CANCELLED":

                        summary.Status = "CANCELLED";
                        break;
                }
            }

            result.Add(summary);
        }

        return result;
    }
}
