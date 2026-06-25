---
name: dotnet-tech-docs
description: 为 .NET 项目创建高质量技术文档的专业指南。用于 Claude 需要编写或更新 C#/.NET 相关技术文档时，包括教程、指南、API 文档和代码示例。触发场景：(1) 创建新的 .NET 技术文档，(2) 更新现有文档，(3) 为 .NET 代码生成配套文档，(4) 审查文档规范性。
---

# .NET 技术文档编写指南

## 快速开始

### 创建新文档

1. 检查是否已有相关文档（避免重复创建）
2. 确定文档类型和存放位置
3. 使用适当模板
4. 添加前置元数据

### 更新现有文档

1. 检索现有文档
2. 评估需要更新的内容
3. 保持文档与代码同步
4. 更新前置元数据

## 文档结构规范

### 文件位置

- 文档目录：`docs/src/content/docs/`
- 配置文件：`docs/astro.config`
- 格式：`.md` 或 `.mdx`

### 页面结构

- 每个页面使用 H1（`#`）作为主标题
- 遵循逻辑递进结构：概述 → 基础 → 进阶 → 示例
- 提供具体应用场景的代码示例
- 关键章节标注"应做"与"禁忌"

## 文档模板

使用 `assets/templates/` 目录中的标准模板文件：

- **教程/指南**: [tutorial-template.md](../assets/templates/tutorial-template.md)
- **API 参考**: [api-reference-template.md](../assets/templates/api-reference-template.md)

详细的模板说明和更多模板类型请参阅 [templates.md](references/templates.md)。

## 最佳实践

详细的最佳实践请参阅 [best-practices.md](references/best-practices.md)，要点包括：

- 代码示例应完整可运行，包含 `using` 语句、错误处理和注释
- 随代码变更同步更新文档，记录版本变更
- 使用统一的前置元数据格式（见 [shared-patterns.md](references/shared-patterns.md#前置元数据模板)）

## 质量检查清单

- [ ] 文档结构清晰，逻辑递进
- [ ] 包含完整的前置元数据
- [ ] 代码示例完整可运行
- [ ] 避免冗长的项目符号列表
- [ ] 使用简洁明了的语言
- [ ] 标注安全/性能相关的注意事项

## 参考资源

- 详细模板：见 [templates.md](references/templates.md)
- 最佳实践：见 [best-practices.md](references/best-practices.md)
- 代码示例：见 [examples.md](references/examples.md)
- 共享模式：见 [shared-patterns.md](references/shared-patterns.md)
