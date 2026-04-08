/**
 * 支付相关 API
 */

import { get, post } from '@/utils/request.js'

export const paymentApi = {
	// 获取账户余额
	getBalance() {
		return get('/api/payment/balance')
	},
	
	// 获取充值套餐列表
	getPackages() {
		return get('/api/payment/packages')
	},
	
	// 创建支付订单
	createOrder(packageId, payMethod, currency = 'CNY') {
		return post('/api/payment/create-order', {
			package_id: packageId,
			pay_method: payMethod,
			currency
		})
	},
	
	// 微信支付
	wechatPay(orderId) {
		return post('/api/payment/wechat', { orderId })
	},
	
	// 支付宝支付
	alipay(orderId) {
		return post('/api/payment/alipay', { orderId })
	},
	
	// PayPal 支付
	paypal(orderId) {
		return post('/api/payment/paypal', { orderId })
	},
	
	// Stripe 支付
	stripe(orderId, paymentMethodId) {
		return post('/api/payment/stripe', { orderId, payment_method_id: paymentMethodId })
	},
	
	// 查询订单状态
	getOrderStatus(orderId) {
		return get(`/api/payment/order/${orderId}`)
	},
	
	// 获取充值记录
	getRechargeHistory(params) {
		return get('/api/payment/history', params)
	},
	
	// 申请退款
	applyRefund(orderId, reason) {
		return post('/api/payment/refund', { orderId, reason })
	}
}
