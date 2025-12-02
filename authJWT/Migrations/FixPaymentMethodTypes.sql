-- Скрипт для исправления типов полей в таблице PaymentMethods
-- ВНИМАНИЕ: Выполните этот скрипт перед применением миграции, если в таблице есть данные

-- Шаг 1: Преобразуем существующие int значения в строки (если есть данные)
-- Если в таблице есть данные, раскомментируйте следующие строки:
/*
UPDATE PaymentMethods 
SET CardNumber = CAST(CardNumber AS NVARCHAR(19))
WHERE ISNUMERIC(CAST(CardNumber AS NVARCHAR)) = 1;

UPDATE PaymentMethods 
SET CodeCVC = CAST(CodeCVC AS NVARCHAR(4))
WHERE ISNUMERIC(CAST(CodeCVC AS NVARCHAR)) = 1;
*/

-- Шаг 2: Изменяем типы полей
-- Если в таблице нет данных или вы уже преобразовали данные выше, выполните:

ALTER TABLE PaymentMethods
ALTER COLUMN CardNumber NVARCHAR(19) NOT NULL;

ALTER TABLE PaymentMethods
ALTER COLUMN CodeCVC NVARCHAR(4) NOT NULL;

