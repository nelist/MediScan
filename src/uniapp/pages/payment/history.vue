<template>
	<view class="history-page">
		<!-- 充值记录列表 -->
		<scroll-view class="history-list" scroll-y>
			<view 
				v-for="item in history" 
				:key="item.id"
				class="history-item"
			>
				<view class="item-info">
					<text class="item-title">{{ item.packageName }}</text>
					<text class="item-time">{{ item.createTime }}</text>
				</view>
				<view class="item-right">
					<text class="item-amount">+{{ item.count }}次</text>
					<text class="item-status" :class="item.status">
						{{ statusText(item.status) }}
					</text>
				</view>
			</view>

			<!-- 空状态 -->
			<view v-if="!loading && history.length === 0" class="empty-state">
				<text class="empty-icon">📋</text>
				<text class="empty-text">暂无充值记录</text>
			</view>

			<!-- 加载更多 -->
			<view v-if="loading" class="loading-more">
				<text>加载中...</text>
			</view>
		</scroll-view>
	</view>
</template>

<script>
import { paymentApi } from '@/api/payment.js'

export default {
	data() {
		return {
			history: [],
			page: 1,
			limit: 20,
			loading: false,
			hasMore: true
		}
	},
	onLoad() {
		this.loadHistory()
	},
	methods: {
		goBack() {
			uni.navigateBack()
		},

		async loadHistory() {
			if (this.loading || !this.hasMore) return
			this.loading = true

			try {
				const res = await paymentApi.getRechargeHistory({
					page: this.page,
					limit: this.limit
				})
				const list = res?.data || res || []

				if (this.page === 1) {
					this.history = list
				} else {
					this.history = [...this.history, ...list]
				}

				this.hasMore = list.length >= this.limit
				this.page++
			} catch (e) {
				this.history = []
			} finally {
				this.loading = false
			}
		},

		statusText(status) {
			const texts = {
				paid: '已支付',
				unpaid: '待支付',
				refunded: '已退款'
			}
			return texts[status] || status
		}
	}
}
</script>

<style lang="scss" scoped>
.history-page {
	min-height: 100vh;
	background: #F8F8F8;
}

.history-list {
	height: 100vh;
	padding: 24rpx;
}

.history-item {
	display: flex;
	justify-content: space-between;
	align-items: center;
	background: #FFFFFF;
	border-radius: 16rpx;
	padding: 24rpx;
	margin-bottom: 16rpx;

	.item-info {
		.item-title {
			font-size: 28rpx;
			color: #333333;
			font-weight: 500;
			display: block;
			margin-bottom: 8rpx;
		}

		.item-time {
			font-size: 24rpx;
			color: #999999;
		}
	}

	.item-right {
		text-align: right;

		.item-amount {
			font-size: 32rpx;
			font-weight: 600;
			color: #34C759;
			display: block;
			margin-bottom: 8rpx;
		}

		.item-status {
			font-size: 24rpx;

			&.paid {
				color: #34C759;
			}

			&.unpaid {
				color: #FF9500;
			}

			&.refunded {
				color: #999999;
			}
		}
	}
}

.empty-state {
	display: flex;
	flex-direction: column;
	align-items: center;
	padding: 100rpx 0;

	.empty-icon {
		font-size: 100rpx;
		margin-bottom: 24rpx;
	}

	.empty-text {
		font-size: 28rpx;
		color: #999999;
	}
}

.loading-more {
	text-align: center;
	padding: 32rpx;
	color: #999999;
	font-size: 26rpx;
}
</style>
