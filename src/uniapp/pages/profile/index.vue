<template>
	<view class="profile-page">
		<!-- 用户信息卡片 -->
		<view class="user-card">
			<view class="user-info">
				<view class="avatar-wrapper" @click="editProfile">
					<image 
						v-if="isLoggedIn" 
						:src="avatar || '/static/default-avatar.png'" 
						mode="aspectFill"
						class="avatar"
					></image>
					<uni-icons v-else type="person" size="60" color="#FFFFFF"></uni-icons>
				</view>
				<view class="user-detail">
					<text v-if="isLoggedIn" class="user-name">{{ nickname || '用户' }}</text>
					<text v-else class="user-name" @click="goLogin">点击登录</text>
					<text class="user-id" v-if="isLoggedIn">ID: {{ userId }}</text>
				</view>
			</view>
			<view class="credit-info">
				<view class="credit-item" @click="goPayment">
					<text class="credit-num">{{ balance }}</text>
					<text class="credit-label">余额(次)</text>
				</view>
				<view class="credit-divider"></view>
				<view class="credit-item">
					<text class="credit-num">{{ freeTimes }}</text>
					<text class="credit-label">免费次数</text>
				</view>
			</view>
		</view>

		<!-- 功能列表 -->
		<view class="menu-section">
			<view class="menu-item" @click="goMedicalRecord">
				<uni-icons type="contact" size="24" color="#007AFF"></uni-icons>
				<text class="menu-text">健康档案</text>
				<uni-icons type="right" size="18" color="#CCCCCC"></uni-icons>
			</view>
			<view class="menu-item" @click="goReports">
				<uni-icons type="wallet" size="24" color="#007AFF"></uni-icons>
				<text class="menu-text">历史报告</text>
				<uni-icons type="right" size="18" color="#CCCCCC"></uni-icons>
			</view>
			<view class="menu-item" @click="goPaymentHistory">
				<uni-icons type="shop" size="24" color="#007AFF"></uni-icons>
				<text class="menu-text">充值记录</text>
				<uni-icons type="right" size="18" color="#CCCCCC"></uni-icons>
			</view>
		</view>

		<view class="menu-section">
			<view class="menu-item" @click="goSettings">
				<uni-icons type="settings" size="24" color="#007AFF"></uni-icons>
				<text class="menu-text">设置</text>
				<uni-icons type="right" size="18" color="#CCCCCC"></uni-icons>
			</view>
			<view class="menu-item" @click="goAbout">
				<uni-icons type="info" size="24" color="#007AFF"></uni-icons>
				<text class="menu-text">关于</text>
				<uni-icons type="right" size="18" color="#CCCCCC"></uni-icons>
			</view>
		</view>

		<!-- 退出登录 -->
		<view v-if="isLoggedIn" class="logout-section">
			<button class="logout-btn" @click="handleLogout">
				退出登录
			</button>
		</view>
	</view>
</template>

<script>
export default {
	computed: {
		isLoggedIn() {
			return this.$store.getters['user/isLoggedIn']
		},
		userInfo() {
			return this.$store.state.user.userInfo || {}
		},
		nickname() {
			return this.$store.getters['user/nickname']
		},
		avatar() {
			return this.$store.getters['user/avatar']
		},
		userId() {
			return this.$store.getters['user/userId']
		},
		balance() {
			return this.$store.state.user.balance || 0
		},
		freeTimes() {
			return this.$store.state.user.freeTimes || 0
		}
	},
	onShow() {
		if (this.isLoggedIn) {
			this.loadAccountInfo()
		}
	},
	methods: {
		goLogin() {
			uni.navigateTo({ url: '/pages/auth/login' })
		},

		editProfile() {
			if (!this.isLoggedIn) {
				this.goLogin()
				return
			}
			uni.navigateTo({ url: '/pages/profile/edit' })
		},

		async loadAccountInfo() {
			try {
				const { balance, freeTimes } = await this.$store.dispatch('user/loadAccountInfo')
				this.$store.dispatch('user/updateBalance', balance)
				this.$store.dispatch('user/updateFreeTimes', freeTimes)
			} catch (e) {
				console.error('Load account info failed:', e)
			}
		},

		goMedicalRecord() {
			if (!this.isLoggedIn) {
				this.goLogin()
				return
			}
			uni.navigateTo({ url: '/pages/profile/medical-record' })
		},

		goReports() {
			uni.switchTab({ url: '/pages/report/list' })
		},

		goPayment() {
			if (!this.isLoggedIn) {
				this.goLogin()
				return
			}
			uni.navigateTo({ url: '/pages/payment/index' })
		},

		goPaymentHistory() {
			if (!this.isLoggedIn) {
				this.goLogin()
				return
			}
			uni.navigateTo({ url: '/pages/payment/history' })
		},

		goSettings() {
			uni.navigateTo({ url: '/pages/profile/settings' })
		},

		goAbout() {
			uni.showModal({
				title: '关于 MediScan',
				content: 'MediScan v1.0.0\n\nAI 智能医疗影像诊断助手\n为您提供专业的影像分析服务',
				showCancel: false
			})
		},

		handleLogout() {
			uni.showModal({
				title: '退出登录',
				content: '确定要退出登录吗？',
				success: (res) => {
					if (res.confirm) {
						this.$store.dispatch('user/logout')
						uni.reLaunch({ url: '/pages/auth/login' })
					}
				}
			})
		}
	}
}
</script>

