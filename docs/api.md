# API 接口文档

## 基础信息

- **Base URL**: `http://localhost:5000`
- **Content-Type**: `application/json`
- **认证方式**: Bearer Token

## 认证模块

### 发送手机验证码

```
POST /api/auth/sendPhoneCode
```

**请求参数:**
```json
{
  "phone": "13800138000"
}
```

**响应:**
```json
{
  "code": 200,
  "message": "验证码已发送"
}
```

### 手机号登录

```
POST /api/auth/phoneLogin
```

**请求参数:**
```json
{
  "phone": "13800138000",
  "code": "123456"
}
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "userInfo": {
      "id": 1,
      "nickname": "用户",
      "phone": "13800138000"
    }
  }
}
```

### 用户注册

```
POST /api/auth/register/email
```

**请求参数:**
```json
{
  "email": "user@example.com",
  "password": "password123",
  "code": "123456"
}
```

### 邮箱登录

```
POST /api/auth/login/email
```

**请求参数:**
```json
{
  "email": "user@example.com",
  "password": "password123"
}
```

## 用户模块

### 获取用户信息

```
GET /api/auth/userInfo
```

**Headers:**
```
Authorization: Bearer {token}
```

### 获取账户信息

```
GET /api/auth/accountInfo
```

## 影像分析模块

### 开始分析

```
POST /api/analysis/start
```

**请求参数:**
```json
{
  "imageUrl": "https://xxx.com/image.jpg",
  "imageType": "CT",  // CT, X光, B超
  "description": "胸部CT"
}
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "analysisId": "abc123",
    "status": "pending"
  }
}
```

### 获取分析进度

```
GET /api/analysis/progress/{id}
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "id": "abc123",
    "status": "processing",  // pending, processing, completed, failed
    "progress": 50
  }
}
```

### 获取分析结果

```
GET /api/analysis/result/{id}
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "id": "abc123",
    "diagnosis": "双肺纹理清晰，未见明显异常密度影",
    "riskLevel": 0,  // 0: 低风险, 1: 中风险, 2: 高风险
    "suggestion": "建议定期体检",
    "createTime": "2024-01-01 12:00:00"
  }
}
```

### 分析历史

```
GET /api/analysis/history
```

**Query 参数:**
- `page`: 页码
- `limit`: 每页数量

## 报告模块

### 报告列表

```
GET /api/report/list
```

**Query 参数:**
- `page`: 页码
- `limit`: 每页数量

### 报告详情

```
GET /api/report/{id}
```

### 导出报告

```
POST /api/report/export/{id}
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "pdfUrl": "https://xxx.com/report.pdf"
  }
}
```

### 分享报告

```
POST /api/report/share/{id}
```

## 支付模块

### 获取套餐列表

```
GET /api/payment/packages
```

### 创建订单

```
POST /api/payment/create-order
```

**请求参数:**
```json
{
  "packageId": 1
}
```

### 微信支付

```
POST /api/payment/wechat
```

**请求参数:**
```json
{
  "orderId": "order123"
}
```

### 充值记录

```
GET /api/payment/history
```

**Query 参数:**
- `page`: 页码
- `limit`: 每页数量
- `status`: 状态 (0: 待支付, 1: 已支付)

## 管理后台

### 管理员登录

```
POST /api/admin/login
```

**请求参数:**
```json
{
  "username": "admin",
  "password": "admin123"
}
```

### 仪表盘统计

```
GET /api/admin/dashboard/stats
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "totalUsers": 1000,
    "todayUsers": 10,
    "totalReports": 500,
    "todayRevenue": "1000.00",
    "weekStats": [
      { "date": "2024-01-01", "reports": 10 },
      { "date": "2024-01-02", "reports": 15 }
    ]
  }
}
```

### 用户列表

```
GET /api/admin/users
```

**Query 参数:**
- `page`: 页码
- `limit`: 每页数量
- `keyword`: 搜索关键词
- `status`: 状态 (0: 正常, 1: 封禁)

### 封禁/解封用户

```
POST /api/admin/users/{id}/ban
```

**请求参数:**
```json
{
  "banned": true
}
```

### 报告列表

```
GET /api/admin/reports
```

### 删除报告

```
POST /api/admin/reports/{id}/delete
```

### 套餐管理

```
GET /api/admin/packages
POST /api/admin/packages
POST /api/admin/packages/{id}
POST /api/admin/packages/{id}/delete
```

### 充值记录

```
GET /api/admin/recharges
```

### 系统配置

```
GET /api/admin/config
POST /api/admin/config/free-quota
```

## 错误码

| 错误码 | 说明 |
|--------|------|
| 200 | 成功 |
| 400 | 请求参数错误 |
| 401 | 未授权 |
| 403 | 禁止访问 |
| 404 | 资源不存在 |
| 500 | 服务器错误 |