<template>
	<view class="settings-page">
		<!-- 顶部导航 -->
		<view class="nav-bar">
			<view class="nav-back" @click="goBack">
				<text>←</text>
			</view>
			<text class="nav-title">设置</text>
			<view class="nav-placeholder"></view>
		</view>

		<!-- 语言设置 -->
		<view class="section-card">
			<view class="section-title">语言设置</view>
			<view class="language-options">
				<view 
					class="language-item"
					:class="{ active: currentLocale === 'zh-CN' }"
					@click="setLanguage('zh-CN')"
				>
					<text class="lang-name">简体中文</text>
					<text v-if="currentLocale === 'zh-CN'" class="check-icon">✓</text>
				</view>
				<view 
					class="language-item"
					:class="{ active: currentLocale === 'en-US' }"
					@click="setLanguage('en-US')"
				>
					<text class="lang-name">English</text>
					<text v-if="currentLocale === 'en-US'" class="check-icon">✓</text>
				</view>
			</view>
		</view>

		<!-- 消息通知 -->
		<view class="section-card">
			<view class="section-title">消息通知</view>
			<view class="setting-list">
				<view class="setting-item">
					<text class="setting-text">分析完成通知</text>
					<switch 
						:checked="notifications.analysisComplete"
						@change="toggleNotification('analysisComplete', $event)"
					/>
				</view>
				<view class="setting-item">
					<text class="setting-text">复查提醒</text>
					<switch 
						:checked="notifications.recheckReminder"
						@change="toggleNotification('recheckReminder', $event)"
					/>
				</view>
				<view class="setting-item">
					<text class="setting-text">健康贴士</text>
					<switch 
						:checked="notifications.healthTips"
						@change="toggleNotification('healthTips', $event)"
					/>
				</view>
			</view>
		</view>

		<!-- 隐私设置 -->
		<view class="section-card">
			<view class="section-title">隐私设置</view>
			<view class="setting-list">
				<view class="setting-item">
					<text class="setting-text">面容解锁</text>
					<switch 
						:checked="privacy.faceUnlock"
						@change="togglePrivacy('faceUnlock', $event)"
					/>
				</view>
				<view class="setting-item">
					<text class="setting-text">手势密码</text>
					<switch 
						:checked="privacy.gesturePassword"
						@change="togglePrivacy('gesturePassword', $event)"
					/>
				</view>
			</view>
		</view>

		<!-- 数据管理 -->
		<view class="section-card">
			<view class="section-title">数据管理</view>
			<view class="setting-list">
				<view class="setting-item" @click="clearCache">
					<text class="setting-text">清除缓存</text>
					<view class="setting-right">
						<text class="cache-size">{{ cacheSize }}KB</text>
						<text class="menu-arrow">›</text>
					</view>
				</view>
				<view class="setting-item" @click="exportData">
					<text class="setting-text">导出数据</text>
					<text class="menu-arrow">›</text>
				</view>
				<view class="setting-item danger" @click="deleteAccount">
					<text class="setting-text">删除账号</text>
					<text class="menu-arrow">›</text>
				</view>
			</view>
		</view>

		<!-- 关于 -->
		<view class="section-card">
			<view class="section-title">关于</view>
			<view class="setting-list">
				<view class="setting-item" @click="openProtocol('user')">
					<text class="setting-text">用户协议</text>
					<text class="menu-arrow">›</text>
				</view>
				<view class="setting-item" @click="openProtocol('privacy')">
					<text class="setting-text">隐私政策</text>
					<text class="menu-arrow">›</text>
				</view>
				<view class="setting-item" @click="openProtocol('disclaimer')">
					<text class="setting-text">医疗免责声明</text>
					<text class="menu-arrow">›</text>
				</view>
				<view class="setting-item">
					<text class="setting-text">版本号</text>
					<text class="version-text">v1.0.0</text>
				</view>
			</view>
		</view>
	</view>
</template>

