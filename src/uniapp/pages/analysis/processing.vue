<template>
	<view class="processing-page">
		<view class="content-section">
			<view class="ai-icon" :class="{ 'thinking': !completed }">
				<text>{{ completed ? '✅' : '🤖' }}</text>
			</view>

			<text class="status-title">{{ completed ? '已提交' : '正在提交' }}</text>
			<text class="status-sub">{{ statusText }}</text>

			<view v-if="!completed" class="progress-section">
				<view class="progress-bar">
					<view class="progress-fill" :style="{ width: progress + '%' }"></view>
				</view>
				<text class="progress-text">{{ progress }}%</text>
			</view>

			<view class="actions-section">
				<button v-if="completed" class="view-btn" @click="viewReport">
					查看报告
				</button>
				<button class="back-btn" @click="goHome">
					{{ completed ? '返回首页' : '取消' }}
				</button>
			</view>
		</view>

		<view class="tips-section">
			<view class="tip-card">
				<text class="tip-icon">💡</text>
				<text class="tip-text">AI 分析需要 1-3 分钟，请耐心等待</text>
			</view>
		</view>
	</view>
</template>

<script>
import { analysisApi } from '@/api/analysis.js'

export default {
	data() {
		return {
			completed: false,
			reportId: null,
			statusText: '正在提交分析任务...',
			progress: 0,
			progressTimer: null
		}
	},
	onLoad() {
		this.startAnalysis()
	},
	onUnload() {
		if (this.progressTimer) {
			clearInterval(this.progressTimer)
		}
	},
	methods: {
		async startAnalysis() {
			const config = this.$store.getters['analysis/currentConfig'] || {}
			
			if (!config.images || config.images.length === 0) {
				uni.showToast({ title: '请先上传影像', icon: 'none' })
				setTimeout(() => uni.navigateBack(), 1000)
				return
			}

			try {
				const res = await analysisApi.startAnalysis({
					ImageUrls: config.images.map(img => img.url || img),
					modelTier: config.modelTier || 'basic',
					type: 'CT'
				})

				if (res.code === 200) {
					this.reportId = res.data?.Id || res.data?.id
					this.$store.dispatch('analysis/setCurrentReportId', this.reportId)
					this.statusText = 'AI 正在分析中...'
					this.startProgress()
				} else {
					uni.showToast({ title: res.message || '提交失败', icon: 'none' })
					this.statusText = '提交失败'
				}
			} catch (e) {
				uni.showToast({ title: e.message || '提交失败', icon: 'none' })
				this.statusText = '提交失败'
			}
		},

		startProgress() {
			this.progress = 0
			this.progressTimer = setInterval(() => {
				if (this.progress < 90) {
					this.progress += Math.random() * 15
					if (this.progress > 90) this.progress = 90
				}
			}, 500)
			
			setTimeout(() => {
				if (this.progressTimer) {
					clearInterval(this.progressTimer)
				}
				this.progress = 100
				this.completed = true
				this.statusText = '任务已提交，请到报告页查看'
			}, 5000)
		},

		viewReport() {
			if (this.reportId) {
				uni.redirectTo({ url: `/pages/analysis/result?id=${this.reportId}` })
			} else {
				uni.switchTab({ url: '/pages/home/index' })
			}
		},

		goHome() {
			uni.switchTab({ url: '/pages/home/index' })
		}
	}
}
</script>

<style lang="scss" scoped>
.processing-page {
	min-height: 100vh;
	background: linear-gradient(180deg, #E8F4FF 0%, #FFFFFF 100%);
	padding: 64rpx 32rpx;
}

.content-section {
	display: flex;
	flex-direction: column;
	align-items: center;

	.ai-icon {
		width: 160rpx;
		height: 160rpx;
		background: #FFFFFF;
		border-radius: 50%;
		display: flex;
		align-items: center;
		justify-content: center;
		box-shadow: 0 8rpx 32rpx rgba(0, 122, 255, 0.2);
		margin-bottom: 48rpx;

		&.thinking {
			animation: bounce 1.5s ease-in-out infinite;
		}

		text {
			font-size: 80rpx;
		}
	}

	@keyframes bounce {
		0%, 100% { transform: translateY(0); }
		50% { transform: translateY(-10rpx); }
	}

	.status-title {
		font-size: 40rpx;
		font-weight: 600;
		color: #333333;
		margin-bottom: 8rpx;
	}

	.status-sub {
		font-size: 28rpx;
		color: #666666;
		margin-bottom: 48rpx;
	}
}

.progress-section {
	width: 100%;
	display: flex;
	flex-direction: column;
	align-items: center;
	margin-bottom: 48rpx;

	.progress-bar {
		width: 80%;
		height: 12rpx;
		background: #E8E8E8;
		border-radius: 6rpx;
		overflow: hidden;
		margin-bottom: 16rpx;

		.progress-fill {
			height: 100%;
			background: linear-gradient(90deg, #007AFF 0%, #5856D6 100%);
			border-radius: 6rpx;
			transition: width 0.3s ease;
		}
	}

	.progress-text {
		font-size: 28rpx;
		color: #007AFF;
		font-weight: 600;
	}
}

.actions-section {
	width: 100%;
	display: flex;
	flex-direction: column;
	gap: 24rpx;

	.view-btn {
		width: 100%;
		height: 96rpx;
		background: linear-gradient(135deg, #007AFF 0%, #0056CC 100%);
		color: #FFFFFF;
		font-size: 32rpx;
		font-weight: 600;
		border-radius: 48rpx;
		border: none;

		&::after {
			border: none;
		}
	}

	.back-btn {
		width: 100%;
		height: 96rpx;
		background: #F8F8F8;
		color: #666666;
		font-size: 32rpx;
		border-radius: 48rpx;
		border: none;

		&::after {
			border: none;
		}
	}
}

.tips-section {
	position: fixed;
	bottom: 64rpx;
	left: 32rpx;
	right: 32rpx;

	.tip-card {
		display: flex;
		align-items: center;
		background: rgba(0, 122, 255, 0.1);
		padding: 20rpx 24rpx;
		border-radius: 16rpx;

		.tip-icon {
			font-size: 28rpx;
			margin-right: 12rpx;
		}

		.tip-text {
			font-size: 24rpx;
			color: #007AFF;
		}
	}
}
</style>
