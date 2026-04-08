<template>
	<view class="login-page">
		<!-- Logo 区域 -->
		<view class="header-section">
			<image class="logo" src="/static/logo.png" mode="aspectFit"></image>
			<text class="app-slogan">AI 智能医疗影像诊断</text>
		</view>

		<!-- 登录方式切换 -->
		<!-- <view class="tab-section">
			<view 
				class="tab-item" 
				:class="{ active: loginType === 'phone' }"
				@click="switchLoginType('phone')"
			>
				<text class="tab-text">手机号登录</text>
			</view>
			<view 
				class="tab-item" 
				:class="{ active: loginType === 'email' }"
				@click="switchLoginType('email')"
			>
				<text class="tab-text">邮箱登录</text>
			</view>
		</view> -->

		<!-- 手机号登录表单 (暂时隐藏) -->
		<!-- <view v-if="loginType === 'phone'" class="form-section">
			<view class="form-card">
				<view class="form-item">
					<text class="form-label">手机号码</text>
					<view class="input-wrapper">
						<text class="input-prefix">+86</text>
						<input 
							class="input-field" 
							type="number" 
							v-model="phoneForm.phone"
							placeholder="请输入手机号"
							maxlength="11"
						/>
					</view>
				</view>

				<view class="form-item">
					<text class="form-label">验证码</text>
					<view class="input-wrapper verify">
						<input 
							class="input-field" 
							type="number" 
							v-model="phoneForm.code"
							placeholder="请输入验证码"
							maxlength="6"
						/>
						<view 
							class="code-btn" 
							:class="{ disabled: phoneForm.countdown > 0 }"
							@click="sendPhoneCode"
						>
							<text v-if="phoneForm.countdown === 0">获取验证码</text>
							<text v-else>{{ phoneForm.countdown }}s</text>
						</view>
					</view>
				</view>

				<button 
					class="login-btn" 
					:class="{ disabled: !canPhoneLogin }"
					:loading="phoneLoading"
					@click="phoneLogin"
				>
					登录
				</button>
			</view>
		</view> -->

		<!-- 邮箱登录表单 -->
		<view v-if="loginType === 'email'" class="form-section">
			<view class="form-card">
				<!-- 邮箱输入 -->
				<view class="form-item">
					<text class="form-label">电子邮箱</text>
					<view class="input-wrapper">
						<input 
							class="input-field" 
							type="text" 
							v-model="emailForm.email"
							placeholder="请输入邮箱地址"
						/>
					</view>
				</view>

				<!-- 密码输入 -->
				<view class="form-item">
					<text class="form-label">密码</text>
					<view class="input-wrapper">
						<input 
							class="input-field" 
							:type="showPassword ? 'text' : 'password'"
							v-model="emailForm.password"
							placeholder="请输入密码"
						/>
						<view class="eye-btn" @click="showPassword = !showPassword">
							<uni-icons :type="showPassword ? 'eye-filled' : 'eye'" size="22" color="#999999"></uni-icons>
						</view>
					</view>
				</view>

				<!-- 忘记密码 -->
				<view class="forgot-link">
					<text @click="goForgotPassword">忘记密码？</text>
				</view>

				<!-- 登录按钮 -->
				<button 
					class="login-btn" 
					:class="{ disabled: !canEmailLogin }"
					:loading="emailLoading"
					@click="emailLogin"
				>
					登录
				</button>
			</view>
		</view>

		<!-- 分割线 -->
		<view class="divider-section">
			<view class="divider-line"></view>
			<text class="divider-text">其他登录方式</text>
			<view class="divider-line"></view>
		</view>

		<!-- 第三方登录 -->
		<view class="third-section">
			<view class="third-btn wechat" @click="wechatLogin">
				<text class="third-icon">💬</text>
				<text class="third-text">微信登录</text>
			</view>
		</view>

		<!-- 底部协议 -->
		<view class="protocol-section">
			<text class="protocol-text">
				登录即表示同意
				<text class="protocol-link" @click="openProtocol('user')">《用户协议》</text>
				和
				<text class="protocol-link" @click="openProtocol('privacy')">《隐私政策》</text>
			</text>
		</view>

		<!-- 游客入口 -->
		<view class="guest-section">
			<view class="guest-btn" @click="guestMode">
				<text>👤</text>
				<text class="guest-text">游客体验</text>
			</view>
		</view>

<!-- 注册入口 -->
<view class="register-section">
	<button class="register-btn" @click="goRegister">
		<text class="register-text">还没有账号？</text>
		<text class="register-link">立即注册</text>
	</button>
</view>
	</view>
</template>

<script>
import { authApi } from '@/api/auth.js'

