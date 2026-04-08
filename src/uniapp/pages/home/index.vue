<template>
	<view class="home-page">
		<!-- 顶部用户信息 -->
		<view class="header-section">
			<view class="user-info">
				<view class="user-avatar" @click="goProfile">
					<image 
						v-if="isLoggedIn" 
						:src="userInfo.avatar || '/static/default-avatar.png'" 
						mode="aspectFill"
					></image>
					<uni-icons v-else type="person" size="48" color="#007AFF"></uni-icons>
				</view>
				<view class="user-detail">
					<text v-if="isLoggedIn" class="user-name">{{ nickname || '用户' }}</text>
					<text v-else class="user-name" @click="goLogin">点击登录</text>
					<text class="user-tip">AI 智能医疗影像诊断</text>
				</view>
			</view>
		</view>

		<!-- 次数卡片 -->
		<view class="credit-card" @click="goPayment">
			<view class="credit-content">
				<view class="credit-info">
					<text class="credit-label">剩余分析次数</text>
					<view class="credit-value">
						<text class="credit-num">{{ isLoggedIn ? (balance + freeTimes) : 0 }}</text>
						<text class="credit-unit">次</text>
					</view>
				</view>
			</view>
			<view v-if="isLoggedIn && (balance + freeTimes) <= 0" class="recharge-btn">
				<text>立即充值</text>
			</view>
			<view v-else-if="!isLoggedIn" class="recharge-btn">
				<text>登录获取次数</text>
			</view>
		</view>

		<!-- 主功能入口 -->
		<view class="main-functions">
			<view class="function-item primary" @click="quickUpload">
				<view class="function-main">
					<uni-icons type="scan" size="32" color="#FFFFFF"></uni-icons>
					<view class="function-text">
						<text class="function-name">快速分析</text>
						<text class="function-desc">上传 CT / X光 / B超 影像</text>
					</view>
				</view>
				<uni-icons type="right" size="20" color="rgba(255,255,255,0.7)"></uni-icons>
			</view>
		</view>

		<!-- 功能列表 -->
		<view class="function-list">
			<view class="list-item" @click="goReports">
				<uni-icons type="wallet" size="24" color="#007AFF"></uni-icons>
				<view class="list-content">
					<text class="list-title">我的报告</text>
					<text class="list-desc">查看历史分析报告</text>
				</view>
				<uni-icons type="right" size="18" color="#CCCCCC"></uni-icons>
			</view>

			<view class="list-item" @click="goMedicalRecord">
				<uni-icons type="contact" size="24" color="#007AFF"></uni-icons>
				<view class="list-content">
					<text class="list-title">健康档案</text>
					<text class="list-desc">管理个人病史信息</text>
				</view>
				<uni-icons type="right" size="18" color="#CCCCCC"></uni-icons>
			</view>

			<view class="list-item" @click="goMedical">
				<uni-icons type="medicus" size="24" color="#007AFF"></uni-icons>
				<view class="list-content">
					<text class="list-title">就医辅助</text>
					<text class="list-desc">科室推荐与医院查询</text>
				</view>
				<uni-icons type="right" size="18" color="#CCCCCC"></uni-icons>
			</view>
		</view>

		<!-- 最近报告 -->
		<view v-if="recentReports.length > 0" class="recent-section">
			<view class="section-header">
				<text class="section-title">最近分析</text>
				<text class="section-more" @click="goReports">查看全部 ></text>
			</view>
			<view class="report-list">
				<view 
					v-for="item in recentReports" 
					:key="item.id" 
					class="report-item"
					@click="goReportDetail(item.id)"
				>
					<view class="report-image">
						<image :src="item.thumbnail" mode="aspectFill"></image>
					</view>
					<view class="report-info">
						<text class="report-type">{{ item.type || 'CT检查' }}</text>
						<text class="report-time">{{ item.createTime || '刚刚' }}</text>
					</view>
					<view class="risk-badge" :class="'risk-' + (item.riskLevel || 'low')">
						{{ item.riskLevel === 'high' ? '高风险' : item.riskLevel === 'medium' ? '中风险' : '低风险' }}
					</view>
				</view>
			</view>
		</view>

		<!-- 空状态 -->
		<view v-else class="empty-state">
			<uni-icons type="file" size="60" color="#CCCCCC"></uni-icons>
			<text class="empty-text">暂无分析报告</text>
			<button class="start-btn" @click="goLogin">开始首次分析</button>
		</view>

		<!-- 底部信任标识 -->
		<view class="trust-section">
			<view class="trust-item">
				<uni-icons type="checkmarkempty" size="14" color="#00BFA5"></uni-icons>
				<text>专业AI分析</text>
			</view>
			<view class="trust-divider"></view>
			<view class="trust-item">
				<uni-icons type="checkmarkempty" size="14" color="#00BFA5"></uni-icons>
				<text>隐私保护</text>
			</view>
			<view class="trust-divider"></view>
			<view class="trust-item">
				<uni-icons type="checkmarkempty" size="14" color="#00BFA5"></uni-icons>
				<text>数据安全</text>
			</view>
		</view>
	</view>
