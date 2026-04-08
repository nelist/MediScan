<template>
	<view class="medical-record-page">
		<!-- 个人信息 -->
		<view class="section-card">
			<view class="card-header">
				<text class="card-title">个人信息</text>
				<view class="edit-btn" @click="editPersonalInfo">
					<uni-icons type="compose" size="16" color="#007AFF"></uni-icons>
					<text>编辑</text>
				</view>
			</view>
			<view class="info-grid">
				<view class="info-item">
					<text class="label">姓名</text>
					<text class="value">{{ medicalRecord.name || '未填写' }}</text>
				</view>
				<view class="info-item" @click="editGender">
					<text class="label">性别</text>
					<text class="value">{{ genderText }}</text>
				</view>
				<view class="info-item" @click="editAge">
					<text class="label">年龄</text>
					<text class="value">{{ medicalRecord.age || '未填写' }}</text>
				</view>
				<view class="info-item">
					<text class="label">手机号</text>
					<text class="value">{{ phone || '未绑定' }}</text>
				</view>
			</view>
		</view>

		<!-- 既往病史 -->
		<view class="section-card">
			<view class="card-header">
				<text class="card-title">既往病史</text>
				<view class="edit-btn" @click="addHistory">
					<uni-icons type="plus" size="16" color="#007AFF"></uni-icons>
					<text>添加</text>
				</view>
			</view>
			<view class="tag-list">
				<view v-if="medicalRecord.pastHistory && medicalRecord.pastHistory.length > 0">
					<view 
						v-for="(item, index) in medicalRecord.pastHistory" 
						:key="index"
						class="tag-item"
					>
						<text>{{ item }}</text>
						<uni-icons class="tag-delete" type="close" size="14" color="#999999" @click="removeHistory(index)"></uni-icons>
					</view>
				</view>
				<text v-else class="empty-text">暂无既往病史</text>
			</view>
		</view>

		<!-- 过敏史 -->
		<view class="section-card">
			<view class="card-header">
				<text class="card-title">过敏史</text>
				<view class="edit-btn" @click="addAllergy">
					<uni-icons type="plus" size="16" color="#007AFF"></uni-icons>
					<text>添加</text>
				</view>
			</view>
			<view class="tag-list">
				<view v-if="medicalRecord.allergyHistory && medicalRecord.allergyHistory.length > 0">
					<view 
						v-for="(item, index) in medicalRecord.allergyHistory" 
						:key="index"
						class="tag-item allergy"
					>
						<text>{{ item }}</text>
						<uni-icons class="tag-delete" type="close" size="14" color="#999999" @click="removeAllergy(index)"></uni-icons>
					</view>
				</view>
				<text v-else class="empty-text">暂无过敏史</text>
			</view>
		</view>

		<!-- 保存按钮 -->
		<view class="save-section">
			<button class="save-btn" @click="saveRecord">
				保存
			</button>
		</view>
	</view>
</template>

<script>
import { authApi } from '@/api/auth.js'

