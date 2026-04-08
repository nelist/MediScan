# 数据库设计

## 数据库概述

- **类型**: SQLite
- **文件**: `backend/mediscan.db`
- **脚本位置**: `backend/sql/schema.sql`

## 数据表

### Users (用户表)

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INTEGER | 主键，自增 |
| phone | TEXT | 手机号，唯一 |
| email | TEXT | 邮箱，唯一 |
| password | TEXT | 密码（加密） |
| nickname | TEXT | 昵称 |
| avatar | TEXT | 头像URL |
| gender | INTEGER | 性别 (0:未知,1:男,2:女) |
| birthday | TEXT | 生日 |
| balance | INTEGER | 余额（次数） |
| freeTimes | INTEGER | 免费次数 |
| status | INTEGER | 状态 (0:正常,1:封禁) |
| createTime | TEXT | 创建时间 |
| lastLoginTime | TEXT | 最后登录时间 |

### Analysis (分析记录表)

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INTEGER | 主键，自增 |
| userId | INTEGER | 用户ID |
| imageUrl | TEXT | 影像URL |
| imageType | TEXT | 影像类型 (CT/X光/B超) |
| status | TEXT | 状态 (pending/processing/completed/failed) |
| diagnosis | TEXT | 诊断结果 |
| riskLevel | INTEGER | 风险等级 (0/1/2) |
| suggestion | TEXT | 医疗建议 |
| createTime | TEXT | 创建时间 |

### Reports (报告表)

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INTEGER | 主键，自增 |
| userId | INTEGER | 用户ID |
| analysisId | INTEGER | 分析ID |
| diagnosis | TEXT | 诊断结果 |
| riskLevel | INTEGER | 风险等级 |
| createTime | TEXT | 创建时间 |

### Packages (套餐表)

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INTEGER | 主键，自增 |
| name | TEXT | 套餐名称 |
| count | INTEGER | 次数 |
| price | REAL | 价格 |
| originalPrice | REAL | 原价 |
| description | TEXT | 描述 |
| isActive | INTEGER | 启用状态 |
| sort | INTEGER | 排序 |
| createTime | TEXT | 创建时间 |

### Orders (订单表)

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INTEGER | 主键，自增 |
| userId | INTEGER | 用户ID |
| packageId | INTEGER | 套餐ID |
| price | REAL | 价格 |
| status | INTEGER | 状态 (0:待支付,1:已支付) |
| payTime | TEXT | 支付时间 |
| payMethod | TEXT | 支付方式 (wechat/alipay) |
| createTime | TEXT | 创建时间 |

### Config (配置表)

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INTEGER | 主键，自增 |
| key | TEXT | 键名 |
| value | TEXT | 值 |
| description | TEXT | 描述 |

### Admin (管理员表)

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INTEGER | 主键，自增 |
| username | TEXT | 用户名，唯一 |
| password | TEXT | 密码（加密） |
| role | TEXT | 角色 |
| createTime | TEXT | 创建时间 |