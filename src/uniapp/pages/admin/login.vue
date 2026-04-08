<template>
	<view class="login-page">
		<view class="login-container">
			<view class="login-left">
				<view class="brand-section">
					<image class="logo" src="/static/logo.png" mode="aspectFit"></image>
					<text class="brand-name">MediScan</text>
					<text class="brand-desc">AI 医疗影像智能诊断平台</text>
				</view>
				<view class="feature-list">
					<view class="feature-item">
						<text class="feature-icon">✓</text>
						<text class="feature-text">智能影像分析</text>
					</view>
					<view class="feature-item">
						<text class="feature-icon">✓</text>
						<text class="feature-text">专业风险评估</text>
					</view>
					<view class="feature-item">
						<text class="feature-icon">✓</text>
						<text class="feature-text">就医辅助推荐</text>
					</view>
				</view>
			</view>

			<view class="login-right">
				<view class="login-card">
					<text class="login-title">管理员登录</text>
					<text class="login-subtitle">请输入管理员账号信息</text>

					<view class="form-group">
						<text class="form-label">管理员账号</text>
						<input class="form-input" type="text" v-model="form.username" placeholder="请输入管理员账号" />
					</view>

					<view class="form-group">
						<text class="form-label">密码</text>
						<view class="password-wrapper">
							<input class="form-input" :type="showPassword ? 'text' : 'password'" v-model="form.password"
								placeholder="请输入密码" />
							<view class="eye-btn" @click="showPassword = !showPassword">
								<uni-icons :type="showPassword ? 'eye-filled' : 'eye'" size="20"
									color="#999999"></uni-icons>
							</view>
						</view>
					</view>

					<button class="login-btn" :loading="loading" @click="handleLogin">
						登录
					</button>

					<view class="back-link" @click="goBack">
						<uni-icons type="left" size="14" color="#666666"></uni-icons>
						<text>返回用户端</text>
					</view>
				</view>
			</view>
		</view>
	</view>
</template>

<script>
import { adminApi } from '@/api/admin.js'

export default {
	data() {
		return {
			showPassword: false,
			loading: false,
			form: {
				username: '',
				password: ''
			}
		}
	},
	methods: {
		async handleLogin() {
			if (!this.form.username) {
				uni.showToast({ title: '请输入管理员账号', icon: 'none' })
				return
			}
			if (!this.form.password) {
				uni.showToast({ title: '请输入密码', icon: 'none' })
				return
			}

			this.loading = true
			try {
				const res = await adminApi.login(this.form.username, this.form.password)
				uni.setStorageSync('adminToken', res.data.token)
				uni.setStorageSync('adminInfo', res.data.admin)
				uni.showToast({ title: '登录成功', icon: 'success' })
				setTimeout(() => {
					uni.reLaunch({ url: '/pages/admin/index' })
				}, 1000)
			} catch (e) {
				uni.showToast({ title: e.message || '登录失败', icon: 'none' })
			} finally {
				this.loading = false
			}
		},

		goBack() {
			uni.reLaunch({ url: '/pages/auth/login' })
		}
	}
}
</script>

<style lang="scss" scoped>
.login-page {
	min-height: 100vh;
	background: #F5F7FA;
}

.login-container {
	display: flex;
	min-height: 100vh;
	align-items: stretch;
}

.login-left {
	flex: 0.45;
	background: linear-gradient(135deg, #007AFF 0%, #0056CC 100%);
	display: flex;
	flex-direction: column;
	justify-content: center;
	align-items: center;
	padding: 60rpx;
	min-width: 300px;
	max-width: 400px;

	.brand-section {
		text-align: center;
		margin-bottom: 80rpx;

		.logo {
			width: 160rpx;
			height: 160rpx;
			border-radius: 32rpx;
			margin-bottom: 24rpx;
		}

		.brand-name {
			display: block;
			font-size: 56rpx;
			font-weight: 700;
			color: #FFFFFF;
			margin-bottom: 12rpx;
		}

		.brand-desc {
			font-size: 28rpx;
			color: rgba(255, 255, 255, 0.8);
		}
	}

	.feature-list {
		width: 100%;
		max-width: 400rpx;

		.feature-item {
			display: flex;
			align-items: center;
			padding: 24rpx 0;

			.feature-icon {
				width: 48rpx;
				height: 48rpx;
				background: rgba(255, 255, 255, 0.2);
				border-radius: 50%;
				display: flex;
				align-items: center;
				justify-content: center;
				color: #FFFFFF;
				font-size: 24rpx;
				margin-right: 20rpx;
			}

			.feature-text {
				font-size: 30rpx;
				color: #FFFFFF;
			}
		}
	}
}

.login-right {
	flex: 1;
	display: flex;
	align-items: center;
	justify-content: center;
	padding: 40rpx 60rpx;
}

.login-card {
	width: 100%;
	max-width: 420px;
	background: #FFFFFF;
	border-radius: 24rpx;
	padding: 60rpx;
	box-shadow: 0 8rpx 32rpx rgba(0, 0, 0, 0.08);

	.login-title {
		display: block;
		font-size: 40rpx;
		font-weight: 600;
		color: #1A1A1A;
		margin-bottom: 12rpx;
	}

	.login-subtitle {
		display: block;
		font-size: 26rpx;
		color: #666666;
		margin-bottom: 48rpx;
	}

	.form-group {
		margin-bottom: 32rpx;

		.form-label {
			display: block;
			font-size: 28rpx;
			color: #333333;
			margin-bottom: 12rpx;
		}

		.form-input {
			width: 100%;
			height: 88rpx;
			background: #F5F7FA;
			border-radius: 16rpx;
			padding: 0 24rpx;
			font-size: 28rpx;
			color: #333333;

			&::placeholder {
				color: #999999;
			}
		}

		.password-wrapper {
			position: relative;
		}

		.password-wrapper .form-input {
			padding-right: 80rpx;
		}

		.password-wrapper .eye-btn {
			position: absolute;
			right: 24rpx;
			top: 50%;
			transform: translateY(-50%);
			padding: 10rpx;
		}
	}

	.login-btn {
		width: 100%;
		height: 88rpx;
		background: linear-gradient(135deg, #007AFF 0%, #0056CC 100%);
		color: #FFFFFF;
		font-size: 32rpx;
		font-weight: 600;
		border-radius: 44rpx;
		border: none;
		margin-top: 16rpx;

		&::after {
			border: none;
		}
	}

	.back-link {
		display: flex;
		align-items: center;
		justify-content: center;
		margin-top: 32rpx;

		text {
			font-size: 26rpx;
			color: #666666;
			margin-left: 8rpx;
		}
	}
}

@media (max-width: 768px) {
	.login-container {
		flex-direction: column;
	}

	.login-left {
		flex: none;
		padding: 80rpx 40rpx;

		.brand-section {
			margin-bottom: 40rpx;

			.logo {
				width: 120rpx;
				height: 120rpx;
			}

			.brand-name {
				font-size: 40rpx;
			}
		}

		.feature-list {
			display: none;
		}
	}

	.login-right {
		width: 100%;
		padding: 40rpx;
	}
}
</style>
