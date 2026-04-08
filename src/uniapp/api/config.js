/**
 * 系统配置相关 API
 */

import { get, post } from '@/utils/request.js'

export const configApi = {
	// 获取系统配置
	getSystemConfig() {
		return get('/api/config/system')
	},
	
	// 更新系统配置（后台使用）
	updateSystemConfig(data) {
		return post('/api/config/system', data)
	},
	
	// 获取免费次数配置
	getFreeQuotaConfig() {
		return get('/api/config/free-quota')
	},
	
	// 更新免费次数配置（后台使用）
	updateFreeQuotaConfig(data) {
		return post('/api/config/free-quota', data)
	},
	
	// 获取用户协议
	getUserProtocol(locale = 'zh-CN') {
		return get('/api/config/protocol/user', { locale })
	},
	
	// 获取隐私政策
	getPrivacyPolicy(locale = 'zh-CN') {
		return get('/api/config/protocol/privacy', { locale })
	},
	
	// 获取医疗免责声明
	getMedicalDisclaimer(locale = 'zh-CN') {
		return get('/api/config/protocol/disclaimer', { locale })
	}
}
