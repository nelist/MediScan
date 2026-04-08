/**
 * 认证相关 API
 */

import { get, post } from '@/utils/request.js'

export const authApi = {
	// 发送手机验证码
	sendPhoneCode(phone) {
		return post('/api/auth/sendPhoneCode', { phone })
	},
	
	// 手机号登录
	phoneLogin(phone, code) {
		return post('/api/auth/phoneLogin', { phone, code })
	},
	
	// 发送邮箱验证码
	sendEmailCode(email) {
		return post('/api/auth/sendEmailCode', { email })
	},
	
	// 邮箱注册 (Supabase)
	emailRegister(email, password) {
		return post('/api/auth/register/email', { email, password })
	},
	
	// 邮箱登录
	emailLogin(email, password) {
		return post('/api/auth/login/email', { email, password })
	},
	
	// 微信登录
	wechatLogin(code) {
		return post('/api/auth/login/wechat', { code })
	},
	
	// 获取用户信息
	getUserInfo() {
		return get('/api/auth/userInfo')
	},
	
	// 更新用户信息
	updateUserInfo(data) {
		return post('/api/auth/userInfo', data)
	},
	
	// 更新个人资料
	updateProfile(data) {
		return post('/api/auth/updateProfile', data)
	},
	
	// 退出登录
	logout() {
		return post('/api/auth/logout')
	},
	
	// 获取账户信息（余额、免费次数）
	getAccountInfo() {
		return get('/api/auth/accountInfo')
	}
}
