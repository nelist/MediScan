/**
 * MediScan - 医疗影像 AI 诊断分析 APP
 * API 请求封装
 */

import BASE_URL from './config.js'

const request = (options) => {
	return new Promise((resolve, reject) => {
		const token = uni.getStorageSync('token')
		
		uni.request({
			url: BASE_URL + options.url,
			method: options.method || 'GET',
			data: options.data || {},
			header: {
				'Content-Type': 'application/json',
				'Authorization': token ? `Bearer ${token}` : '',
				'Accept-Language': uni.getStorageSync('locale') || 'zh-CN',
				...options.header
			},
			success: (res) => {
				if (res.statusCode === 200 && res.data) {
					if (res.data.code === 200) {
						resolve(res.data)
					} else if (res.data.code === 401) {
						uni.removeStorageSync('token')
						uni.reLaunch({ url: '/pages/auth/login' })
						reject(new Error(res.data.message || '未授权'))
					} else {
						reject(new Error(res.data.message || '请求失败'))
					}
				} else {
					reject(new Error(res.errMsg || '网络请求失败'))
				}
			},
			fail: (err) => {
				uni.showToast({
					title: '网络连接失败',
					icon: 'none'
				})
				reject(err)
			}
		})
	})
}

export const get = (url, data, options = {}) => {
	return request({ url, method: 'GET', data, ...options })
}

export const post = (url, data, options = {}) => {
	return request({ url, method: 'POST', data, ...options })
}

export const put = (url, data, options = {}) => {
	return request({ url, method: 'PUT', data, ...options })
}

export const del = (url, data, options = {}) => {
	return request({ url, method: 'DELETE', data, ...options })
}

export const upload = (filePath, options = {}) => {
	return new Promise((resolve, reject) => {
		const token = uni.getStorageSync('token')
		const type = options.type || 'image'
		
		uni.uploadFile({
			url: BASE_URL + `/api/upload/${type}`,
			filePath: filePath,
			name: 'file',
			header: {
				'Authorization': token ? `Bearer ${token}` : ''
			},
			formData: options.formData || {},
			success: (res) => {
				const data = JSON.parse(res.data)
				if (data.code === 200) {
					resolve(data.data)
				} else {
					reject(new Error(data.message))
				}
			},
			fail: reject
		})
	})
}

export default {
	get,
	post,
	put,
	del,
	upload
}
