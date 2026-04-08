# 贡献指南

欢迎参与 MediScan 项目的开发！

## 如何贡献

### 1. 报告问题

如果你发现 bug 或有功能建议，请提交 Issue：
- 描述清晰的问题或建议
- 提供复现步骤（如适用）
- 说明环境信息

### 2. 提交代码

1. Fork 本仓库
2. 创建特性分支: `git checkout -b feature/xxx`
3. 进行开发并提交: `git commit -m 'feat: 添加xxx功能'`
4. 推送分支: `git push origin feature/xxx`
5. 提交 Pull Request

### 3. 代码规范

#### 前端规范 (uni-app/Vue)

- 使用 Vue 3 Composition API
- 组件命名: PascalCase (如 `MsButton.vue`)
- 方法命名: camelCase (如 `fetchData`)
- CSS 类名: kebab-case (如 `.user-card`)
- 缩进: Tab

#### 后端规范 (.NET)

- 遵循 C# 编码规范
- 使用有意义的命名
- 添加必要的注释

### 4. 提交信息规范

```
feat: 新功能
fix: 修复问题
docs: 文档更新
style: 代码格式
refactor: 重构
test: 测试相关
chore: 构建/工具
```

示例:
- `feat: 添加用户注册功能`
- `fix: 修复登录页样式问题`

## 开发流程

1. **需求讨论**: 在 Issue 中讨论功能设计
2. **开发实现**: 本地开发测试
3. **代码审查**: PR 需要至少一人 review
4. **合并上线**: 通过后合并到主分支

## 联系方式

- 问题反馈: GitHub Issues
- 技术交流: 欢迎提交 PR

## 感谢贡献

感谢所有参与项目开发的贡献者！