<script>
export default {
	data() {
		return {
			currentLocale: 'zh-CN',
			notifications: {
				analysisComplete: true,
				recheckReminder: true,
				healthTips: false
			},
			privacy: {
				faceUnlock: false,
				gesturePassword: false
			},
			cacheSize: 0
		}
	},
	onLoad() {
		this.loadSettings()
		this.calculateCacheSize()
	},
	methods: {
		goBack() {
			uni.navigateBack()
		},

		loadSettings() {
			const locale = uni.getStorageSync('locale') || 'zh-CN'
			this.currentLocale = locale

			const notif = uni.getStorageSync('notifications')
			if (notif) {
				this.notifications = notif
			}

			const priv = uni.getStorageSync('privacy')
			if (priv) {
				this.privacy = priv
			}
		},

		async calculateCacheSize() {
			try {
				const info = await uni.getStorageInfo()
				this.cacheSize = info.currentSize || 0
			} catch (e) {
				this.cacheSize = 0
			}
		},

		setLanguage(locale) {
			this.currentLocale = locale
			uni.setStorageSync('locale', locale)
			uni.showToast({ title: '语言已切换', icon: 'success' })
			setTimeout(() => {
				uni.reLaunch({ url: '/pages/home/index' })
			}, 1000)
		},

		toggleNotification(key, e) {
			this.notifications[key] = e.detail.value
			uni.setStorageSync('notifications', this.notifications)
		},

		togglePrivacy(key, e) {
			this.privacy[key] = e.detail.value
			uni.setStorageSync('privacy', this.privacy)
		},

		clearCache() {
			uni.showModal({
				title: '清除缓存',
				content: '确定要清除缓存吗？',
				success: (res) => {
					if (res.confirm) {
						uni.clearStorageSync()
						this.cacheSize = 0
						uni.showToast({ 
							title: '缓存已清除', 
							icon: 'success' 
						})
					}
				}
			})
		},

		exportData() {
			uni.showToast({ title: '导出数据功能开发中', icon: 'none' })
		},

		deleteAccount() {
			uni.showModal({
				title: '删除账号',
				content: '删除后所有数据将无法恢复，确定要删除吗？',
				confirmColor: '#FF3B30',
				success: (res) => {
					if (res.confirm) {
						uni.showToast({ title: '功能开发中', icon: 'none' })
					}
				}
			})
		},

		openProtocol(type) {
			uni.navigateTo({ url: `/pages/common/protocol?type=${type}` })
		}
	}
}
</script>

<style lang="scss" scoped>
.settings-page {
	min-height: 100vh;
	background: #F8F8F8;
}

.nav-bar {
	display: flex;
	align-items: center;
	justify-content: space-between;
	height: 88rpx;
	padding: 0 32rpx;
	background: #FFFFFF;

	.nav-back {
		font-size: 40rpx;
		color: #333333;
		padding: 10rpx;
	}

	.nav-title {
		font-size: 34rpx;
		font-weight: 600;
		color: #333333;
	}

	.nav-placeholder {
		width: 60rpx;
	}
}

.section-card {
	margin: 24rpx 32rpx;
	background: #FFFFFF;
	border-radius: 24rpx;
	padding: 32rpx;

	.section-title {
		font-size: 32rpx;
		font-weight: 600;
		color: #333333;
		margin-bottom: 24rpx;
	}
}

.language-options {
	.language-item {
		display: flex;
		justify-content: space-between;
		align-items: center;
		padding: 24rpx 0;
		border-bottom: 1px solid #F2F2F2;

		&:last-child {
			border-bottom: none;
		}

		.lang-name {
			font-size: 28rpx;
			color: #333333;
		}

		.check-icon {
			color: #007AFF;
			font-size: 32rpx;
		}

		&.active {
			.lang-name {
				color: #007AFF;
			}
		}
	}
}

.setting-list {
	.setting-item {
		display: flex;
		justify-content: space-between;
		align-items: center;
		padding: 24rpx 0;
		border-bottom: 1px solid #F2F2F7;

		&:last-child {
			border-bottom: none;
		}

		&.danger {
			.setting-text {
				color: #FF3B30;
			}
		}

		.setting-text {
			font-size: 28rpx;
			color: #333333;
		}

		.setting-right {
			display: flex;
			align-items: center;

			.cache-size {
				font-size: 26rpx;
				color: #999999;
				margin-right: 12rpx;
			}
		}

		.menu-arrow {
			font-size: 36rpx;
			color: #CCCCCC;
		}

		.version-text {
			font-size: 26rpx;
			color: #999999;
		}
	}
}
</style>
