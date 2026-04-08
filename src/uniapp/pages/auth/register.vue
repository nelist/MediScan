<template>
	<view class="register-page">
		<!-- Logo 区域 -->
		<view class="header-section">
			<image class="logo" src="/static/logo.png" mode="aspectFit"></image>
			<text class="app-name">MediScan</text>
		</view>

		<!-- 标题 -->
		<view class="title-section">
			<text class="title-text">创建账户</text>
			<text class="subtitle-text">注册后即可开始使用 AI 医学影像分析服务</text>
		</view>

		<!-- 注册表单 -->
		<view class="form-section">
			<view class="form-card">
				<view class="form-item">
					<text class="form-label">电子邮箱</text>
					<view class="input-wrapper">
						<input 
							class="input-field" 
							type="text" 
							v-model="form.email"
							placeholder="请输入邮箱地址"
						/>
					</view>
				</view>

				<view class="form-item">
					<text class="form-label">密码</text>
					<view class="input-wrapper">
						<input 
							class="input-field" 
							:password="!showPassword"
							v-model="form.password"
							placeholder="请输入密码（至少6位）"
						/>
						<view class="password-toggle" @click="showPassword = !showPassword">
							<uni-icons :type="showPassword ? 'eye-filled' : 'eye'" size="22" color="#999999"></uni-icons>
						</view>
					</view>
				</view>

				<view class="form-item">
					<text class="form-label">确认密码</text>
					<view class="input-wrapper">
						<input 
							class="input-field" 
							:password="!showPassword"
							v-model="form.confirmPassword"
							placeholder="请再次输入密码"
						/>
					</view>
				</view>
			</view>
		</view>

		<!-- 注册按钮 -->
		<view class="btn-section">
			<button 
				class="register-btn" 
				:class="{ disabled: !canRegister }"
				:loading="loading"
				@click="handleRegister"
			>
				注册
			</button>
		</view>

		<!-- 协议 -->
		<view class="protocol-section">
			<text class="protocol-text">
				注册即表示同意
				<text class="protocol-link" @click="openProtocol('user')">《用户协议》</text>
				和
				<text class="protocol-link" @click="openProtocol('privacy')">《隐私政策》</text>
			</text>
		</view>

		<!-- 登录入口 -->
		<view class="login-section">
			<text class="login-text">已有账号？</text>
			<text class="login-link" @click="goLogin">立即登录</text>
		</view>
	</view>
</template>

<script>
import { authApi } from '@/api/auth.js'

export default {
	data() {
		return {
			loading: false,
			showPassword: false,
			form: {
				email: '',
				password: '',
				confirmPassword: ''
			}
		}
	},
	computed: {
		canRegister() {
			const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
			const validEmail = emailRegex.test(this.form.email)
			const validPassword = this.form.password.length >= 6
			const passwordsMatch = this.form.password === this.form.confirmPassword
			return validEmail && validPassword && passwordsMatch
		}
	},
	methods: {
		goBack() {
			uni.navigateBack()
		},

		async handleRegister() {
			if (!this.canRegister) {
				if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.form.email)) {
					uni.showToast({ title: '请输入正确的邮箱', icon: 'none' })
					return
				}
				if (this.form.password.length < 6) {
					uni.showToast({ title: '密码至少6位', icon: 'none' })
					return
				}
				if (this.form.password !== this.form.confirmPassword) {
					uni.showToast({ title: '两次密码不一致', icon: 'none' })
					return
				}
				return
			}
			
			if (this.loading) return

			this.loading = true
			try {
				const res = await authApi.emailRegister(
					this.form.email,
					this.form.password
				)
				this.handleRegisterSuccess(res)
			} catch (e) {
				uni.showToast({ title: e.message || '注册失败', icon: 'none' })
			} finally {
				this.loading = false
			}
		},

		handleRegisterSuccess(res) {
			uni.showToast({ title: res.data.message || '注册成功，请去邮箱验证', icon: 'success' })
			setTimeout(() => {
				uni.navigateBack()
			}, 1500)
		},

		goLogin() {
			uni.navigateBack()
		},

		openProtocol(type) {
			uni.navigateTo({ url: `/pages/common/protocol?type=${type}` })
		}
	}
}
</script>

<style lang="scss" scoped>
.register-page {
	min-height: 100vh;
	background: linear-gradient(180deg, #E8F4FF 0%, #FFFFFF 30%);
	padding-bottom: 48rpx;
}

.header-section {
	display: flex;
	flex-direction: column;
	align-items: center;
	padding-top: 160rpx;
	padding-bottom: 48rpx;

	.logo {
		width: 140rpx;
		height: 140rpx;
		margin-bottom: 16rpx;
		border-radius: 32rpx;
	}

	.app-name {
		font-size: 48rpx;
		font-weight: 700;
		color: #007AFF;
	}
}

.title-section {
	padding: 0 64rpx;
	margin-bottom: 48rpx;

	.title-text {
		display: block;
		font-size: 40rpx;
		font-weight: 600;
		color: #333333;
		margin-bottom: 12rpx;
	}

	.subtitle-text {
		display: block;
		font-size: 28rpx;
		color: #666666;
	}
}

.form-section {
	padding: 0 32rpx;
}

.form-card {
	background: #FFFFFF;
	border-radius: 24rpx;
	padding: 40rpx 32rpx;
	margin-bottom: 24rpx;
	box-shadow: 0 4rpx 16rpx rgba(0, 0, 0, 0.04);
}

.form-item {
	margin-bottom: 32rpx;

	&:last-child {
		margin-bottom: 0;
	}

	.form-label {
		display: block;
		font-size: 28rpx;
		color: #333333;
		font-weight: 500;
		margin-bottom: 16rpx;
	}
}

.input-wrapper {
	display: flex;
	align-items: center;
	height: 96rpx;
	background: #F8F8F8;
	border-radius: 16rpx;
	padding: 0 24rpx;

	.input-field {
		flex: 1;
		height: 100%;
		font-size: 30rpx;
		color: #333333;
	}

	.password-toggle {
		padding: 8rpx;
		font-size: 32rpx;
	}
}

.btn-section {
	padding: 32rpx 32rpx 0;
}

.register-btn {
	width: 100%;
	height: 96rpx;
	background: linear-gradient(135deg, #007AFF 0%, #0056CC 100%);
	color: #FFFFFF;
	font-size: 32rpx;
	font-weight: 600;
	border-radius: 48rpx;
	border: none;

	&.disabled {
		background: #CCCCCC;
	}

	&::after {
		border: none;
	}
}

.protocol-section {
	padding: 32rpx 32rpx 0;
	text-align: center;

	.protocol-text {
		font-size: 24rpx;
		color: #999999;
		line-height: 1.6;
	}

	.protocol-link {
		color: #007AFF;
	}
}

.login-section {
	display: flex;
	justify-content: center;
	align-items: center;
	margin-top: 32rpx;

	.login-text {
		font-size: 28rpx;
		color: #999999;
	}

	.login-link {
		font-size: 28rpx;
		color: #007AFF;
		font-weight: 500;
		margin-left: 8rpx;
	}
}
</style>
