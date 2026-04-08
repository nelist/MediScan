# MediScan 智医扫

基于 AI 人工智能的医疗影像智能诊断辅助工具，为用户提供 CT/X光/B超 等医学影像的 AI 分析服务。

## 项目介绍

MediScan 是一款跨平台的医疗影像智能诊断应用，采用 uni-app 框架开发，支持 H5、微信小程序、iOS/Android App 多端运行。

### 核心功能

- 🤖 **AI 智能分析**: 支持 CT、X光、B超 等影像的智能识别与风险评估
- 📱 **多端支持**: H5、小程序、App 一套代码多端运行
- 🏥 **就医辅助**: 智能推荐科室和医院
- 📊 **报告管理**: 历史报告查看、导出、分享
- 💳 **充值支付**: 多种支付方式（微信、支付宝等）
- ⚙️ **个人中心**: 健康档案、隐私设置

### 技术栈

- **前端**: uni-app (Vue 3) + SCSS
- **后端**: .NET 8 + SQLite
- **AI**: Python (预留接口)
- **存储**: Supabase (预留)

## 项目结构

```
MediScan/
├── src/                    # 源码目录
│   ├── uniapp/             # 前端 (uni-app + Vue 3)
│   │   ├── pages/         # 页面
│   │   ├── components/    # 组件
│   │   ├── api/           # API 封装
│   │   ├── utils/         # 工具
│   │   ├── store/         # 状态管理
│   │   ├── static/        # 静态资源
│   │   ├── locale/        # 国际化
│   │   └── uni_modules/  # uni-ui 组件
│   │
│   ├── api/               # 后端 (.NET 8)
│   │   └── net8/          # API 服务
│   │       ├── Controllers/  # 控制器
│   │       ├── Services/    # 业务服务
│   │       ├── DTOs/        # 数据传输对象
│   │       ├── Models/      # 数据模型
│   │       ├── Middleware/  # 中间件
│   │       └── sql/         # 数据库脚本
│   │
│   └── docs/              # 文档
├── package.json           # npm 配置
├── README.md              # 项目说明
├── LICENSE                # MIT 协议
└── .gitignore            # Git 忽略
```

## 快速开始

### 前端运行

```bash
# 安装依赖
npm install

# H5 开发
npm run dev:h5

# 微信小程序
npm run dev:mp-weixin
```

### 后端运行

```bash
cd src/api/net8

# 运行
dotnet run
```
MediScan/
├── src/                    # 源码目录
│   ├── uniapp/             # 前端 (uni-app)
│   │   ├── pages/         # 页面
│   │   ├── components/   # 组件
│   │   ├── api/          # API 封装
│   │   ├── utils/        # 工具
│   │   ├── store/        # 状态管理
│   │   ├── static/       # 静态资源
│   │   └── uni_modules/  # uni-ui 组件
│   │
│   ├── api/               # 后端 (.NET 8)
│   │   ├── Controllers/  # 控制器
│   │   ├── Services/     # 业务服务
│   │   ├── DTOs/         # 数据传输对象
│   │   ├── Models/       # 数据模型
│   │   ├── Middleware/   # 中间件
│   │   └── sql/          # 数据库脚本
│   │
│   └── docs/              # 文档
├── package.json           # npm 配置
├── README.md              # 项目说明
├── LICENSE                # MIT 协议
└── .gitignore            # Git 忽略
```

## 快速开始

### 前置要求

- Node.js >= 18.0.0
- HBuilderX (推荐) 或 VS Code

### 安装依赖

```bash
npm install
```

### 开发模式

```bash
# H5 开发
npm run dev:h5

# 微信小程序
npm run dev:mp-weixin
```

### 构建生产

```bash
# H5 构建
npm run build:h5

# 微信小程序构建
npm run build:mp-weixin
```

## 管理后台

访问 `/pages/admin/login` 进入管理后台。

功能模块：
- 📊 数据概览：统计卡片、报告趋势
- 👥 用户管理：用户列表、封禁/解封、删除
- 📄 报告管理：报告列表、查看详情、删除
- 💰 套餐管理：套餐 CRUD、启用/禁用
- 📈 充值记录：充值订单查询
- ⚙️ 系统配置：免费次数等配置

## API 接口

| 模块 | 接口 | 说明 |
|------|------|------|
| 认证 | `/api/auth/*` | 登录、注册、验证码 |
| 分析 | `/api/analysis/*` | 开始分析、进度、结果 |
| 报告 | `/api/report/*` | 报告列表、详情、导出 |
| 支付 | `/api/payment/*` | 充值、支付回调 |
| 管理 | `/api/admin/*` | 后台管理接口 |

## 配置说明

### pages.json
页面路由配置

### manifest.json
应用配置（AppID、权限等）

### utils/config.js
API 地址等配置

## 开源协议

MIT License - 查看 [LICENSE](LICENSE) 文件

## 注意事项

⚠️ AI 分析结果仅供参考，不替代专业医生诊断
⚠️ 请在合法合规范围内使用本项目