# DeveloperCodePairing 项目

这是一个基于 .NET 9.0 的订单管理系统，采用六边形架构（Hexagonal Architecture）设计。

---

## 🛠 技术部分

### 项目概览

| 项目类型 | 目标框架 | 架构模式 | 编程语言 |
|---------|---------|---------|---------|
| ASP.NET Core Web API | .NET 9.0 | 六边形架构 | C# 12.0 |

### 分层架构与技术栈

#### 1. API层 (DeveloperCodePairing.Api)
**职责**: 处理HTTP请求，响应控制

**技术栈**:
- ASP.NET Core Web API (.NET 9.0)
- JWT Bearer 认证
- Swagger/OpenAPI 文档 (Swashbuckle.AspNetCore 7.2.0)
- 全局异常处理 (IExceptionHandler)
- CORS 支持
- 模型验证与错误处理

**核心组件**:
- `CreateOrderController` - 创建订单API
- `GetOrderController` - 获取订单API
- `GlobalExceptionHandler` - 统一异常处理
- `CreateOrderAdapter/GetOrderAdapter` - 请求/响应适配器

#### 2. 领域层 (DeveloperCodePairing.Domain)
**职责**: 核心业务逻辑，领域模型

**技术栈**:
- 纯C#实现，无外部框架依赖
- 领域驱动设计 (DDD)
- 值对象模式
- 实体模式

**核心领域概念**:
- `Order` - 订单聚合根
- `OrderItem` - 订单项
- `OrderId/OrderNumber` - 订单标识值对象
- `DeliveryInfo` - 配送信息
- `Pricing` - 价格计算
- `OrderStatus` - 订单状态枚举

#### 3. 应用层 (DeveloperCodePairing.Application)
**职责**: 业务流程编排，用例实现

**技术栈**:
- 应用服务模式
- 端口适配器模式
- Command/Query 模式
- System.ComponentModel.DataAnnotations (验证)

**核心组件**:
- `CreateOrderService` - 创建订单用例
- `GetOrderService` - 查询订单用例
- `ISaveOrderPort/ILoadOrderPort` - 端口接口
- `OrderNotFoundException` - 业务异常

#### 4. 基础设施层 (DeveloperCodePairing.Infrastructure)
**职责**: 外部依赖实现，技术服务

**技术栈**:
- 内存数据存储
- 仓储模式实现
- 适配器实现

**核心组件**:
- `IOrderRepository` - 仓储接口
- `InMemoryOrderRepository` - 内存仓储实现
- `SaveOrderAdapter/LoadOrderAdapter` - 端口实现

### 测试框架

#### 单元测试 (DeveloperCodePairing.Tests.Unit)
- **测试框架**: MSTest 3.6.4
- **Mock框架**: Moq 4.20.72
- **断言库**: FluentAssertions 7.0.0
- **测试SDK**: Microsoft.NET.Test.Sdk 17.12.0

#### 集成测试 (DeveloperCodePairing.Tests.Integration)
- **测试框架**: MSTest + ASP.NET Core Test Framework
- **测试工具**: Microsoft.AspNetCore.Mvc.Testing
- **测试工厂**: CustomWebApplicationFactory
- **认证测试**: TestAuthenticationHandler

### 配置与运行时

#### 开发环境
- HTTP URL: http://localhost:5118
- HTTPS URL: https://localhost:7113
- Swagger UI: /swagger

#### 特性配置
- Nullable Reference Types (启用)
- Implicit Usings (启用)
- XML 文档注释
- 现代C#记录类型 (record types)
- 主构造函数 (primary constructors)

