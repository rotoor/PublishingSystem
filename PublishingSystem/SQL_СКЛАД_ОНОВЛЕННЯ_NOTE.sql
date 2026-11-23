-- ДЛЯ БАЗИ, В ЯКІЙ СКЛАД УЖЕ СТВОРЕНО.
-- Виконайте цей скрипт ОДИН РАЗ у DBeaver замість повторної повної міграції.
-- Перед змінами зробіть резервну копію.
USE publishing_radchuk;

-- Note заповнюється тільки для ручних коригувань.
ALTER TABLE stockmovements MODIFY COLUMN Note VARCHAR(500) NULL DEFAULT NULL;

-- Прибираємо дублюючі підписи для автоматичних надходжень і відвантажень.
-- Не змінюємо ні кількості, ні пов'язані документи, ні причини коригувань.
UPDATE stockmovements SET Note = NULL
WHERE MovementType IN ('RECEIPT', 'SHIPMENT');

-- Перевірка: у звичайних рухах Note має бути NULL,
-- у ADJUSTMENT залишається зазначена користувачем причина.
SELECT MovementId, BookId, MovementType, QuantityChange,
       PrintRunId, OrderItemId, Note
FROM stockmovements
ORDER BY MovementId;
