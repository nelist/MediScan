/**
 * 用户状态管理
 */

import { authApi } from '@/api/auth.js'

export default {
	namespaced: true,
	
	state: () => ({
		userInfo: null,
		token: uni.getStorageSync('token') || '',
		isGuest: uni.getStorageSync('isGuest') || false,
		balance: 0,
		freeTimes: 0
	}),
	
	getters: {
		isLoggedIn: state => !!state.token && !state.isGuest,
		isGuestUser: state => state.isGuest,
		userId: state => state.userInfo?.id,
		nickname: state => state.userInfo?.nickname || state.userInfo?.name || '',
		avatar: state => state.userInfo?.avatar || '/static/default-avatar.png',
		phone: state => state.userInfo?.phone || '',
		email: state => state.userInfo?.email || '',
		hasEnoughBalance: state => state.balance > 0 || state.freeTimes > 0
	},
	
	mutations: {
		SET_USER_INFO(state, userInfo) {
			state.userInfo = userInfo
			if (userInfo) {
				uni.setStorageSync('userInfo', userInfo)
				if (userInfo.balance !== undefined) {
					state.balance = userInfo.balance
					uni.setStorageSync('balance', userInfo.balance)
				}
				if (userInfo.freeTimes !== undefined) {
					state.freeTimes = userInfo.freeTimes
					uni.setStorageSync('freeTimes', userInfo.freeTimes)
				}
			}
		},
		SET_TOKEN(state, token) {
			state.token = token
			if (token) {
				uni.setStorageSync('token', token)
			} else {
				uni.removeStorageSync('token')
			}
		},
		SET_GUEST(state, isGuest) {
			state.isGuest = isGuest
			uni.setStorageSync('isGuest', isGuest)
		},
		SET_BALANCE(state, balance) {
			state.balance = balance
			uni.setStorageSync('balance', balance)
		},
		SET_FREE_TIMES(state, times) {
			state.freeTimes = times
			uni.setStorageSync('freeTimes', times)
		},
		DECREASE_BALANCE(state, amount) {
			state.balance = Math.max(0, state.balance - amount)
		},
		DECREASE_FREE_TIMES(state) {
			state.freeTimes = Math.max(0, state.freeTimes - 1)
		},
		CLEAR_USER(state) {
			state.userInfo = null
			state.token = ''
			state.isGuest = false
			state.balance = 0
			state.freeTimes = 0
			uni.removeStorageSync('token')
			uni.removeStorageSync('userInfo')
			uni.removeStorageSync('isGuest')
			uni.removeStorageSync('balance')
			uni.removeStorageSync('freeTimes')
		}
	},
	
	actions: {
		async login({ commit, dispatch }, { token, userInfo }) {
			commit('SET_TOKEN', token)
			commit('SET_USER_INFO', userInfo)
			commit('SET_GUEST', false)
			await dispatch('loadAccountInfo')
		},
		
		async guestLogin({ commit }) {
			commit('SET_GUEST', true)
			commit('SET_TOKEN', 'guest_token')
		},
		
		async logout({ commit }) {
			commit('CLEAR_USER')
		},
		
		async updateUserInfo({ commit }, userInfo) {
			commit('SET_USER_INFO', userInfo)
		},
		
		async updateBalance({ commit }, balance) {
			commit('SET_BALANCE', balance)
		},
		
		async updateFreeTimes({ commit }, times) {
			commit('SET_FREE_TIMES', times)
		},
		
		async consumeCredit({ commit, state }) {
			if (state.freeTimes > 0) {
				commit('DECREASE_FREE_TIMES')
				return 'free'
			} else if (state.balance > 0) {
				commit('DECREASE_BALANCE', 1)
				return 'balance'
			}
			return null
		},
		
		async loadUserInfo({ commit }) {
			try {
				const res = await authApi.getUserInfo()
				if (res.data) {
					commit('SET_USER_INFO', res.data)
				}
			} catch (e) {
				const userInfo = uni.getStorageSync('userInfo')
				if (userInfo) {
					commit('SET_USER_INFO', userInfo)
				}
			}
		},
		
		async loadAccountInfo({ commit }) {
			try {
				const res = await authApi.getAccountInfo()
				if (res.data) {
					commit('SET_BALANCE', res.data.balance)
					commit('SET_FREE_TIMES', res.data.freeTimes)
					return { balance: res.data.balance, freeTimes: res.data.freeTimes }
				}
			} catch (e) {
				const balance = uni.getStorageSync('balance') || 0
				const freeTimes = uni.getStorageSync('freeTimes') || 0
				commit('SET_BALANCE', balance)
				commit('SET_FREE_TIMES', freeTimes)
				return { balance, freeTimes }
			}
		}
	}
}