export default {
	data() {
		return {
			loginType: 'email',
			phoneLoading: false,
			emailLoading: false,
			showPassword: false,
			phoneForm: {
				phone: '',
				code: '',
				countdown: 0,
				timer: null
			},
			emailForm: {
				email: '',
				password: ''
			}
		}
	},
	computed: {
		canPhoneLogin() {
			return this.phoneForm.phone.length === 11 && this.phoneForm.code.length === 6
		},
		canEmailLogin() {
			return this.emailForm.email.includes('@') && this.emailForm.password.length >= 6
		}
	},
	onUnload() {
		this.clearTimer()
	},
	methods: {
		switchLoginType(type) {
			this.loginType = type
		},

		async sendPhoneCode() {
			if (this.phoneForm.countdown > 0) return
			
			if (!this.phoneForm.phone || this.phoneForm.phone.length !== 11) {
				uni.showToast({ title: '请输入正确的手机号', icon: 'none' })
				return
			}

			try {
				await authApi.sendPhoneCode(this.phoneForm.phone)
				uni.showToast({ title: '验证码已发送', icon: 'success' })
				this.phoneForm.countdown = 60
				this.startCountdown()
			} catch (e) {
				uni.showToast({ title: e.message || '发送失败', icon: 'none' })
			}
		},

		startCountdown() {
			this.phoneForm.timer = setInterval(() => {
				this.phoneForm.countdown--
				if (this.phoneForm.countdown <= 0) {
					this.clearTimer()
				}
			}, 1000)
		},

		clearTimer() {
			if (this.phoneForm.timer) {
				clearInterval(this.phoneForm.timer)
				this.phoneForm.timer = null
			}
		},

		async phoneLogin() {
			if (!this.canPhoneLogin) return
			if (this.phoneLoading) return

			this.phoneLoading = true
			try {
				const res = await authApi.phoneLogin(this.phoneForm.phone, this.phoneForm.code)
				this.handleLoginSuccess(res)
			} catch (e) {
				uni.showToast({ title: e.message || '登录失败', icon: 'none' })
			} finally {
				this.phoneLoading = false
			}
		},

		async emailLogin() {
			if (!this.canEmailLogin) return
			if (this.emailLoading) return

			this.emailLoading = true
			try {
				const res = await authApi.emailLogin(this.emailForm.email, this.emailForm.password)
				this.handleLoginSuccess(res)
			} catch (e) {
				uni.showToast({ title: e.message || '登录失败', icon: 'none' })
			} finally {
				this.emailLoading = false
			}
		},

		async wechatLogin() {
			// #ifdef MP-WEIXIN
			uni.getUserProfile({
				desc: '用于完善用户资料',
				success: async (res) => {
					try {
						const code = await this.getWechatCode()
						const loginRes = await authApi.wechatLogin(code)
						this.handleLoginSuccess(loginRes)
					} catch (e) {
						uni.showToast({ title: e.message || '微信登录失败', icon: 'none' })
					}
				},
				fail: () => {
					uni.showToast({ title: '微信登录失败', icon: 'none' })
				}
			})
			// #endif

			// #ifdef H5
			uni.showToast({ title: '请在微信中打开使用', icon: 'none' })
			// #endif
		},

		getWechatCode() {
			return new Promise((resolve, reject) => {
				uni.login({
					provider: 'weixin',
					success: (res) => resolve(res.code),
					fail: reject
				})
			})
		},

		handleLoginSuccess(res) {
			const data = res.data
			this.$store.dispatch('user/login', {
				token: data.token,
				userInfo: data.user
			})
			this.$store.dispatch('user/updateBalance', data.user.balance)
			this.$store.dispatch('user/updateFreeTimes', data.user.freeTimes)
			uni.showToast({ title: '登录成功', icon: 'success' })
			setTimeout(() => {
				uni.reLaunch({ url: '/pages/home/index' })
			}, 1000)
		},

		guestMode() {
			this.$store.dispatch('user/guestLogin')
			uni.reLaunch({ url: '/pages/home/index' })
		},

		goRegister() {
			uni.navigateTo({ url: '/pages/auth/register' })
		},

		goForgotPassword() {
			uni.showToast({ title: '功能开发中', icon: 'none' })
		},

		openProtocol(type) {
			uni.navigateTo({ url: `/pages/common/protocol?type=${type}` })
		}
	}
}
</script>

