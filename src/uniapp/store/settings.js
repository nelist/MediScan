/**
 * 设置状态管理
 */

export default {
	namespaced: true,
	
	state: () => ({
		locale: uni.getStorageSync('locale') || 'zh-CN',
		notifications: {
			analysisComplete: true,
			recheckReminder: true,
			healthTips: false
		},
		privacy: {
			faceUnlock: false,
			gesturePassword: false
		},
		cacheSize: 0
	}),
	
	getters: {
		currentLocale: state => state.locale,
		isChinese: state => state.locale === 'zh-CN',
		notificationSettings: state => state.notifications,
		privacySettings: state => state.privacy
	},
	
	mutations: {
		SET_LOCALE(state, locale) {
			state.locale = locale
			uni.setStorageSync('locale', locale)
		},
		SET_NOTIFICATION(state, { key, value }) {
			state.notifications[key] = value
		},
		SET_PRIVACY(state, { key, value }) {
			state.privacy[key] = value
		},
		SET_CACHE_SIZE(state, size) {
			state.cacheSize = size
		}
	},
	
	actions: {
		setLocale({ commit }, locale) {
			commit('SET_LOCALE', locale)
		},
		
		updateNotification({ commit }, payload) {
			commit('SET_NOTIFICATION', payload)
		},
		
		updatePrivacy({ commit }, payload) {
			commit('SET_PRIVACY', payload)
		},
		
		async clearCache({ commit }) {
			try {
				await uni.clearStorage()
				commit('SET_CACHE_SIZE', 0)
				return true
			} catch (e) {
				console.error('Clear cache failed:', e)
				return false
			}
		},
		
		async calculateCacheSize({ commit }) {
			try {
				const info = await uni.getStorageInfo()
				commit('SET_CACHE_SIZE', info.currentSize)
				return info.currentSize
			} catch (e) {
				return 0
			}
		}
	}
}
