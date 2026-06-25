# .NET 文档模板集

## 目录

- [教程/指南模板](#教程指南模板)
- [API 参考模板](#api-参考模板)
- [客户端库文档模板](#客户端库文档模板)
- [快速入门模板](#快速入门模板)

---

## 教程/指南模板

模板文件：[assets/templates/tutorial-template.md](../assets/templates/tutorial-template.md)

该模板适用于功能指南、技术教程等文档，包含以下标准章节：

- **概述** — 功能介绍和主要用途
- **前提条件** — 版本要求和依赖
- **快速开始** — 安装、配置、基本使用
- **核心功能** — 主要功能点和代码示例
- **进阶用法** — 复杂场景
- **最佳实践** — 推荐做法和常见错误
- **常见问题** — FAQ
- **相关资源** — 链接

---

## API 参考模板

模板文件：[assets/templates/api-reference-template.md](../assets/templates/api-reference-template.md)

该模板适用于类、接口、API 端点等参考文档，包含以下标准章节：

- **方法** — 方法表格（按分类组织）
- **属性** — 属性表格
- **使用示例** — 基本用法和高级用法
- **异常** — 异常类型和触发条件

---

## 客户端库文档模板

```markdown
---
title: [客户端库名称]
description: [客户端库功能描述]
---

# [客户端库名称]

[库的整体介绍和主要功能]

## 安装

```bash
dotnet add package [包名称]
```

## 快速入门

```csharp
using [命名空间];

// 配置客户端
var client = new [客户端类](new [配置类]
{
    // 配置项
});

// 使用客户端
var result = await client.[方法]();
```

## 配置

### [配置类]

```csharp
public class [配置类]
{
    public string 属性1 { get; set; }  // 描述
    public int 属性2 { get; set; }     // 描述
    public TimeSpan 属性3 { get; set; } // 描述
}
```

## 主要功能

### [功能 1]

```csharp
// 代码示例
```

### [功能 2]

```csharp
// 代码示例
```

## 错误处理

```csharp
try
{
    var result = await client.[方法]();
}
catch ([异常类型] ex)
{
    // 处理异常
}
```

## 最佳实践

- [实践 1]
- [实践 2]
- [实践 3]

## 相关资源

- [NuGet 包链接]
- [GitHub 仓库]
- [官方文档]
```

---

## 快速入门模板

```markdown
---
title: [项目/功能] 快速入门
description: 5 分钟内上手 [项目/功能]
keywords: [.NET, C#, 快速入门]
---

# [项目/功能] 快速入门

## 安装

```bash
dotnet add package [包名称]
```

## 配置

```csharp
// 1. 添加服务
builder.Services.Add[功能]();

// 2. 配置选项
builder.Services.Configure<[选项类]>(options =>
{
    // 配置项
});
```

## 第一个示例

```csharp
// 完整可运行的示例代码
```

## 下一步

- [深入了解：链接到详细文档]
- [示例项目：链接到示例]
- [API 文档：链接到 API 参考]
```

---

## 前置元数据

前置元数据的标准格式和示例请参阅 [shared-patterns.md](shared-patterns.md#前置元数据模板)。

## 文件命名规范

- 使用 kebab-case：`feature-name.md`
- 避免使用中文
- 简洁明了：`user-authentication.md` 而非 `how-to-implement-user-authentication-in-aspnet-core.md`