<style lang="scss" scoped>
.login-page {
	min-height: 100vh;
	background: linear-gradient(180deg, #E8F4FF 0%, #FFFFFF 100%);
	padding: 100rpx 48rpx 48rpx;
}

// 头部 Logo
.header-section {
	display: flex;
	flex-direction: column;
	align-items: center;
	margin-bottom: 60rpx;

	.logo {
		width: 160rpx;
		height: 160rpx;
		margin-bottom: 24rpx;
		border-radius: 36rpx;
	}

	.app-name {
		font-size: 56rpx;
		font-weight: 700;
		color: #007AFF;
		margin-bottom: 12rpx;
	}

	.app-slogan {
		font-size: 28rpx;
		color: #666666;
	}
}

// Tab 切换
.tab-section {
	display: flex;
	background: #FFFFFF;
	border-radius: 20rpx;
	padding: 8rpx;
	margin-bottom: 40rpx;
	box-shadow: 0 4rpx 20rpx rgba(0, 0, 0, 0.06);

	.tab-item {
		flex: 1;
		display: flex;
		align-items: center;
		justify-content: center;
		padding: 24rpx;
		border-radius: 16rpx;
		transition: all 0.3s;

		.tab-icon {
			font-size: 36rpx;
			margin-right: 12rpx;
		}

		.tab-text {
			font-size: 30rpx;
			color: #666666;
		}

		&.active {
			background: #007AFF;

			.tab-text {
				color: #FFFFFF;
			}
		}
	}
}

// 表单区域
.form-section {
	margin-bottom: 32rpx;
}

.form-card {
	background: #FFFFFF;
	border-radius: 24rpx;
	padding: 40rpx 32rpx;
	box-shadow: 0 8rpx 32rpx rgba(0, 0, 0, 0.08);
}

.form-item {
	margin-bottom: 32rpx;

	&:last-of-type {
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

	&.verify {
		padding-right: 8rpx;
	}

	.input-prefix {
		font-size: 30rpx;
		color: #333333;
		margin-right: 16rpx;
		padding-right: 16rpx;
		border-right: 2rpx solid #E5E5E5;
	}

	.input-field {
		flex: 1;
		height: 100%;
		font-size: 30rpx;
		color: #333333;
	}

	.eye-btn {
		font-size: 36rpx;
		padding: 16rpx;
	}

	.code-btn {
		padding: 16rpx 24rpx;
		background: #007AFF;
		border-radius: 12rpx;
		font-size: 26rpx;
		color: #FFFFFF;
		white-space: nowrap;

		&.disabled {
			background: #CCCCCC;
		}
	}
}

.forgot-link {
	text-align: right;
	margin-top: 24rpx;

	text {
		font-size: 26rpx;
		color: #007AFF;
	}
}

.login-btn {
	width: 100%;
	height: 96rpx;
	background: linear-gradient(135deg, #007AFF 0%, #0056CC 100%);
	color: #FFFFFF;
	font-size: 32rpx;
	font-weight: 600;
	border-radius: 48rpx;
	border: none;
	margin-top: 40rpx;

	&.disabled {
		background: #CCCCCC;
	}

	&::after {
		border: none;
	}
}

// 分割线
.divider-section {
	display: flex;
	align-items: center;
	margin: 48rpx 0;

	.divider-line {
		flex: 1;
		height: 1px;
		background: #E5E5E5;
	}

	.divider-text {
		padding: 0 24rpx;
		font-size: 24rpx;
		color: #999999;
	}
}

// 第三方登录
.third-section {
	display: flex;
	justify-content: center;
	margin-bottom: 40rpx;

	.third-btn {
		display: flex;
		align-items: center;
		justify-content: center;
		padding: 24rpx 60rpx;
		background: #FFFFFF;
		border-radius: 60rpx;
		box-shadow: 0 4rpx 16rpx rgba(0, 0, 0, 0.06);

		.third-icon {
			font-size: 48rpx;
			margin-right: 16rpx;
		}

		.third-text {
			font-size: 28rpx;
			color: #333333;
			font-weight: 500;
		}
	}
}

// 协议
.protocol-section {
	text-align: center;
	margin-bottom: 32rpx;

	.protocol-text {
		font-size: 24rpx;
		color: #999999;
		line-height: 1.6;
	}

	.protocol-link {
		color: #007AFF;
	}
}

// 游客入口
.guest-section {
	display: flex;
	justify-content: center;

	.guest-btn {
		display: flex;
		align-items: center;
		padding: 16rpx 32rpx;
		font-size: 26rpx;
		color: #999999;
		background: transparent;

		.guest-text {
			margin-left: 8rpx;
		}
	}
}

// 注册入口
.register-section {
	display: flex;
	justify-content: center;
	margin-top: 24rpx;

	.register-btn {
		display: flex;
		align-items: center;
		padding: 16rpx 32rpx;
		background: rgba(0, 122, 255, 0.08);
		border-radius: 40rpx;
		border: none;

		&::after {
			border: none;
		}

		.register-text {
			font-size: 28rpx;
			color: #666666;
		}

		.register-link {
			font-size: 28rpx;
			color: #007AFF;
			font-weight: 600;
			margin-left: 8rpx;
		}
	}
}
</style>
