<template>
	<view class="payment-page">
		<!-- 余额卡片 -->
		<view class="balance-card">
			<view class="balance-info">
				<text class="balance-label">当前余额</text>
				<view class="balance-value">
					<text class="balance-num">{{ balance }}</text>
					<text class="balance-unit">次</text>
				</view>
			</view>
			<view class="balance-icon">💎</view>
		</view>

		<!-- 充值套餐 -->
		<view class="section">
			<view class="section-title">充值套餐</view>
			<view class="package-grid">
				<view 
					v-for="pkg in packages" 
					:key="pkg.id"
					class="package-item"
					:class="{ selected: selectedPackage === pkg.id }"
					@click="selectPackage(pkg.id)"
				>
					<view class="package-count">{{ pkg.count }}</view>
					<view class="package-unit">次</view>
					<view class="package-price">
						<text class="price-symbol">¥</text>
						<text class="price-num">{{ pkg.price }}</text>
					</view>
					<view v-if="pkg.originalPrice" class="package-original">
						¥{{ pkg.originalPrice }}
					</view>
				</view>
			</view>
		</view>

		<!-- 支付方式 -->
		<view class="section">
			<view class="section-title">支付方式</view>
			<view class="pay-methods">
				<view 
					class="pay-method"
					:class="{ selected: payMethod === 'wechat' }"
					@click="selectPayMethod('wechat')"
				>
					<image class="method-icon" src="/static/weixinzhifu.png" mode="aspectFit"></image>
					<text class="method-name">微信支付</text>
					<view class="method-check">
						<text v-if="payMethod === 'wechat'">✓</text>
					</view>
				</view>
				<view 
					class="pay-method"
					:class="{ selected: payMethod === 'alipay' }"
					@click="selectPayMethod('alipay')"
				>
					<image class="method-icon" src="/static/zhifubaozhifu.png" mode="aspectFit"></image>
					<text class="method-name">支付宝</text>
					<view class="method-check">
						<text v-if="payMethod === 'alipay'">✓</text>
					</view>
				</view>
				<view 
					v-if="showInternational"
					class="pay-method"
					:class="{ selected: payMethod === 'paypal' }"
					@click="selectPayMethod('paypal')"
				>
					<text class="method-icon">🔵</text>
					<text class="method-name">PayPal</text>
					<view class="method-check">
						<text v-if="payMethod === 'paypal'">✓</text>
					</view>
				</view>
				<view 
					v-if="showInternational"
					class="pay-method"
					:class="{ selected: payMethod === 'stripe' }"
					@click="selectPayMethod('stripe')"
				>
					<text class="method-icon">💳</text>
					<text class="method-name">Stripe</text>
					<view class="method-check">
						<text v-if="payMethod === 'stripe'">✓</text>
					</view>
				</view>
			</view>
		</view>

		<!-- 底部按钮 -->
		<view class="bottom-actions">
			<view class="total-info">
				<text class="total-label">合计：</text>
				<text class="total-price">¥{{ currentPackage?.price || 0 }}</text>
			</view>
			<button class="pay-btn" @click="handlePay" :loading="paying">
				立即支付
			</button>
		</view>
	</view>
</template>

<script>
import { paymentApi } from '@/api/payment.js'

export default {
	data() {
		return {
			balance: 0,
			packages: [],
			selectedPackage: null,
			payMethod: 'wechat',
			paying: false,
			showInternational: false
		}
	},
	computed: {
		currentPackage() {
			return this.packages.find(p => p.id === this.selectedPackage)
		}
	},
	onLoad() {
		this.checkInternational()
		this.loadData()
	},
	onShow() {
		this.loadBalance()
	},
	methods: {
		async loadBalance() {
			try {
				const { balance } = await this.$store.dispatch('user/loadAccountInfo')
				this.balance = balance
			} catch (e) {
				console.error('loadBalance error:', e)
			}
		},

		checkInternational() {
			const locale = uni.getStorageSync('locale') || 'zh-CN'
			this.showInternational = locale !== 'zh-CN'
			if (this.showInternational) {
				this.payMethod = 'paypal'
			}
		},

		async loadData() {
			this.balance = this.$store.state.user.balance || 0
			await this.loadPackages()
		},

		async loadPackages() {
			try {
				const res = await paymentApi.getPackages()
				const list = res?.data || res
				this.packages = Array.isArray(list) && list.length > 0 ? list : this.getDefaultPackages()
			} catch (e) {
				this.packages = this.getDefaultPackages()
			}

			if (this.packages.length > 0) {
				this.selectedPackage = this.packages[1]?.id || this.packages[0]?.id
			}
		},

		getDefaultPackages() {
			return [
				{ id: 1, count: 1, price: 9.9 },
				{ id: 2, count: 5, price: 39.9, originalPrice: 49.5 },
				{ id: 3, count: 15, price: 99, originalPrice: 148.5 },
				{ id: 4, count: 50, price: 299, originalPrice: 499 }
			]
		},

		selectPackage(id) {
			this.selectedPackage = id
		},

		selectPayMethod(method) {
			this.payMethod = method
		},

		async handlePay() {
			if (!this.selectedPackage) {
				uni.showToast({ title: '请选择套餐', icon: 'none' })
				return
			}

			this.paying = true

			try {
				const order = await paymentApi.createOrder(
					this.selectedPackage,
					this.payMethod
				)

				switch (this.payMethod) {
					case 'wechat':
						await this.wechatPay(order)
						break
					case 'alipay':
						await this.alipayPay(order)
						break
					case 'paypal':
						await this.paypalPay(order)
						break
					case 'stripe':
						await this.stripePay(order)
						break
				}
			} catch (e) {
				uni.showToast({ title: e.message || '支付失败', icon: 'none' })
			} finally {
				this.paying = false
			}
		},

		async wechatPay(order) {
			// #ifdef MP-WEIXIN
			const payment = await paymentApi.wechatPay(order.id)
			uni.requestPayment({
				provider: 'wxpay',
				...payment,
				success: () => this.handlePaySuccess(),
				fail: () => uni.showToast({ title: '支付取消', icon: 'none' })
			})
			// #endif
			// #ifdef H5
			uni.showToast({ title: '微信支付开发中', icon: 'none' })
			// #endif
		},

		async alipayPay(order) {
			uni.showToast({ title: '支付宝支付开发中', icon: 'none' })
		},

		async paypalPay(order) {
			const result = await paymentApi.paypal(order.id)
			if (result.paypalUrl) {
				// #ifdef H5
				window.location.href = result.paypalUrl
				// #endif
			}
		},

		async stripePay(order) {
			uni.showToast({ title: '信用卡支付开发中', icon: 'none' })
		},

		handlePaySuccess() {
			uni.showToast({ title: '支付成功', icon: 'success' })
			this.$store.dispatch('user/updateBalance', this.balance + this.currentPackage.count)
			setTimeout(() => {
				uni.navigateBack()
			}, 1500)
		}
	}
}
</script>

