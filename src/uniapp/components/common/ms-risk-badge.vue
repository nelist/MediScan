<template>
	<view class="ms-risk-badge" :class="'ms-risk-badge--' + size">
		<view 
			class="badge-content"
			:style="{ backgroundColor: levelConfig.bgColor, color: levelConfig.color }"
		>
			<text class="badge-icon">{{ levelConfig.icon }}</text>
			<text v-if="showText" class="badge-text">{{ levelConfig.text }}</text>
		</view>
	</view>
</template>

<script>
export default {
	name: 'ms-risk-badge',
	props: {
		level: {
			type: String,
			default: 'low',
			validator: (val) => ['low', 'medium', 'high'].includes(val)
		},
		size: {
			type: String,
			default: 'default'
		},
		showText: {
			type: Boolean,
			default: true
		}
	},
	computed: {
		levelConfig() {
			const configs = {
				low: {
					text: '低风险',
					color: '#34C759',
					bgColor: '#E8F9ED',
					icon: '✓'
				},
				medium: {
					text: '中风险',
					color: '#FF9500',
					bgColor: '#FFF4E5',
					icon: '!'
				},
				high: {
					text: '高风险',
					color: '#FF3B30',
					bgColor: '#FFE5E5',
					icon: '⚠'
				}
			}
			return configs[this.level] || configs.low
		}
	}
}
</script>

<style lang="scss" scoped>
.ms-risk-badge {
	display: inline-block;
	
	&--small {
		.badge-content {
			padding: 4rpx 12rpx;
			border-radius: 6rpx;
		}
		
		.badge-icon {
			font-size: 20rpx;
		}
		
		.badge-text {
			font-size: 22rpx;
			margin-left: 4rpx;
		}
	}
	
	&--default {
		.badge-content {
			padding: 8rpx 16rpx;
			border-radius: 8rpx;
		}
		
		.badge-icon {
			font-size: 24rpx;
		}
		
		.badge-text {
			font-size: 26rpx;
			margin-left: 8rpx;
		}
	}
	
	&--large {
		.badge-content {
			padding: 12rpx 24rpx;
			border-radius: 12rpx;
		}
		
		.badge-icon {
			font-size: 32rpx;
		}
		
		.badge-text {
			font-size: 30rpx;
			margin-left: 12rpx;
		}
	}
	
	.badge-content {
		display: inline-flex;
		align-items: center;
		justify-content: center;
	}
	
	.badge-icon {
		font-weight: bold;
	}
}
</style>