export default {
	data() {
		return {
			medicalRecord: {
				name: '',
				gender: 0,
				age: 0,
				pastHistory: [],
				allergyHistory: []
			}
		}
	},
	computed: {
		genderText() {
			const texts = { 0: '未知', 1: '男', 2: '女' }
			return texts[this.medicalRecord.gender] || '未知'
		},
		phone() {
			return this.$store.getters['user/phone']
		}
	},
	async onLoad() {
		await this.loadUserInfo()
		this.loadRecord()
	},
	methods: {
		async loadUserInfo() {
			try {
				const res = await authApi.getUserInfo()
				if (res.data) {
					this.$store.commit('user/SET_USER_INFO', res.data)
				}
			} catch (e) {
				console.error('loadUserInfo error:', e)
			}
		},

		loadRecord() {
			const saved = uni.getStorageSync('medicalRecord')
			if (saved) {
				this.medicalRecord = saved
				return
			}
			const userInfo = this.$store.state.user.userInfo
			console.log('userInfo in loadRecord:', userInfo)
			if (userInfo) {
				this.medicalRecord.name = userInfo.nickname || ''
				this.medicalRecord.gender = userInfo.gender ?? 0
				const birthday = userInfo.birthday
				console.log('birthday:', birthday)
				if (birthday) {
					const birthDate = new Date(birthday)
					console.log('birthDate:', birthDate, 'valid:', !isNaN(birthDate.getTime()))
					if (!isNaN(birthDate.getTime())) {
						const today = new Date()
						let age = today.getFullYear() - birthDate.getFullYear()
						const m = today.getMonth() - birthDate.getMonth()
						if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
							age--
						}
						this.medicalRecord.age = age
						console.log('age:', age)
					}
				}
			}
		},

		editPersonalInfo() {
			uni.showModal({
				title: '编辑姓名',
				placeholderText: '请输入姓名',
				editable: true,
				content: this.medicalRecord.name || '',
				success: (res) => {
					if (res.confirm && res.content) {
						this.medicalRecord.name = res.content
					}
				}
			})
		},

		editGender() {
			uni.showActionSheet({
				itemList: ['未知', '男', '女'],
				success: (res) => {
					this.medicalRecord.gender = res.tapIndex
				}
			})
		},

		editAge() {
			uni.showModal({
				title: '编辑年龄',
				placeholderText: '请输入年龄',
				editable: true,
				content: String(this.medicalRecord.age || ''),
				success: (res) => {
					if (res.confirm && res.content) {
						const age = parseInt(res.content)
						if (!isNaN(age) && age > 0 && age < 150) {
							this.medicalRecord.age = age
						}
					}
				}
			})
		},

		addHistory() {
			uni.showModal({
				title: '添加既往病史',
				placeholderText: '请输入既往病史',
				editable: true,
				success: (res) => {
					if (res.confirm && res.content) {
						this.medicalRecord.pastHistory.push(res.content)
					}
				}
			})
		},

		removeHistory(index) {
			this.medicalRecord.pastHistory.splice(index, 1)
		},

		addAllergy() {
			uni.showModal({
				title: '添加过敏史',
				placeholderText: '请输入过敏史',
				editable: true,
				success: (res) => {
					if (res.confirm && res.content) {
						this.medicalRecord.allergyHistory.push(res.content)
					}
				}
			})
		},

		removeAllergy(index) {
			this.medicalRecord.allergyHistory.splice(index, 1)
		},

		saveRecord() {
			uni.setStorageSync('medicalRecord', this.medicalRecord)
			uni.showToast({ 
				title: '保存成功', 
				icon: 'success' 
			})
			setTimeout(() => {
				uni.navigateBack()
			}, 1000)
		}
	}
}
</script>

<style lang="scss" scoped>
.medical-record-page {
	min-height: 100vh;
	background: #F8F8F8;
}

.section-card {
	margin: 24rpx 32rpx;
	background: #FFFFFF;
	border-radius: 24rpx;
	padding: 32rpx;

	&:first-of-type {
		margin-top: 0;
	}

	.card-header {
		display: flex;
		justify-content: space-between;
		align-items: center;
		margin-bottom: 24rpx;

		.card-title {
			font-size: 32rpx;
			font-weight: 600;
			color: #333333;
		}

		.edit-btn {
			font-size: 28rpx;
			color: #007AFF;
		}
	}
}

.info-grid {
	display: grid;
	grid-template-columns: repeat(2, 1fr);
	gap: 32rpx;

	.info-item {
		.label {
			font-size: 24rpx;
			color: #999999;
			display: block;
			margin-bottom: 8rpx;
		}

		.value {
			font-size: 28rpx;
			color: #333333;
		}
	}
}

.tag-list {
	.tag-item {
		display: inline-flex;
		align-items: center;
		background: #E8F4FF;
		padding: 16rpx 20rpx;
		border-radius: 32rpx;
		margin-right: 16rpx;
		margin-bottom: 16rpx;
		font-size: 28rpx;
		color: #007AFF;

		.tag-delete {
			margin-left: 12rpx;
			font-size: 32rpx;
			color: #999999;

			&:active {
				color: #FF3B30;
			}
		}

		&.allergy {
			background: #FFF4E5;
			color: #FF9500;
		}
	}

	.empty-text {
		font-size: 26rpx;
		color: #999999;
	}
}

.save-section {
	padding: 32rpx;

	.save-btn {
		width: 100%;
		height: 96rpx;
		background: linear-gradient(135deg, #007AFF 0%, #0056CC 100%);
		color: #FFFFFF;
		font-size: 32rpx;
		font-weight: 600;
		border-radius: 48rpx;
		border: none;

		&::after {
			border: none;
		}
	}
}
</style>
