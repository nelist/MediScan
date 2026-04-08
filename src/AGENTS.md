# MediScan Agent Guidelines

MediScan 是一款基于 AI 人工智能的医疗影像智能诊断辅助工具，为用户提供医疗影像（CT/X光/B超）的智能分析服务。

---

## 项目信息

- **项目类型**: uni-app (Vue 3) 跨平台应用
- **后端**: .NET
- **目标平台**: H5 + 微信小程序 + iOS/Android App
- **国际化**: 中英双语（预留扩展架构）

---

## 项目结构

```
MediScan/
├── pages/                    # 页面
│   ├── auth/                 # 认证模块
│   │   ├── login.vue         # 登录页
│   │   └── register.vue      # 注册页
│   ├── home/                 # 首页
│   ├── upload/               # 上传模块
│   ├── analysis/             # AI 分析
│   ├── report/               # 报告模块
│   ├── medical/              # 就医辅助
│   ├── profile/              # 个人中心
│   ├── payment/              # 支付模块
│   ├── common/               # 公共页面
│   └── admin/                # 后台管理
├── components/               # 组件库
│   ├── common/               # 通用组件
│   ├── upload/              # 上传组件
│   ├── report/              # 报告组件
│   └── medical/             # 医疗组件
├── utils/                    # 工具函数
│   └── request.js           # API 请求封装
├── api/                      # API 接口
│   ├── auth.js              # 认证接口
│   ├── upload.js            # 上传接口
│   ├── analysis.js          # 分析接口
│   ├── report.js            # 报告接口
│   ├── payment.js           # 支付接口
│   ├── medical.js           # 医疗接口
│   └── config.js            # 配置接口
├── store/                    # Vuex 状态管理
│   ├── index.js             # Store 入口
│   ├── user.js              # 用户状态
│   ├── settings.js          # 设置状态
│   └── analysis.js          # 分析状态
├── locale/                   # 国际化语言包
│   ├── index.js             # i18n 配置
│   ├── zh-CN.js             # 中文
│   └── en-US.js             # 英文
└── static/                   # 静态资源
```

---

## 核心功能模块

| 模块 | 页面 | 功能 |
|------|------|------|
| 认证 | 登录、注册、协议 | 手机号/邮箱/微信登录、游客模式 |
| 上传 | 拍照/相册/文件上传 | CT/X光/B超/诊断书、智能裁剪 |
| AI 分析 | 分析进度、结果展示 | 影像识别、风险评估、报告生成 |
| 报告 | 列表、详情、导出 | 历史报告、PDF 导出、分享 |
| 就医 | 科室推荐、医院列表 | 智能推荐、导航 |
| 支付 | 余额、充值、记录 | 微信/支付宝/PayPal/Stripe |
| 个人中心 | 档案、设置 | 医疗档案、隐私设置 |
| 后台 | 仪表盘、用户、配置 | Admin 管理后台 |

---

## 开发命令

```bash
# 安装依赖
npm install

# 开发模式
npm run dev:h5        # H5 开发
npm run dev:mp-weixin # 微信小程序

# 构建生产版本
npm run build:h5
npm run build:mp-weixin

# 运行单个测试
npx vitest run src/tests/specific.test.js
npx jest --testPathPattern="specific.test"
```

---

## 代码规范

### Vue 组件结构

```vue
<template>
	<view class="page-name">
		<!-- Tab 缩进的子元素 -->
	</view>
</template>

<script>
export default {
	components: {},
	data() {
		return {}
	},
	computed: {},
	onLoad() {},
	methods: {}
}
</script>

<style lang="scss" scoped>
.page-name {
	/* Tab 缩进的 SCSS */
}
</style>
```

### 命名规范

| 类型 | 规范 | 示例 |
|------|------|------|
| 页面 | kebab-case | `report-detail.vue` |
| 组件 | PascalCase | `MsRiskBadge.vue` |
| 方法 | camelCase | `fetchUserData()` |
| CSS 类 | kebab-case | `.user-card` |
| 常量 | SCREAMING_SNAKE | `MAX_RETRY_COUNT` |

### 缩进
- **使用 Tab 缩进**（uni-app 规范）

---

## API 接口设计

