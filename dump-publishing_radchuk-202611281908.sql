-- MySQL dump 10.13  Distrib 8.0.19, for Win64 (x86_64)
--
-- Host: localhost    Database: publishing_radchuk
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `authors`
--

DROP TABLE IF EXISTS `authors`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `authors` (
  `AuthorId` int unsigned NOT NULL AUTO_INCREMENT,
  `FullName` varchar(100) NOT NULL,
  `BirthDate` date DEFAULT NULL,
  `Country` varchar(50) DEFAULT NULL,
  `Email` varchar(100) DEFAULT NULL,
  `Biography` mediumtext,
  PRIMARY KEY (`AuthorId`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `authors`
--

LOCK TABLES `authors` WRITE;
/*!40000 ALTER TABLE `authors` DISABLE KEYS */;
INSERT INTO `authors` VALUES (1,'Тарас Шевченко','1814-03-09','Україна',NULL,'Поет, письменник і художник'),(2,'Леся Українка','1871-02-25','Україна',NULL,'Поетеса та драматургиня'),(3,'Іван Франко','1856-08-27','Україна',NULL,'Письменник, поет, науковець'),(4,'Ліна Костенко','1930-03-19','Україна','kostenko@example.com','Поетеса, представниця шістдесятників'),(5,'Сергій Жадан','1974-08-23','Україна','zhadan@example.com','Поет, прозаїк, перекладач'),(6,'Оксана Забужко','1960-09-19','Україна','zabuzhko@example.com','Письменниця, есеїстка'),(7,'Юрій Андрухович','1960-03-13','Україна','andrukhovych@example.com','Поет, прозаїк, есеїст'),(8,'Василь Стус','1938-01-06','Україна',NULL,'Поет, перекладач');
/*!40000 ALTER TABLE `authors` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `bookauthors`
--

DROP TABLE IF EXISTS `bookauthors`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `bookauthors` (
  `BookAuthorId` int unsigned NOT NULL AUTO_INCREMENT,
  `AuthorId` int unsigned NOT NULL,
  `BookId` int unsigned NOT NULL,
  `AuthorRole` varchar(50) NOT NULL,
  `RoyaltyShare` decimal(5,2) NOT NULL,
  PRIMARY KEY (`BookAuthorId`),
  KEY `bookauthors_authors_FK` (`AuthorId`),
  KEY `bookauthors_books_FK` (`BookId`),
  CONSTRAINT `bookauthors_authors_FK` FOREIGN KEY (`AuthorId`) REFERENCES `authors` (`AuthorId`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `bookauthors_books_FK` FOREIGN KEY (`BookId`) REFERENCES `books` (`BookId`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `bookauthors`
--

LOCK TABLES `bookauthors` WRITE;
/*!40000 ALTER TABLE `bookauthors` DISABLE KEYS */;
INSERT INTO `bookauthors` VALUES (1,1,1,'Автор',90.00),(2,4,1,'Автор передмови',10.00),(3,2,2,'Автор',100.00),(4,3,3,'Автор',100.00),(5,4,4,'Автор',100.00),(6,5,5,'Автор',100.00),(7,6,6,'Автор',100.00),(8,7,7,'Автор',100.00),(9,8,8,'Автор',80.00),(10,7,8,'Укладач',20.00),(11,3,9,'Автор',100.00),(12,6,10,'Автор',100.00);
/*!40000 ALTER TABLE `bookauthors` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `books`
--

DROP TABLE IF EXISTS `books`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `books` (
  `BookId` int unsigned NOT NULL AUTO_INCREMENT,
  `Title` varchar(200) NOT NULL,
  `GenreId` int unsigned NOT NULL,
  `CostPrice` decimal(10,2) NOT NULL,
  `PublishYear` int NOT NULL,
  `ISBN` varchar(20) DEFAULT NULL,
  `PageCount` int NOT NULL,
  `PlannedPrice` decimal(10,2) NOT NULL,
  `Annotation` mediumtext,
  `MinimumStock` int NOT NULL DEFAULT '50',
  PRIMARY KEY (`BookId`),
  KEY `books_genres_FK` (`GenreId`),
  CONSTRAINT `books_genres_FK` FOREIGN KEY (`GenreId`) REFERENCES `genres` (`GenreId`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `books`
--

LOCK TABLES `books` WRITE;
/*!40000 ALTER TABLE `books` DISABLE KEYS */;
INSERT INTO `books` VALUES (1,'Кобзар',1,180.00,2022,'978-966-00-0001-1',704,320.00,'Найповніше видання поезій Тараса Шевченка',50),(2,'Лісова пісня',4,90.00,2021,'978-966-00-0002-8',160,160.00,'Драма-феєрія в трьох діях',50),(3,'Захар Беркут',3,110.00,2020,'978-966-00-0003-5',256,195.00,'Історична повість про Карпати XIII століття',50),(4,'Маруся Чурай',1,120.00,2019,'978-966-00-0004-2',192,210.00,'Історичний роман у віршах',50),(5,'Інтернат',2,170.00,2023,'978-966-00-0005-9',320,290.00,'Роман про війну на Донбасі',50),(6,'Музей покинутих секретів',2,260.00,2021,'978-966-00-0006-6',832,450.00,'Масштабний роман про долі трьох поколінь',50),(7,'Рекреації',2,140.00,2022,'978-966-00-0007-3',288,250.00,'Роман про фестиваль в Івано-Франківську',50),(8,'Палімпсести',1,150.00,2020,'978-966-00-0008-0',400,270.00,'Збірка поезій Василя Стуса',50),(9,'Лис Микита',6,80.00,2023,'978-966-00-0009-7',96,150.00,'Казка у віршах для дітей',50),(10,'Notre Dame d\'Ukraine',5,300.00,2022,'978-966-00-0010-3',640,520.00,'Есе про Лесю Українку',50);
/*!40000 ALTER TABLE `books` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `customers`
--

DROP TABLE IF EXISTS `customers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `customers` (
  `CustomerId` int unsigned NOT NULL AUTO_INCREMENT,
  `CustomerName` varchar(150) NOT NULL,
  `CustomerType` varchar(50) NOT NULL,
  `Phone` varchar(20) DEFAULT NULL,
  `Email` varchar(100) DEFAULT NULL,
  `RegistrationDate` date NOT NULL,
  `IsActive` bit(1) NOT NULL,
  PRIMARY KEY (`CustomerId`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `customers`
--

LOCK TABLES `customers` WRITE;
/*!40000 ALTER TABLE `customers` DISABLE KEYS */;
INSERT INTO `customers` VALUES (1,'Книгарня «Прочитано»','Книгарня','+380501110001','prochytano@example.com','2025-01-15',_binary ''),(2,'Обласна бібліотека','Бібліотека','+380362555555','library@example.com','2025-02-10',_binary ''),(3,'Мельник Олег','Фізична особа','+380671110003','melnyk@example.com','2025-03-05',_binary ''),(4,'Інтернет-магазин «Книжка.UA»','Інтернет-магазин','+380931110004','shop@knyzhka.example.com','2025-04-20',_binary ''),(5,'Шевчук Марія','Фізична особа','+380991110005','shevchuk@example.com','2025-06-01',_binary '\0'),(6,'Книгарня «Смолоскип»','Книгарня','+380631110006','smoloskyp@example.com','2025-07-12',_binary '');
/*!40000 ALTER TABLE `customers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `genres`
--

DROP TABLE IF EXISTS `genres`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `genres` (
  `GenreId` int unsigned NOT NULL AUTO_INCREMENT,
  `GenreName` varchar(100) NOT NULL,
  `AgeRestriction` varchar(10) DEFAULT NULL,
  `Description` mediumtext,
  PRIMARY KEY (`GenreId`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `genres`
--

LOCK TABLES `genres` WRITE;
/*!40000 ALTER TABLE `genres` DISABLE KEYS */;
INSERT INTO `genres` VALUES (1,'Поезія','0+','Поетичні збірки та поеми'),(2,'Роман','16+','Сучасна та класична романна проза'),(3,'Повість','12+','Прозові твори середнього обсягу'),(4,'Драма','12+','П\'єси та драматичні поеми'),(5,'Збірка есе','16+','Публіцистика та есеїстика'),(6,'Дитяча література','0+','Книги для дітей та підлітків'),(9,'Фантастика','12+','Наукова фантастика та фантастичні твори');
/*!40000 ALTER TABLE `genres` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orderitems`
--

DROP TABLE IF EXISTS `orderitems`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orderitems` (
  `OrderItemId` int unsigned NOT NULL AUTO_INCREMENT,
  `OrderId` int unsigned NOT NULL,
  `BookId` int unsigned NOT NULL,
  `Quantity` int NOT NULL,
  `SalePrice` decimal(10,2) NOT NULL,
  `Discount` decimal(5,2) NOT NULL,
  PRIMARY KEY (`OrderItemId`),
  KEY `orderitems_books_FK` (`BookId`),
  KEY `orderitems_orders_FK` (`OrderId`),
  CONSTRAINT `orderitems_books_FK` FOREIGN KEY (`BookId`) REFERENCES `books` (`BookId`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `orderitems_orders_FK` FOREIGN KEY (`OrderId`) REFERENCES `orders` (`OrderId`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=19 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orderitems`
--

LOCK TABLES `orderitems` WRITE;
/*!40000 ALTER TABLE `orderitems` DISABLE KEYS */;
INSERT INTO `orderitems` VALUES (1,1,1,10,320.00,5.00),(2,1,5,12,290.00,5.00),(3,2,2,20,160.00,10.00),(4,2,4,15,210.00,10.00),(5,3,6,2,450.00,0.00),(6,3,10,1,520.00,0.00),(7,4,3,30,195.00,15.00),(8,4,9,30,150.00,15.00),(9,5,7,5,250.00,0.00),(10,5,8,5,270.00,0.00),(11,6,1,50,320.00,20.00),(12,6,5,40,290.00,20.00),(13,7,9,3,150.00,0.00),(14,8,4,1,210.00,0.00),(15,8,2,1,160.00,0.00),(16,9,6,1000,1000.00,0.00),(18,10,5,1000,500.00,0.00);
/*!40000 ALTER TABLE `orderitems` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `OrderId` int unsigned NOT NULL AUTO_INCREMENT,
  `CustomerId` int unsigned NOT NULL,
  `OrderDate` datetime NOT NULL,
  `ExecutionDate` datetime DEFAULT NULL,
  `OrderStatus` varchar(50) NOT NULL,
  `DeliveryMethod` varchar(100) NOT NULL,
  PRIMARY KEY (`OrderId`),
  KEY `orders_customers_FK` (`CustomerId`),
  CONSTRAINT `orders_customers_FK` FOREIGN KEY (`CustomerId`) REFERENCES `customers` (`CustomerId`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
INSERT INTO `orders` VALUES (1,1,'2026-09-01 10:15:00','2026-09-05 14:00:00','Виконано','Нова пошта'),(2,2,'2026-09-03 11:30:00','2026-09-10 12:00:00','Виконано','Самовивіз'),(3,3,'2026-09-08 09:45:00','2026-09-12 16:20:00','Виконано','Укрпошта'),(4,4,'2026-09-15 13:10:00',NULL,'В обробці','Нова пошта'),(5,5,'2026-09-18 15:40:00',NULL,'Скасовано','Укрпошта'),(6,6,'2026-09-22 10:00:00',NULL,'В обробці','Нова пошта'),(7,3,'2026-09-28 17:25:00',NULL,'Нове','Самовивіз'),(8,1,'2026-10-02 12:05:00',NULL,'Нове','Нова пошта'),(9,5,'2026-11-22 00:00:00',NULL,'Нове','Самовивіз'),(10,2,'2026-11-23 00:00:00','2026-11-23 00:00:00','Нове','Укрпошта');
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `printers`
--

DROP TABLE IF EXISTS `printers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `printers` (
  `PrinterId` int unsigned NOT NULL AUTO_INCREMENT,
  `PrinterName` varchar(150) NOT NULL,
  `Address` varchar(250) NOT NULL,
  `ContactPhone` varchar(20) DEFAULT NULL,
  `Email` varchar(100) DEFAULT NULL,
  `ContactPerson` varchar(150) DEFAULT NULL,
  PRIMARY KEY (`PrinterId`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `printers`
--

LOCK TABLES `printers` WRITE;
/*!40000 ALTER TABLE `printers` DISABLE KEYS */;
INSERT INTO `printers` VALUES (1,'Друкарня «Рівне-Друк»','м. Рівне, вул. Соборна, 12','+380362111111','info@rivne-druk.example.com','Коваленко Ірина'),(2,'Друкарня «Фоліо»','м. Харків, вул. Сумська, 45','+380572222222','order@folio-print.example.com','Петренко Андрій'),(3,'Друкарня «Поліграфіст»','м. Львів, вул. Городоцька, 8','+380322333333','sales@poligrafist.example.com','Мельник Олена'),(4,'Друкарня «Імпресія»','м. Київ, пр. Перемоги, 101','+380444444444','print@impresia.example.com','Бондар Сергій');
/*!40000 ALTER TABLE `printers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `printruns`
--

DROP TABLE IF EXISTS `printruns`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `printruns` (
  `PrintRunId` int unsigned NOT NULL AUTO_INCREMENT,
  `BookId` int unsigned NOT NULL,
  `PrinterId` int unsigned NOT NULL,
  `OrderDate` date NOT NULL,
  `ReceiveDate` date DEFAULT NULL,
  `CopiesCount` int NOT NULL,
  `UnitCost` decimal(10,2) NOT NULL,
  PRIMARY KEY (`PrintRunId`),
  KEY `printruns_books_FK` (`BookId`),
  KEY `printruns_printers_FK` (`PrinterId`),
  CONSTRAINT `printruns_books_FK` FOREIGN KEY (`BookId`) REFERENCES `books` (`BookId`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `printruns_printers_FK` FOREIGN KEY (`PrinterId`) REFERENCES `printers` (`PrinterId`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `printruns`
--

LOCK TABLES `printruns` WRITE;
/*!40000 ALTER TABLE `printruns` DISABLE KEYS */;
INSERT INTO `printruns` VALUES (1,1,1,'2026-06-01','2026-06-20',2000,180.00),(2,2,2,'2026-06-10','2026-06-28',1500,90.00),(3,5,1,'2026-07-01','2026-07-22',3000,170.00),(4,6,3,'2026-07-15','2026-08-10',1000,260.00),(5,8,2,'2026-08-05','2026-08-25',1200,150.00),(6,10,4,'2026-09-01',NULL,800,300.00),(7,1,3,'2026-11-21','2026-11-23',1,50.00);
/*!40000 ALTER TABLE `printruns` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `stockmovements`
--

DROP TABLE IF EXISTS `stockmovements`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `stockmovements` (
  `MovementId` bigint unsigned NOT NULL AUTO_INCREMENT,
  `BookId` int unsigned NOT NULL,
  `MovementDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `QuantityChange` int NOT NULL,
  `MovementType` varchar(20) NOT NULL,
  `PrintRunId` int unsigned DEFAULT NULL,
  `OrderItemId` int unsigned DEFAULT NULL,
  `Note` varchar(500) DEFAULT NULL,
  PRIMARY KEY (`MovementId`),
  UNIQUE KEY `uq_stockmovements_print_run` (`PrintRunId`),
  UNIQUE KEY `uq_stockmovements_order_item` (`OrderItemId`),
  KEY `idx_stock_book_date` (`BookId`,`MovementDate`),
  CONSTRAINT `stockmovements_books_fk` FOREIGN KEY (`BookId`) REFERENCES `books` (`BookId`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `stockmovements_orderitems_fk` FOREIGN KEY (`OrderItemId`) REFERENCES `orderitems` (`OrderItemId`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `stockmovements_printruns_fk` FOREIGN KEY (`PrintRunId`) REFERENCES `printruns` (`PrintRunId`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `chk_stock_qty_nonzero` CHECK ((`QuantityChange` <> 0)),
  CONSTRAINT `chk_stock_type` CHECK ((`MovementType` in (_utf8mb4'RECEIPT',_utf8mb4'SHIPMENT',_utf8mb4'ADJUSTMENT')))
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `stockmovements`
--

LOCK TABLES `stockmovements` WRITE;
/*!40000 ALTER TABLE `stockmovements` DISABLE KEYS */;
INSERT INTO `stockmovements` VALUES (1,1,'2026-06-20 00:00:00',2000,'RECEIPT',1,NULL,NULL),(2,2,'2026-06-28 00:00:00',1500,'RECEIPT',2,NULL,NULL),(3,5,'2026-07-22 00:00:00',3000,'RECEIPT',3,NULL,NULL),(4,6,'2026-08-10 00:00:00',1000,'RECEIPT',4,NULL,NULL),(5,8,'2026-08-25 00:00:00',1200,'RECEIPT',5,NULL,NULL),(8,1,'2026-09-05 14:00:00',-10,'SHIPMENT',NULL,1,NULL),(9,5,'2026-09-05 14:00:00',-12,'SHIPMENT',NULL,2,NULL),(10,2,'2026-09-10 12:00:00',-20,'SHIPMENT',NULL,3,NULL),(11,4,'2026-09-10 12:00:00',-15,'SHIPMENT',NULL,4,NULL),(12,6,'2026-09-12 16:20:00',-2,'SHIPMENT',NULL,5,NULL),(13,10,'2026-09-12 16:20:00',-1,'SHIPMENT',NULL,6,NULL),(15,1,'2026-11-23 00:00:00',1,'RECEIPT',7,NULL,NULL);
/*!40000 ALTER TABLE `stockmovements` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Temporary view structure for view `vw_bookstock`
--

DROP TABLE IF EXISTS `vw_bookstock`;
/*!50001 DROP VIEW IF EXISTS `vw_bookstock`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_bookstock` AS SELECT 
 1 AS `BookId`,
 1 AS `Title`,
 1 AS `MinimumStock`,
 1 AS `StockOnHand`,
 1 AS `Reserved`,
 1 AS `Available`,
 1 AS `StockStatus`*/;
SET character_set_client = @saved_cs_client;

--
-- Dumping routines for database 'publishing_radchuk'
--

--
-- Final view structure for view `vw_bookstock`
--

/*!50001 DROP VIEW IF EXISTS `vw_bookstock`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_bookstock` AS select `b`.`BookId` AS `BookId`,`b`.`Title` AS `Title`,`b`.`MinimumStock` AS `MinimumStock`,coalesce(`s`.`OnHand`,0) AS `StockOnHand`,coalesce(`r`.`Reserved`,0) AS `Reserved`,(coalesce(`s`.`OnHand`,0) - coalesce(`r`.`Reserved`,0)) AS `Available`,(case when (coalesce(`s`.`OnHand`,0) < 0) then 'Потрібна звірка' when ((coalesce(`s`.`OnHand`,0) - coalesce(`r`.`Reserved`,0)) < 0) then 'Нестача для резерву' when ((coalesce(`s`.`OnHand`,0) - coalesce(`r`.`Reserved`,0)) <= `b`.`MinimumStock`) then 'Замовити друк' else 'Достатньо' end) AS `StockStatus` from ((`books` `b` left join (select `stockmovements`.`BookId` AS `BookId`,sum(`stockmovements`.`QuantityChange`) AS `OnHand` from `stockmovements` group by `stockmovements`.`BookId`) `s` on((`s`.`BookId` = `b`.`BookId`))) left join (select `oi`.`BookId` AS `BookId`,sum(`oi`.`Quantity`) AS `Reserved` from (`orderitems` `oi` join `orders` `o` on((`o`.`OrderId` = `oi`.`OrderId`))) where (`o`.`OrderStatus` = 'В обробці') group by `oi`.`BookId`) `r` on((`r`.`BookId` = `b`.`BookId`))) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-28 19:08:10
