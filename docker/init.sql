-- Функция для получения поденных сумм платежей по клиенту и интервалу дат
CREATE OR REPLACE FUNCTION GetDailyPayments(
    p_client_id BIGINT,
    p_start_date DATE,
    p_end_date DATE
)
RETURNS TABLE (
    dt DATE,
    amount NUMERIC(19,4)
) AS $$
BEGIN
    RETURN QUERY
    WITH date_series AS (
        SELECT generate_series(p_start_date, p_end_date, '1 day'::interval)::DATE as dt
    ),
    daily_payments AS (
        SELECT 
            DATE(cp.Dt) as payment_date,
            SUM(cp.Amount::NUMERIC) as daily_amount
        FROM ClientPayments cp
        WHERE cp.ClientId = p_client_id
            AND DATE(cp.Dt) BETWEEN p_start_date AND p_end_date
        GROUP BY DATE(cp.Dt)
    )
    SELECT 
        ds.dt,
        COALESCE(dp.daily_amount, 0) as amount
    FROM date_series ds
    LEFT JOIN daily_payments dp ON ds.dt = dp.payment_date
    ORDER BY ds.dt;
END;
$$ LANGUAGE plpgsql;

-- Создание таблицы ClientPayments для тестирования (если не существует)
CREATE TABLE IF NOT EXISTS ClientPayments (
    Id BIGSERIAL PRIMARY KEY,
    ClientId BIGINT NOT NULL,
    Dt TIMESTAMP(0) NOT NULL,
    Amount MONEY NOT NULL
);

-- Создание таблицы Orders для backend приложения
CREATE TABLE IF NOT EXISTS Orders (
    Id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    OrderNumber VARCHAR(50) NOT NULL UNIQUE,
    Description TEXT,
    Status VARCHAR(20) NOT NULL CHECK (Status IN ('Created', 'Shipped', 'Delivered', 'Cancelled')),
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Создание индексов для улучшения производительности
CREATE INDEX IF NOT EXISTS idx_clientpayments_clientid_dt 
    ON ClientPayments(ClientId, DATE(Dt));

CREATE INDEX IF NOT EXISTS idx_clientpayments_dt 
    ON ClientPayments(DATE(Dt));

CREATE INDEX IF NOT EXISTS idx_orders_status 
    ON Orders(Status);

CREATE INDEX IF NOT EXISTS idx_orders_createdat 
    ON Orders(CreatedAt);

-- Вставка тестовых данных (пример из задания)
INSERT INTO ClientPayments (ClientId, Dt, Amount) VALUES
(1, '2022-01-03 17:24:00', 100),
(1, '2022-01-05 17:24:14', 200),
(1, '2022-01-05 18:23:34', 250),
(1, '2022-01-07 10:12:38', 50),
(2, '2022-01-05 17:24:14', 278),
(2, '2022-01-10 12:39:29', 300)
ON CONFLICT DO NOTHING;

-- Вставка тестовых данных для Orders
INSERT INTO Orders (OrderNumber, Description, Status, CreatedAt, UpdatedAt) VALUES
('ORD-001', 'Test order 1', 'Created', '2024-01-20 10:00:00', '2024-01-20 10:00:00'),
('ORD-002', 'Test order 2', 'Shipped', '2024-01-19 14:30:00', '2024-01-20 09:15:00'),
('ORD-003', 'Test order 3', 'Delivered', '2024-01-18 09:00:00', '2024-01-19 16:45:00')
ON CONFLICT (OrderNumber) DO NOTHING;

-- Пример вызова функции для проверки
-- SELECT * FROM GetDailyPayments(1, '2022-01-02', '2022-01-07');
-- SELECT * FROM GetDailyPayments(2, '2022-01-04', '2022-01-11');
