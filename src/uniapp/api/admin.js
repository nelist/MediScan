/**
 * 管理后台 API
 */

import BASE_URL from '@/utils/config.js'

export const adminApi = {
	// 管理员登录
	login(username, password) {
		return adminRequest('/api/admin/login', 'POST', { username, password })
	},
	
	// 获取仪表盘统计
	getDashboardStats() {
		return adminRequest('/api/admin/dashboard/stats')
	},
	
	// 获取用户列表
	getUserList(params) {
		return adminRequest('/api/admin/users', 'GET', params)
	},
	
	// 获取用户详情
	getUserDetail(userId) {
		return adminRequest(`/api/admin/users/${userId}`)
	},
	
	// 封禁/解封用户
	toggleUserBan(userId, banned) {
		return adminRequest(`/api/admin/users/${userId}/ban`, 'POST', { banned })
	},
	
	// 获取报告列表
	getReportList(params) {
		return adminRequest('/api/admin/reports', 'GET', params)
	},
	
	// 删除报告
	deleteReport(reportId) {
		return adminRequest(`/api/admin/reports/${reportId}/delete`, 'POST')
	},
	
	// 获取充值套餐列表
	getPackageList() {
		return adminRequest('/api/admin/packages')
	},
	
	// 创建套餐
	createPackage(data) {
		return adminRequest('/api/admin/packages', 'POST', data)
	},
	
	// 更新套餐
	updatePackage(id, data) {
		return adminRequest(`/api/admin/packages/${id}`, 'POST', data)
	},
	
	// 删除套餐
	deletePackage(id) {
		return adminRequest(`/api/admin/packages/${id}/delete`, 'POST')
	},
	
	// 获取配置信息
	getConfig() {
		return adminRequest('/api/admin/config')
	},
	
	// 更新免费次数配置
	updateFreeQuotaConfig(data) {
		return adminRequest('/api/admin/config/free-quota', 'POST', data)
	},
	
	// 获取充值记录
	getRechargeList(params) {
		return adminRequest('/api/admin/recharges', 'GET', params)
	}
}

const adminRequest = (url, method = 'GET', data = {}) => {
	return new Promise((resolve, reject) => {
		const token = uni.getStorageSync('adminToken')
		
		uni.request({
			url: BASE_URL + url,
			method,
			data,
			header: {
				'Content-Type': 'application/json',
				'Authorization': token ? `Bearer ${token}` : ''
			},
			success: (res) => {
				if (res.statusCode === 200 && res.data) {
					if (res.data.code === 200) {
						resolve(res.data)
					} else if (res.data.code === 401) {
						uni.removeStorageSync('adminToken')
						uni.reLaunch({ url: '/pages/admin/login' })
						reject(new Error(res.data.message || '未授权'))
					} else {
						reject(new Error(res.data.message || '请求失败'))
					}
				} else {
					reject(new Error(res.errMsg || '网络请求失败'))
				}
			},
			fail: (err) => {
				uni.showToast({ title: '网络连接失败', icon: 'none' })
				reject(err)
			}
		})
	})
}
