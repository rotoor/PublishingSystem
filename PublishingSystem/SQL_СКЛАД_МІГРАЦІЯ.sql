-- ПІДГОТОВКА: зробіть резервну копію publishing_radchuk.
-- ВИКОНАННЯ: DBeaver -> SQL Editor -> виконати увесь цей скрипт для publishing_radchuk.
-- Скрипт не видаляє наявні таблиці чи рухи та допускає повторний запуск.
-- Для вже встановленого складу достатньо SQL_СКЛАД_ОНОВЛЕННЯ_NOTE.sql.
-- Запускайте ДО першого запуску нової версії програми.
USE publishing_radchuk;

CREATE TABLE IF NOT EXISTS stockmovements (
    MovementId BIGINT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    BookId INT UNSIGNED NOT NULL,
    MovementDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    QuantityChange INT NOT NULL,
    MovementType VARCHAR(20) NOT NULL,
    PrintRunId INT UNSIGNED NULL,
    OrderItemId INT UNSIGNED NULL,
    Note VARCHAR(500) NULL DEFAULT NULL,
    CONSTRAINT stockmovements_books_fk FOREIGN KEY (BookId)
        REFERENCES books (BookId) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT stockmovements_printruns_fk FOREIGN KEY (PrintRunId)
        REFERENCES printruns (PrintRunId) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT stockmovements_orderitems_fk FOREIGN KEY (OrderItemId)
        REFERENCES orderitems (OrderItemId) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT uq_stockmovements_print_run UNIQUE (PrintRunId),
    CONSTRAINT uq_stockmovements_order_item UNIQUE (OrderItemId),
    CONSTRAINT chk_stock_qty_nonzero CHECK (QuantityChange <> 0),
    CONSTRAINT chk_stock_type CHECK (MovementType IN ('RECEIPT','SHIPMENT','ADJUSTMENT')),
    INDEX idx_stock_book_date (BookId, MovementDate)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Підтримка повторного запуску без помилки duplicate column.
SET @ddl = IF(
    EXISTS(SELECT 1 FROM information_schema.COLUMNS
           WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME='books' AND COLUMN_NAME='MinimumStock'),
    'SELECT 1',
    'ALTER TABLE books ADD COLUMN MinimumStock INT NOT NULL DEFAULT 50'
);
PREPARE stmt FROM @ddl;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Якщо склад уже встановлений попередньою версією, дозволити NULL у Note
-- та прибрати зайві автоматичні підписи. Причини ручних коригувань зберігаємо.
ALTER TABLE stockmovements MODIFY COLUMN Note VARCHAR(500) NULL DEFAULT NULL;
UPDATE stockmovements SET Note = NULL
WHERE MovementType IN ('RECEIPT', 'SHIPMENT');

-- Один раз переносимо відомі надходження з уже отриманих тиражів.
-- Тиражі без ReceiveDate НЕ збільшують залишок.
INSERT INTO stockmovements (BookId,MovementDate,QuantityChange,MovementType,PrintRunId)
SELECT pr.BookId, CAST(pr.ReceiveDate AS DATETIME), pr.CopiesCount,
       'RECEIPT', pr.PrintRunId
FROM printruns pr
WHERE pr.ReceiveDate IS NOT NULL AND pr.CopiesCount > 0
  AND NOT EXISTS (SELECT 1 FROM stockmovements sm WHERE sm.PrintRunId=pr.PrintRunId);

-- Один раз переносимо відвантаження за вже виконаними замовленнями.
INSERT INTO stockmovements (BookId,MovementDate,QuantityChange,MovementType,OrderItemId)
SELECT oi.BookId, COALESCE(o.ExecutionDate,o.OrderDate), -oi.Quantity,
       'SHIPMENT', oi.OrderItemId
FROM orderitems oi
JOIN orders o ON o.OrderId=oi.OrderId
WHERE o.OrderStatus='Виконано' AND oi.Quantity > 0
  AND NOT EXISTS (SELECT 1 FROM stockmovements sm WHERE sm.OrderItemId=oi.OrderItemId);

DROP VIEW IF EXISTS vw_bookstock;
CREATE VIEW vw_bookstock AS
SELECT b.BookId,b.Title,b.MinimumStock,
       COALESCE(s.OnHand,0) AS StockOnHand,
       COALESCE(r.Reserved,0) AS Reserved,
       COALESCE(s.OnHand,0)-COALESCE(r.Reserved,0) AS Available,
       CASE
         WHEN COALESCE(s.OnHand,0) < 0 THEN 'Потрібна звірка'
         WHEN COALESCE(s.OnHand,0)-COALESCE(r.Reserved,0) < 0 THEN 'Нестача для резерву'
         WHEN COALESCE(s.OnHand,0)-COALESCE(r.Reserved,0) <= b.MinimumStock THEN 'Замовити друк'
         ELSE 'Достатньо'
       END AS StockStatus
FROM books b
LEFT JOIN (
    SELECT BookId,SUM(QuantityChange) AS OnHand
    FROM stockmovements GROUP BY BookId
) s ON s.BookId=b.BookId
LEFT JOIN (
    SELECT oi.BookId,SUM(oi.Quantity) AS Reserved
    FROM orderitems oi
    JOIN orders o ON o.OrderId=oi.OrderId
    WHERE o.OrderStatus='В обробці'
    GROUP BY oi.BookId
) r ON r.BookId=b.BookId;

-- КОНТРОЛЬНА ПЕРЕВІРКА. Від'ємні залишки означають,
-- що історію складу треба звірити з фактичними даними (НЕ придумувати тиражі).
SELECT * FROM vw_bookstock ORDER BY StockStatus,Title;
SELECT MovementId,BookId,MovementDate,QuantityChange,MovementType,PrintRunId,OrderItemId,Note
FROM stockmovements ORDER BY MovementDate,MovementId;
