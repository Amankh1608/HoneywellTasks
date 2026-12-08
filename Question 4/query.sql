WITH ItemTotals AS
(
    SELECT
        order_id,
        SUM(quantity * unit_price) AS gross_value
    FROM order_items
    GROUP BY order_id
),
PaymentTotals AS
(
    SELECT
        order_id,
        SUM(amount) AS captured_value
    FROM payments
    WHERE status = 'CAPTURED'
    GROUP BY order_id
)

SELECT
    c.customer_id,
    c.name,
    YEAR(o.ordered_at) AS order_year,
    MONTH(o.ordered_at) AS order_month,

    COUNT(*) AS order_count,

    SUM(ISNULL(i.gross_value, 0)) AS gross_order_value,

    SUM(ISNULL(p.captured_value, 0)) AS captured_payment_value,

    SUM(ISNULL(i.gross_value, 0)) -
    SUM(ISNULL(p.captured_value, 0)) AS outstanding_value

FROM orders o

INNER JOIN customers c
    ON o.customer_id = c.customer_id

LEFT JOIN ItemTotals i
    ON o.order_id = i.order_id

LEFT JOIN PaymentTotals p
    ON o.order_id = p.order_id

WHERE o.status != 'CANCELLED'
    AND YEAR(o.ordered_at) = 2026

GROUP BY
    c.customer_id,
    c.name,
    YEAR(o.ordered_at),
    MONTH(o.ordered_at)

ORDER BY
    c.customer_id,
    order_year,
    order_month;