<style lang="scss" scoped>
$primary-color: #007AFF;
$primary-dark: #0056B3;
$teal-color: #00BFA5;
$bg-color: #F5F7FA;
$card-bg: #FFFFFF;
$text-primary: #1A1A1A;
$text-secondary: #666666;
$text-muted: #999999;

.profile-page {
	min-height: 100vh;
	background: $bg-color;
	padding: 24rpx;
}

.user-card {
	background: linear-gradient(135deg, $primary-color 0%, $primary-dark 100%);
	border-radius: 24rpx;
	padding: 40rpx 32rpx;
	margin-bottom: 24rpx;

	.user-info {
		display: flex;
		align-items: center;
		margin-bottom: 32rpx;

		.avatar-wrapper {
			width: 120rpx;
			height: 120rpx;
			border-radius: 50%;
			background: rgba(255, 255, 255, 0.2);
			display: flex;
			align-items: center;
			justify-content: center;
			border: 4rpx solid rgba(255, 255, 255, 0.3);

			.avatar {
				width: 100%;
				height: 100%;
				border-radius: 50%;
			}
		}

		.user-detail {
			margin-left: 24rpx;

			.user-name {
				font-size: 36rpx;
				font-weight: 600;
				color: #FFFFFF;
				display: block;
				margin-bottom: 8rpx;
			}

			.user-id {
				font-size: 24rpx;
				color: rgba(255, 255, 255, 0.7);
			}
		}
	}

	.credit-info {
		display: flex;
		background: rgba(255, 255, 255, 0.15);
		border-radius: 16rpx;
		padding: 24rpx;

		.credit-item {
			flex: 1;
			display: flex;
			flex-direction: column;
			align-items: center;

			.credit-num {
				font-size: 48rpx;
				font-weight: 700;
				color: #FFFFFF;
			}

			.credit-label {
				font-size: 24rpx;
				color: rgba(255, 255, 255, 0.85);
				margin-top: 8rpx;
			}
		}

		.credit-divider {
			width: 1px;
			background: rgba(255, 255, 255, 0.25);
			margin: 0 24rpx;
		}
	}
}

.menu-section {
	background: $card-bg;
	border-radius: 20rpx;
	margin-bottom: 24rpx;
	overflow: hidden;

	.menu-item {
		display: flex;
		align-items: center;
		padding: 32rpx;
		border-bottom: 1px solid #F5F5F5;

		&:last-child {
			border-bottom: none;
		}

		.menu-text {
			flex: 1;
			font-size: 30rpx;
			color: $text-primary;
			margin-left: 20rpx;
		}
	}
}

.logout-section {
	margin-top: 48rpx;

	.logout-btn {
		width: 100%;
		height: 96rpx;
		background: $card-bg;
		color: #FF3B30;
		font-size: 32rpx;
		border-radius: 48rpx;
		border: none;

		&::after {
			border: none;
		}
	}
}
</style>
