# 环境配置

## 开发环境

- **Node.js**: >= 18.0.0
- **npm**: >= 9.0.0
- **.NET**: 8.0
- **数据库**: SQLite 3

## 环境变量

前端配置在 `utils/config.js`:

```javascript
// API 基础地址
const BASE_URL = 'http://localhost:5000'

// 静态资源地址
const STATIC_URL = 'http://localhost:5000/static'
```

后端配置在 `backend/Program.cs`:

```csharp
// 数据库连接
"Data Source=mediscan.db"

// 端口
app.Urls.Add("http://localhost:5000");
```

## 运行配置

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
cd backend

# 运行
dotnet run

# 发布
dotnet publish -c Release
```

## 构建配置

### H5 构建

```bash
npm run build:h5
```

产物在 `dist/build/h5`

### 小程序构建

```bash
npm run build:mp-weixin
```

产物在 `dist/build/mp-weixin`