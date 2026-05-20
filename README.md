# HelloCap 分布式事务演示项目

这是一个基于[.NET 8+DotNetCore.CAP+RabbitMQ]实现的分布式事务示例项目。该项目模拟了电商系统中的“订单创建”与“库存扣减”场景，通过 CAP 框架实现的 Outbox 模式（本地消息表）来保证微服务之间的数据最终一致性。

## 技术栈

- **框架**: .NET 8
- **分布式事务/事件总线**: DotNetCore.CAP
- **消息队列**: RabbitMQ
- **数据库**: MySQL
- **ORM**: Entity Framework Core

## 业务场景与架构

项目包含两个主要服务：

1.  **HelloCap.Order (订单服务)**
    -   负责接收下单请求，在本地事务中保存订单数据。
    -   发布集成事件 `order.create` 到 RabbitMQ。
    -   使用 `hellocap_order` 数据库。

2.  **HelloCap.Stock (库存服务)**
    -   订阅 `order.create` 事件。
    -   在接收到订单创建消息后，在本地事务中扣减对应商品的库存。
    -   使用 `hellocap_stock` 数据库。

3.  **HelloCap.Payment (支付服务)**
    -   订阅 `order.create` 事件。
    -   在接收到订单创建消息后，在本地事务中处理订单支付。
    -   使用 `hellocap_order` 数据库。

## 数据库初始化

请在 MySQL 中执行以下 SQL 脚本以初始化数据库和表结构。

### 1. 订单数据库 (`hellocap_order`)

```sql
CREATE DATABASE IF NOT EXISTS `hellocap_order`;
USE `hellocap_order`;

CREATE TABLE `orders`  (
  `Id` int NOT NULL AUTO_INCREMENT,
  `ProductId` int NULL DEFAULT NULL,
  `ProductName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  `Count` int NULL DEFAULT NULL,
  `Price` decimal(10, 2) NULL DEFAULT NULL,
  `PaymentMethod` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

CREATE TABLE `payments`  (
  `Id` int NOT NULL AUTO_INCREMENT,
  `OrderId` int NULL DEFAULT NULL,
  `PaymentMethod` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = DYNAMIC;
```

### 2. 库存数据库 (`hellocap_stock`)

```sql
CREATE DATABASE IF NOT EXISTS `hellocap_stock`;
USE `hellocap_stock`;

CREATE TABLE `stocks`  (
  `Id` int NOT NULL AUTO_INCREMENT,
  `ProductId` int NULL DEFAULT NULL,
  `ProductName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  `Count` int NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 2 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = DYNAMIC;

-- 初始化测试数据
INSERT INTO `stocks` (`ProductId`, `ProductName`, `Count`) VALUES 
(1, 'iPhone 17 Pro Max', 100),
(2, 'Pixel 8', 60),
(3, 'Samsung Galaxy S26', 70);
```

## 快速开始

### 前置条件
- 安装 RabbitMQ 并启动。
- 安装 MySQL 并执行上述 SQL 脚本。
- 安装 .NET 8 SDK。

### 配置
请确保 `HelloCap.Order` / `HelloCap.Order` / `HelloCap.Payment` 项目的 `appsettings.json` 中配置了正确的数据库连接字符串和 RabbitMQ 连接信息。

### 运行
2.  启动 **HelloCap.Order** 服务（生产者）。
1.  启动 **HelloCap.Stock** 服务（消费者）。
1.  启动 **HelloCap.Payment** 服务（消费者）。
3.  调用订单接口创建订单，观察控制台输出及数据库中 `stocks` 表的 `Count` 字段变化。