### 认证模块 `/api/auth/*`
```javascript
POST /api/auth/sendPhoneCode    // 发送手机验证码
POST /api/auth/phoneLogin       // 手机号登录
POST /api/auth/sendEmailCode    // 发送邮箱验证码
POST /api/auth/register/email   // 邮箱注册
POST /api/auth/login/email      // 邮箱登录
POST /api/auth/login/wechat     // 微信登录
GET  /api/auth/userInfo        // 获取用户信息
GET  /api/auth/accountInfo     // 获取余额/次数
```

### AI 分析 `/api/analysis/*`
```javascript
POST /api/analysis/start        // 开始分析
GET  /api/analysis/progress/:id // 分析进度
GET  /api/analysis/result/:id   // 分析结果
GET  /api/analysis/history      // 分析历史
```

### 报告 `/api/report/*`
```javascript
GET  /api/report/list           // 报告列表
GET  /api/report/:id           // 报告详情
POST /api/report/export/:id     // 导出 PDF
POST /api/report/share/:id     // 生成分享链接
```

### 支付 `/api/payment/*`
```javascript
GET  /api/payment/balance       // 获取余额
GET  /api/payment/packages     // 充值套餐
POST /api/payment/create-order  // 创建订单
POST /api/payment/wechat        // 微信支付
POST /api/payment/alipay        // 支付宝
POST /api/payment/paypal       // PayPal
POST /api/payment/stripe       // Stripe
GET  /api/payment/history      // 充值记录
```

### 配置 `/api/config/*`
```javascript
GET  /api/config/free-quota     // 免费次数配置
GET  /api/config/packages       // 套餐配置
GET  /api/config/system         // 系统配置
```

---

## 状态管理 (Vuex)

```javascript
// store/user.js
{
	namespaced: true,
	state: {
		userInfo: null,
		token: '',
		isGuest: false,
		balance: 0,
		freeTimes: 0
	},
	getters: {
		isLoggedIn: state => !!state.token,
		hasEnoughBalance: state => state.balance > 0 || state.freeTimes > 0
	},
	actions: {
		login({ commit }, { token, userInfo }) {},
		logout({ commit }) {},
		consumeCredit({ commit, state }) {}
	}
}
```

---

## 国际化 (vue-i18n)

```javascript
// 使用
this.$t('auth.login')        // 登录
this.$t('home.remainingTimes') // 剩余次数

// 语言切换
uni.setStorageSync('locale', 'zh-CN')  // 中文
uni.setStorageSync('locale', 'en-US')  // 英文
```

---

## uni-app 特定规范

### 页面生命周期
```javascript
onLoad(options)     // 页面加载
onShow()           // 页面显示
onReady()          // 首次渲染完成
onHide()           // 页面隐藏
onUnload()         // 页面卸载
```

### 平台检测
```javascript
// #ifdef MP-WEIXIN
// 微信小程序代码
// #endif

// #ifdef H5
// H5 代码
// #endif
```

### 导航
```javascript
uni.navigateTo({ url: '/pages/detail?id=1' })
uni.switchTab({ url: '/pages/home/index' })
uni.reLaunch({ url: '/pages/home/index' })
```

---

## 支付集成

### 国内支付
- 微信支付 (`wxpay`)
- 支付宝 (`alipay`)

### 海外支付（预留）
- PayPal
- Stripe (信用卡)

### 支付流程
```
创建订单 → 选择支付方式 → 调起支付 → 支付回调 → 更新余额
```

---

## 数据安全

- 所有敏感数据加密传输 (HTTPS)
- 用户隐私数据加密存储
- 医疗影像数据隔离存储
- 符合医疗数据合规要求

---

## 最佳实践

1. **始终处理 loading 和 error 状态**
2. **使用 try/catch 处理异步操作**
3. **组件使用 scoped 样式**
4. **使用 rpx 单位实现响应式**
5. **游客模式下限制部分功能**
6. **敏感信息不上传到前端**

---

## 注意事项

- AI 分析结果仅供参考，不替代医生诊断
- 用户需同意相关协议后才能使用服务
- 充值金额支持后台动态配置
- 免费次数、套餐价格可由管理员配置
- 支持多语言切换（跟随系统+手动）
