# MediScan 文档

## 文档目录

| 文档 | 说明 |
|------|------|
| [环境配置](env.md) | 开发环境、安装运行、构建配置 |
| [API 接口](api.md) | 所有模块的接口文档 |
| [数据库设计](database.md) | 数据表结构说明 |
| [贡献指南](contributing.md) | 如何参与项目贡献 |

## 快速链接

- **项目源码**: GitHub
- **uni-app 文档**: https://uniapp.dcloud.net.cn
- **uni-ui 组件**: https://uniapp.dcloud.net.cn/component/uniui
- **.NET 文档**: https://docs.microsoft.com/zh-cn/aspnet/core/

## 版本历史

| 版本 | 日期 | 说明 |
|------|------|------|
| 1.0.0 | 2024 | 初始版本 |

## 常见问题

### Q: 如何运行项目？

```bash
# 安装依赖
npm install

# 启动开发
npm run dev:h5
```

### Q: 后端如何启动？

```bash
cd backend
dotnet run
```

### Q: 如何配置数据库？

数据库文件位于 `backend/mediscan.db`，使用 SQLite，无需额外配置。

### Q: 支持哪些支付方式？

当前支持：
- 微信支付（国内）
- 支付宝（国内）
- PayPal（海外，预留）
- Stripe（海外，预留）