<template>
	<view class="edit-page">
		<view class="form-section">
			<!-- 头像 -->
			<view class="form-item avatar-item">
				<text class="form-label">头像</text>
				<view class="avatar-wrapper" @click="changeAvatar">
					<image :src="formData.avatar || '/static/default-avatar.png'" mode="aspectFill" class="avatar-img"></image>
					<text class="change-icon">e</text>
				</view>
			</view>

			<!-- 昵称 -->
			<view class="form-item">
				<text class="form-label">昵称</text>
				<input 
					v-model="formData.nickname" 
					class="form-input" 
					placeholder="请输入昵称"
					maxlength="20"
				/>
			</view>

			<!-- 手机号 -->
			<view class="form-item">
				<text class="form-label">手机号</text>
				<input 
					v-model="formData.phone" 
					class="form-input" 
					placeholder="请输入手机号"
					type="number"
					maxlength="11"
				/>
			</view>

			<!-- 性别 -->
			<view class="form-item">
				<text class="form-label">性别</text>
				<view class="gender-select">
					<view 
						class="gender-option" 
						:class="{ active: formData.gender === 1 }"
						@click="formData.gender = 1"
					>
						<text>男</text>
					</view>
					<view 
						class="gender-option" 
						:class="{ active: formData.gender === 2 }"
						@click="formData.gender = 2"
					>
						<text>女</text>
					</view>
				</view>
			</view>

			<!-- 生日 -->
			<view class="form-item">
				<text class="form-label">生日</text>
				<picker mode="date" :value="formData.birthday" @change="onBirthdayChange">
					<view class="picker-value">
						<text>{{ formData.birthday || '请选择生日' }}</text>
						<text class="picker-arrow">›</text>
					</view>
				</picker>
			</view>
		</view>

		<!-- 保存按钮 -->
		<view class="save-section">
			<button class="save-btn" @click="saveProfile">
				保存
			</button>
		</view>
	</view>
</template>

<script>
 import { authApi } from '@/api/auth.js'
 import { uploadApi } from '@/api/upload.js'

 export default {
 	data() {
 		return {
 			formData: {
 				nickname: '',
 				phone: '',
 				gender: 0,
 				birthday: '',
 				avatar: ''
 			}
 		}
 	},
 	onLoad() {
 		this.loadUserInfo()
 	},
 	methods: {
 		loadUserInfo() {
 			const userInfo = this.$store.state.user.userInfo
 			if (userInfo) {
 				this.formData = {
 					nickname: userInfo.nickname || '',
 					phone: userInfo.phone || '',
 					gender: userInfo.gender ?? 0,
 					birthday: userInfo.birthday || '',
 					avatar: userInfo.avatar || ''
 				}
 			}
 		},

 		onBirthdayChange(e) {
 			this.formData.birthday = e.detail.value
 		},

 		changeAvatar() {
 			uni.chooseImage({
 				count: 1,
 				sizeType: ['compressed'],
 				sourceType: ['album', 'camera'],
 				success: async (res) => {
 					const tempFile = res.tempFilePaths[0]
 					uni.showLoading({ title: '上传中...' })
 					
 					try {
 						const uploadRes = await uploadApi.uploadImage(tempFile)
 						this.formData.avatar = uploadRes.url
 						uni.hideLoading()
 						uni.showToast({ title: '上传成功', icon: 'success' })
 					} catch (e) {
 						uni.hideLoading()
 						uni.showToast({ title: '上传失败', icon: 'none' })
 					}
 				}
 			})
 		},

		async saveProfile() {
			if (!this.formData.nickname.trim()) {
				uni.showToast({ title: '请输入昵称', icon: 'none' })
				return
			}

			uni.showLoading({ title: '保存中...' })

			try {
				const res = await authApi.updateProfile(this.formData)
				
				if (res.code === 200) {
					this.$store.dispatch('user/updateUserInfo', this.formData)
					uni.hideLoading()
					uni.showToast({ title: '保存成功', icon: 'success' })
					setTimeout(() => {
						this.goBack()
					}, 1000)
				} else {
					uni.hideLoading()
					uni.showToast({ title: res.message || '保存失败', icon: 'none' })
				}
			} catch (e) {
				uni.hideLoading()
				uni.showToast({ title: '保存失败', icon: 'none' })
			}
		}
	}
}
</script>

<style lang="scss" scoped>
.edit-page {
	min-height: 100vh;
	background: #F8F8F8;
}

.form-section {
	background: #FFFFFF;
	margin-top: 24rpx;
}

.form-item {
	display: flex;
	align-items: center;
	padding: 32rpx;
	border-bottom: 1px solid #F2F2F2;

	&:last-child {
		border-bottom: none;
	}

	.form-label {
		width: 160rpx;
		font-size: 30rpx;
		color: #333333;
	}

	.form-input {
		flex: 1;
		font-size: 30rpx;
		color: #333333;
		text-align: right;
	}
}

.avatar-item {
	justify-content: space-between;

	.avatar-wrapper {
		position: relative;
		width: 120rpx;
		height: 120rpx;
		border-radius: 50%;
		overflow: hidden;

		.avatar-img {
			width: 100%;
			height: 100%;
		}

		.change-icon {
			position: absolute;
			bottom: 0;
			left: 0;
			right: 0;
			background: rgba(0, 0, 0, 0.5);
			color: #FFFFFF;
			font-size: 20rpx;
			text-align: center;
			padding: 6rpx 0;
		}
	}
}

.gender-select {
	flex: 1;
	display: flex;
	justify-content: flex-end;
	gap: 24rpx;

	.gender-option {
		padding: 12rpx 32rpx;
		border-radius: 32rpx;
		background: #F8F8F8;
		color: #666666;
		font-size: 28rpx;
		border: 2rpx solid transparent;

		&.active {
			background: #E8F4FF;
			color: #007AFF;
			border-color: #007AFF;
		}
	}
}

.picker-value {
	flex: 1;
	display: flex;
	justify-content: flex-end;
	align-items: center;

	text {
		font-size: 30rpx;
		color: #333333;
	}

	.picker-arrow {
		font-size: 36rpx;
		color: #CCCCCC;
		margin-left: 8rpx;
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
