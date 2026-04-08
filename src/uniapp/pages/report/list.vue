<template>
	<view class="report-list-page">
		<!-- 报告列表 -->
		<scroll-view 
			class="report-list" 
			scroll-y
			@scrolltolower="loadMore"
		>
			<view 
				v-for="item in reports" 
				:key="item.id"
				class="report-item-wrapper"
			>
				<uni-swipe-action>
					<uni-swipe-action-item 
						:right-options="swipeOptions"
						@click="handleSwipe($event, item)"
					>
						<view class="report-card" @click="goDetail(item.id)">
							<view class="report-image">
								<image :src="item.thumbnailUrl || '/static/logo.png'" mode="aspectFill"></image>
							</view>
							<view class="report-info">
								<view class="report-header">
									<text class="report-type">{{ item.type || 'CT检查' }}</text>
									<view class="risk-badge" :class="'risk-' + (item.riskLevel || 'low')">
										{{ getRiskText(item.riskLevel) }}
									</view>
								</view>
								<text class="report-part">{{ item.checkPart || '未指定部位' }}</text>
								<text class="report-time">{{ formatTime(item.createTime) }}</text>
							</view>
						</view>
					</uni-swipe-action-item>
				</uni-swipe-action>
			</view>

			<!-- 空状态 -->
			<view v-if="!loading && reports.length === 0" class="empty-state">
				<uni-icons type="file" size="60" color="#CCCCCC"></uni-icons>
				<text class="empty-text">暂无报告</text>
				<button class="start-btn" @click="startAnalysis">开始分析</button>
			</view>

			<!-- 加载更多 -->
			<view v-if="loading" class="loading-more">
				<text>加载中...</text>
			</view>

			<!-- 没有更多 -->
			<view v-if="!hasMore && reports.length > 0" class="no-more">
				<text>没有更多了</text>
			</view>
		</scroll-view>
	</view>
</template>

<script>
import { analysisApi } from '@/api/analysis.js'

export default {
	data() {
		return {
			reports: [],
			page: 1,
			limit: 10,
			loading: false,
			hasMore: true,
			swipeOptions: [{
				text: '删除',
				style: {
					backgroundColor: '#FF3B30'
				}
			}]
		}
	},
	onLoad() {
		this.loadReports()
	},
	onShow() {
		this.refresh()
	},
	onPullDownRefresh() {
		this.refresh()
	},
	methods: {
		getRiskText(level) {
			const map = { low: '低风险', medium: '中风险', high: '高风险' }
			return map[level] || '低风险'
		},
		formatTime(time) {
			if (!time) return '刚刚'
			const date = new Date(time)
			const now = new Date()
			const diff = now - date
			
			if (diff < 60000) return '刚刚'
			if (diff < 3600000) return Math.floor(diff / 60000) + '分钟前'
			if (diff < 86400000) return Math.floor(diff / 3600000) + '小时前'
			if (diff < 604800000) return Math.floor(diff / 86400000) + '天前'
			
			return `${date.getMonth() + 1}-${date.getDate()}`
		},
		async loadReports() {
			if (this.loading || !this.hasMore) return
			this.loading = true

			try {
				const res = await analysisApi.getAnalysisHistory({
					page: this.page,
					limit: this.limit
				})

				if (res.code === 200) {
					const list = res.data || []
					if (this.page === 1) {
						this.reports = list
					} else {
						this.reports = [...this.reports, ...list]
					}
					this.hasMore = list.length >= this.limit
					this.page++
				}
			} catch (e) {
				console.error('Load reports error:', e)
			} finally {
				this.loading = false
				uni.stopPullDownRefresh()
			}
		},

		refresh() {
			this.page = 1
			this.hasMore = true
			this.loadReports()
		},

		loadMore() {
			if (this.hasMore && !this.loading) {
				this.loadReports()
			}
		},

		goDetail(id) {
			uni.navigateTo({ url: `/pages/analysis/result?id=${id}` })
		},

		startAnalysis() {
			uni.switchTab({ url: '/pages/home/index' })
		},

		handleSwipe(e, item) {
			if (e.index === 0) {
				this.deleteReport(item)
			}
		},

		deleteReport(item) {
			uni.showModal({
				title: '删除报告',
				content: '确定要删除这条报告吗？',
				success: async (res) => {
					if (res.confirm) {
						try {
							await analysisApi.deleteAnalysis(item.id)
							this.reports = this.reports.filter(r => r.id !== item.id)
							uni.showToast({ title: '已删除', icon: 'success' })
						} catch (e) {
							uni.showToast({ title: '删除失败', icon: 'none' })
						}
					}
				}
			})
		}
	}
}
</script>

<style lang="scss" scoped>
.report-list-page {
	min-height: 100vh;
	background: #F8F8F8;
}

.report-list {
	height: 100vh;
	padding-top: 24rpx;
}

.report-item-wrapper {
	margin: 0 24rpx 24rpx 24rpx;
}

.report-card {
	display: flex;
	background: #FFFFFF;
	border-radius: 16rpx;
	padding: 24rpx;
	box-shadow: 0 2rpx 8rpx rgba(0, 0, 0, 0.06);
	width: 100%;
	box-sizing: border-box;

	.report-image {
		width: 160rpx;
		height: 160rpx;
		border-radius: 16rpx;
		overflow: hidden;
		margin-right: 24rpx;
		flex-shrink: 0;

		image {
			width: 100%;
			height: 100%;
		}
	}

	.report-info {
		flex: 1;
		display: flex;
		flex-direction: column;
		justify-content: space-between;

		.report-header {
			display: flex;
			justify-content: space-between;
			align-items: center;

			.report-type {
				font-size: 32rpx;
				font-weight: 600;
				color: #333333;
			}

			.risk-badge {
				padding: 4rpx 12rpx;
				border-radius: 6rpx;
				font-size: 22rpx;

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

		.report-part {
			font-size: 26rpx;
			color: #666666;
			margin-top: 8rpx;
		}

		.report-time {
			font-size: 24rpx;
			color: #999999;
			margin-top: 12rpx;
		}
	}
}

.empty-state {
	display: flex;
	flex-direction: column;
	align-items: center;
	padding: 200rpx 0;

	.empty-icon {
		font-size: 120rpx;
		margin-bottom: 24rpx;
	}

	.empty-text {
		font-size: 28rpx;
		color: #999999;
		margin-bottom: 32rpx;
	}

	.start-btn {
		background: linear-gradient(135deg, #007AFF 0%, #0056CC 100%);
		color: #FFFFFF;
		padding: 24rpx 64rpx;
		border-radius: 48rpx;
		font-size: 28rpx;
		border: none;

		&::after {
			border: none;
		}
	}
}

.loading-more,
.no-more {
	text-align: center;
	padding: 32rpx;
	color: #999999;
	font-size: 26rpx;
}
</style>