<style lang="scss" scoped>
.payment-page {
	min-height: 100vh;
	background: #F8F8F8;
	padding-bottom: 160rpx;
}

	.balance-card {
	margin: 24rpx 32rpx;
	background: linear-gradient(135deg, #007AFF 0%, #0056B3 100%);
	border-radius: 24rpx;
	padding: 40rpx;
	display: flex;
	justify-content: space-between;
	align-items: center;

	.balance-info {
		.balance-label {
			font-size: 28rpx;
			color: rgba(255, 255, 255, 0.9);
			display: block;
			margin-bottom: 12rpx;
		}

		.balance-value {
			display: flex;
			align-items: baseline;

			.balance-num {
				font-size: 64rpx;
				font-weight: 700;
				color: #FFFFFF;
			}

			.balance-unit {
				font-size: 28rpx;
				color: rgba(255, 255, 255, 0.9);
				margin-left: 8rpx;
			}
		}
	}

	.balance-icon {
		font-size: 80rpx;
	}
}

.section {
	padding: 24rpx 32rpx;

	.section-title {
		font-size: 32rpx;
		font-weight: 600;
		color: #333333;
		margin-bottom: 24rpx;
	}
}

.package-grid {
	display: grid;
	grid-template-columns: repeat(2, 1fr);
	gap: 20rpx;

	.package-item {
		background: #FFFFFF;
		border-radius: 24rpx;
		padding: 32rpx 24rpx;
		text-align: center;
		border: 4rpx solid transparent;
		transition: all 0.3s;

		&.selected {
			border-color: #007AFF;
			background: #E8F4FF;
		}

		.package-count {
			font-size: 48rpx;
			font-weight: 700;
			color: #007AFF;
		}

		.package-unit {
			font-size: 24rpx;
			color: #666666;
			margin-bottom: 16rpx;
		}

		.package-price {
			display: flex;
			align-items: baseline;
			justify-content: center;

			.price-symbol {
				font-size: 24rpx;
				color: #FF3B30;
			}

			.price-num {
				font-size: 40rpx;
				font-weight: 600;
				color: #FF3B30;
			}
		}

		.package-original {
			font-size: 22rpx;
			color: #999999;
			text-decoration: line-through;
			margin-top: 8rpx;
		}
	}
}

.pay-methods {
	background: #FFFFFF;
	border-radius: 24rpx;
	overflow: hidden;

	.pay-method {
		display: flex;
		align-items: center;
		padding: 32rpx;
		border-bottom: 1px solid #F2F2F7;

		&:last-child {
			border-bottom: none;
		}

		&.selected {
			background: #E8F4FF;
		}

		.method-icon {
			width: 48rpx;
			height: 48rpx;
			margin-right: 20rpx;
		}

		.method-name {
			flex: 1;
			font-size: 28rpx;
			color: #333333;
		}

		.method-check {
			width: 40rpx;
			height: 40rpx;
			border-radius: 50%;
			background: #E5E5E5;
			display: flex;
			align-items: center;
			justify-content: center;
			font-size: 24rpx;
			color: #FFFFFF;

			text {
				color: #FFFFFF;
			}
		}

		&.selected .method-check {
			background: #007AFF;
		}
	}
}

.bottom-actions {
	position: fixed;
	bottom: 0;
	left: 0;
	right: 0;
	display: flex;
	align-items: center;
	padding: 24rpx 32rpx;
	padding-bottom: calc(24rpx + env(safe-area-inset-bottom));
	background: #FFFFFF;
	box-shadow: 0 -4rpx 12rpx rgba(0, 0, 0, 0.05);

	.total-info {
		flex: 1;

		.total-label {
			font-size: 26rpx;
			color: #666666;
		}

		.total-price {
			font-size: 40rpx;
			font-weight: 600;
			color: #FF3B30;
		}
	}

	.pay-btn {
		width: 240rpx;
		height: 88rpx;
		background: linear-gradient(135deg, #007AFF 0%, #0056CC 100%);
		color: #FFFFFF;
		font-size: 32rpx;
		font-weight: 600;
		border-radius: 44rpx;
		border: none;
		display: flex;
		align-items: center;
		justify-content: center;

		&::after {
			border: none;
		}
	}
}
</style>