</template>

<script>
import { reportApi } from '@/api/report.js'

export default {
	components: {},
	data() {
		return {
			recentReports: [],
			accountLoaded: false
		}
	},
	computed: {
		isLoggedIn() {
			return this.$store.getters['user/isLoggedIn']
		},
		isGuest() {
			return this.$store.getters['user/isGuestUser']
		},
		userInfo() {
			return this.$store.state.user.userInfo || {}
		},
		nickname() {
			return this.$store.getters['user/nickname']
		},
		balance() {
			return this.$store.state.user.balance || 0
		},
		freeTimes() {
			return this.$store.state.user.freeTimes || 0
		}
	},
	onLoad() {
		this.loadUserInfo()
	},
	onShow() {
		if (this.isLoggedIn && !this.accountLoaded) {
			this.loadAccountInfo()
		}
	},
	onPullDownRefresh() {
		this.refreshData()
	},
	methods: {
		async loadUserInfo() {
			if (this.isLoggedIn) {
				await this.$store.dispatch('user/loadUserInfo')
				this.loadRecentReports()
				this.loadAccountInfo()
			}
		},

		async loadAccountInfo() {
			try {
				const { balance, freeTimes } = await this.$store.dispatch('user/loadAccountInfo')
				this.$store.dispatch('user/updateBalance', balance)
				this.$store.dispatch('user/updateFreeTimes', freeTimes)
				this.accountLoaded = true
			} catch (e) {
				console.error('Load account info failed:', e)
			}
		},

		async loadRecentReports() {
			try {
				const list = await reportApi.getReportList({ page: 1, limit: 3 })
				this.recentReports = list || []
			} catch (e) {
				console.error('Load reports failed:', e)
				this.recentReports = []
			}
		},

		refreshData() {
			this.loadUserInfo()
			setTimeout(() => {
				uni.stopPullDownRefresh()
			}, 500)
		},

		goLogin() {
			uni.navigateTo({ url: '/pages/auth/login' })
		},

		goProfile() {
			if (this.isLoggedIn) {
				uni.switchTab({ url: '/pages/profile/index' })
			} else {
				this.goLogin()
			}
		},

		goPayment() {
			if (this.isLoggedIn) {
				uni.navigateTo({ url: '/pages/payment/index' })
			} else {
				this.goLogin()
			}
		},

		quickUpload() {
			if (!this.isLoggedIn) {
				uni.navigateTo({ url: '/pages/auth/login' })
				return
			}
			uni.navigateTo({ url: '/pages/upload/index' })
		},

		goReports() {
			uni.switchTab({ url: '/pages/report/list' })
		},

		goMedicalRecord() {
			if (this.isLoggedIn) {
				uni.navigateTo({ url: '/pages/profile/medical-record' })
			} else {
				this.goLogin()
			}
		},

		goMedical() {
			uni.switchTab({ url: '/pages/medical/index' })
		},

		goReportDetail(id) {
			uni.navigateTo({ url: `/pages/analysis/result?id=${id}` })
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

.home-page {
	min-height: 100vh;
	background: $bg-color;
	padding-bottom: 120rpx;
}

.header-section {
	padding: 48rpx 32rpx 24rpx;

	.user-info {
		display: flex;
		align-items: center;

		.user-avatar {
			width: 100rpx;
			height: 100rpx;
			border-radius: 50%;
			background: $card-bg;
			display: flex;
			align-items: center;
			justify-content: center;
			overflow: hidden;
			box-shadow: 0 4rpx 16rpx rgba(0, 122, 255, 0.15);
			border: 4rpx solid rgba(0, 122, 255, 0.1);

			image {
				width: 100%;
				height: 100%;
			}
		}

		.user-detail {
			margin-left: 24rpx;

			.user-name {
				font-size: 36rpx;
				font-weight: 600;
				color: $text-primary;
				display: block;
				margin-bottom: 8rpx;
			}

			.user-tip {
				font-size: 24rpx;
				color: $text-muted;
			}
		}
	}
}

.credit-card {
	margin: 0 32rpx 32rpx;
	padding: 32rpx;
	background: linear-gradient(135deg, $primary-color 0%, $primary-dark 100%);
	border-radius: 20rpx;
	color: #FFFFFF;
	display: flex;
	justify-content: space-between;
	align-items: center;

	.credit-content {
		.credit-label {
			font-size: 24rpx;
			opacity: 0.85;
		}

		.credit-value {
			margin-top: 8rpx;
			display: flex;
			align-items: baseline;
		}

		.credit-num {
			font-size: 52rpx;
			font-weight: 700;
		}

		.credit-unit {
			font-size: 26rpx;
			opacity: 0.85;
			margin-left: 8rpx;
		}
	}

	.recharge-btn {
		background: rgba(255, 255, 255, 0.2);
		padding: 16rpx 28rpx;
		border-radius: 32rpx;
		font-size: 24rpx;
		font-weight: 500;
	}
}

.main-functions {
	padding: 0 32rpx 32rpx;

	.function-item {
		background: $card-bg;
		border-radius: 20rpx;
		padding: 36rpx;
		display: flex;
		align-items: center;
		justify-content: space-between;
		box-shadow: 0 4rpx 20rpx rgba(0, 122, 255, 0.08);

		&.primary {
			background: linear-gradient(135deg, $primary-color 0%, $primary-dark 100%);
			color: #FFFFFF;
		}

		.function-main {
			display: flex;
			align-items: center;

			.function-text {
				margin-left: 20rpx;

				.function-name {
					font-size: 36rpx;
					font-weight: 600;
					display: block;
					margin-bottom: 8rpx;
					color: #FFFFFF;
				}

				.function-desc {
					font-size: 24rpx;
					color: rgba(255, 255, 255, 0.8);
				}
			}
		}
	}
}

.function-list {
	margin: 0 32rpx;
	background: $card-bg;
	border-radius: 20rpx;
	overflow: hidden;
	box-shadow: 0 4rpx 16rpx rgba(0, 0, 0, 0.04);

	.list-item {
		display: flex;
		align-items: center;
		padding: 32rpx;
		border-bottom: 1px solid #F0F0F0;

		&:last-child {
			border-bottom: none;
		}

		.list-content {
			flex: 1;
			margin-left: 20rpx;

			.list-title {
				font-size: 30rpx;
				font-weight: 500;
				color: $text-primary;
				display: block;
				margin-bottom: 4rpx;
			}

			.list-desc {
				font-size: 24rpx;
				color: $text-muted;
			}
		}
	}
}

.recent-section {
	margin: 32rpx;

	.section-header {
		display: flex;
		justify-content: space-between;
		align-items: center;
		margin-bottom: 20rpx;

		.section-title {
			font-size: 32rpx;
			font-weight: 600;
			color: $text-primary;
		}

		.section-more {
			font-size: 26rpx;
			color: $primary-color;
		}
	}

	.report-list {
		background: $card-bg;
		border-radius: 20rpx;
		overflow: hidden;
		box-shadow: 0 4rpx 16rpx rgba(0, 0, 0, 0.04);

		.report-item {
			display: flex;
			align-items: center;
			padding: 24rpx 28rpx;
			border-bottom: 1px solid #F5F5F5;

			&:last-child {
				border-bottom: none;
			}

			.report-image {
				width: 96rpx;
				height: 96rpx;
				border-radius: 16rpx;
				overflow: hidden;
				margin-right: 20rpx;
				background: #F5F5F5;

				image {
					width: 100%;
					height: 100%;
				}
			}

			.report-info {
				flex: 1;

				.report-type {
					font-size: 28rpx;
					font-weight: 500;
					color: $text-primary;
					display: block;
					margin-bottom: 6rpx;
				}

				.report-time {
					font-size: 24rpx;
					color: $text-muted;
				}
			}

			.risk-badge {
				padding: 8rpx 16rpx;
				border-radius: 8rpx;
				font-size: 22rpx;
				font-weight: 500;

				&.risk-low {
					background: #E8F9ED;
					color: #34C759;
				}

				&.risk-medium {
					background: #FFF4E5;
					color: #FF9500;
				}

				&.risk-high {
					background: #FFE5E5;
					color: #FF3B30;
				}
			}
		}
	}
}

.empty-state {
	margin: 80rpx 32rpx;
	display: flex;
	flex-direction: column;
	align-items: center;
	padding: 60rpx 0;

	.empty-text {
		font-size: 28rpx;
		color: $text-muted;
		margin: 24rpx 0 40rpx;
	}

	.start-btn {
		background: linear-gradient(135deg, $primary-color 0%, $primary-dark 100%);
		color: #FFFFFF;
		padding: 24rpx 64rpx;
		border-radius: 48rpx;
		font-size: 28rpx;
		font-weight: 500;
		border: none;

		&::after {
			border: none;
		}
	}
}

.trust-section {
	position: fixed;
	bottom: 0;
	left: 0;
	right: 0;
	display: flex;
	justify-content: center;
	align-items: center;
	padding: 24rpx 32rpx;
	padding-bottom: calc(24rpx + env(safe-area-inset-bottom));
	background: $card-bg;
	border-top: 1px solid #F0F0F0;

	.trust-item {
		display: flex;
		align-items: center;
		padding: 0 20rpx;

		text {
			font-size: 22rpx;
			color: $text-muted;
			margin-left: 8rpx;
		}
	}

	.trust-divider {
		width: 1px;
		height: 24rpx;
		background: #E0E0E0;
	}
}
</style>
