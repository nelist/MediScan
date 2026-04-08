<template>
	<view class="upload-page">
		<!-- 上传区域 -->
		<view class="upload-area" @click="chooseImage">
			<view v-if="images.length === 0" class="upload-placeholder">
				<uni-icons type="plus" size="60" color="#007AFF"></uni-icons>
				<text class="placeholder-text">拍照上传</text>
				<text class="placeholder-sub">或从相册选择</text>
				<text class="placeholder-format">支持 JPG、PNG、DICOM 格式</text>
			</view>
			<view v-else class="image-preview">
				<image 
					v-for="(img, index) in images" 
					:key="index"
					:src="img.path"
					mode="aspectFill"
					class="preview-image"
					@click="previewImage(index)"
				></image>
				<view v-if="images.length < maxCount" class="add-more" @click.stop="chooseImage">
					<uni-icons type="plus" size="30" color="#999999"></uni-icons>
				</view>
			</view>
		</view>

		<!-- 模型选择 -->
		<view class="model-section">
			<text class="section-title">选择分析模型</text>
			<view class="model-list">
				<view 
					v-for="item in modelOptions" 
					:key="item.value"
					class="model-item"
					:class="{ active: selectedModel === item.value }"
					@click="selectedModel = item.value"
				>
					<view class="model-header">
						<text class="model-name">{{ item.name }}</text>
						<text class="model-badge" :class="'badge-' + item.value">{{ item.badge }}</text>
					</view>
					<text class="model-desc">{{ item.desc }}</text>
				</view>
			</view>
		</view>

		<!-- 影像信息 -->
		<view class="info-section">
			<view class="info-item">
				<text class="info-label">检查部位</text>
				<input 
					class="info-input" 
					v-model="formData.checkPart"
					placeholder="如：胸部、腹部、头部"
				/>
			</view>
			<view class="info-item">
				<text class="info-label">检查时间</text>
				<picker 
					mode="date" 
					:value="formData.checkTime"
					@change="onDateChange"
				>
					<view class="info-input">
						<text :class="{ placeholder: !formData.checkTime }">
							{{ formData.checkTime || '请选择检查时间' }}
						</text>
					</view>
				</picker>
			</view>
			<view class="info-item">
				<text class="info-label">备注说明</text>
				<textarea 
					class="info-textarea" 
					v-model="formData.remarks"
					placeholder="如有其他症状或情况说明，请在此填写"
					maxlength="200"
				/>
			</view>
		</view>

		<!-- 提示信息 -->
		<view class="tips-section">
			<view class="tip-item">
				<text class="tip-icon">💡</text>
				<text class="tip-text">请上传清晰的医学影像，以便获得更准确的分析结果</text>
			</view>
			<view class="tip-item">
				<text class="tip-icon">🔒</text>
				<text class="tip-text">您的影像数据将严格加密，仅用于 AI 分析</text>
			</view>
		</view>

		<!-- 底部按钮 -->
		<view class="bottom-actions">
			<button class="analyze-btn" @click="startAnalyze" :loading="uploading">
				继续分析
			</button>
		</view>

		<!-- 清晰度警告 -->
		<view v-if="showSharpnessWarning" class="warning-toast">
			<text>图片清晰度较低，建议重新上传</text>
		</view>
	</view>
</template>

<script>
import { uploadApi } from '@/api/upload.js'

export default {
	data() {
		return {
			maxCount: 9,
			images: [],
			uploading: false,
			showSharpnessWarning: false,
			selectedModel: 'basic',
			modelOptions: [
				{ value: 'basic', name: '基础模型', badge: '免费', desc: '快速分析，适合常规检查' },
				{ value: 'advanced', name: '高级模型', badge: '推荐', desc: '深度分析，准确率更高' },
				{ value: 'expert', name: '专家模型', badge: 'VIP', desc: '顶级专家会诊级分析' }
			],
			formData: {
				checkPart: '',
				checkTime: '',
				remarks: ''
			}
		}
	},
	methods: {
		chooseImage() {
			if (this.images.length >= this.maxCount) {
				uni.showToast({ title: `最多上传${this.maxCount}张`, icon: 'none' })
				return
			}

			const count = this.maxCount - this.images.length
			uni.chooseImage({
				count,
				sizeType: ['compressed'],
				sourceType: ['album', 'camera'],
				success: (res) => {
					res.tempFiles.forEach(file => {
						this.images.push({
							path: file.path,
							name: file.name || '',
							size: file.size || 0,
							status: 'pending'
						})
					})
					this.checkSharpness()
				}
			})
		},

		previewImage(index) {
			const urls = this.images.map(img => img.path)
			uni.previewImage({
				current: index,
				urls
			})
		},

		checkSharpness() {
			// 简单检测：文件太小可能不清晰
			const avgSize = this.images.reduce((sum, img) => sum + (img.size || 0), 0) / this.images.length
			if (avgSize < 50000) { // 小于50KB
				this.showSharpnessWarning = true
				setTimeout(() => {
					this.showSharpnessWarning = false
				}, 3000)
			}
		},

		onDateChange(e) {
			this.formData.checkTime = e.detail.value
		},

		async startAnalyze() {
			if (this.images.length === 0) {
				uni.showToast({ title: '请先上传影像', icon: 'none' })
				return
			}

			// 检查登录状态
			if (!this.$store.getters['user/isLoggedIn']) {
				uni.navigateTo({ url: '/pages/auth/login' })
				return
			}

			// 刷新余额信息
			await this.$store.dispatch('user/loadAccountInfo')

			// 检查余额
			const hasBalance = this.$store.getters['user/hasEnoughBalance']
			if (!hasBalance) {
				uni.showModal({
					title: '余额不足',
					content: '您的免费次数已用完，请先充值',
					confirmText: '去充值',
					success: (res) => {
						if (res.confirm) {
							uni.navigateTo({ url: '/pages/payment/index' })
						}
					}
				})
				return
			}

			this.uploading = true

			try {
				// 上传图片
				const uploadedImages = []
				for (const img of this.images) {
					const res = await uploadApi.uploadImage(img.path, {
						checkPart: this.formData.checkPart,
						checkTime: this.formData.checkTime
					})
					// 后端返回 PascalCase，前端转为 camelCase
					uploadedImages.push({
						url: res.url || res.Url,
						fileName: res.fileName || res.FileName,
						fileSize: res.fileSize || res.FileSize
					})
				}

				// 保存分析配置
				this.$store.dispatch('analysis/updateAnalysisConfig', {
					modelTier: this.selectedModel,
					checkPart: this.formData.checkPart,
					checkTime: this.formData.checkTime,
					remarks: this.formData.remarks,
					images: uploadedImages
				})

				// 跳转到分析页面
				uni.navigateTo({ url: '/pages/analysis/processing' })
			} catch (e) {
				uni.showToast({ title: e.message || '上传失败', icon: 'none' })
			} finally {
				this.uploading = false
			}
		}
	}
}
</script>

<style lang="scss" scoped>
$primary-color: #007AFF;
$teal-color: #00BFA5;
$bg-color: #F5F7FA;
$card-bg: #FFFFFF;
$text-primary: #1A1A1A;

.upload-page {
	min-height: 100vh;
	background: $bg-color;
	padding-bottom: 200rpx;
}

.upload-area {
	margin: 32rpx;
	min-height: 400rpx;
	background: $card-bg;
	border-radius: 24rpx;
	border: 2rpx dashed rgba(0, 122, 255, 0.3);
	display: flex;
	align-items: center;
	justify-content: center;
	
	.upload-placeholder {
		display: flex;
		flex-direction: column;
		align-items: center;
		padding: 60rpx 0;
		
		.placeholder-icon {
			font-size: 80rpx;
			color: $primary-color;
			margin-bottom: 24rpx;
		}
		
		.placeholder-text {
			font-size: 32rpx;
			font-weight: 600;
			color: $text-primary;
			margin-bottom: 8rpx;
		}
		
		.placeholder-sub {
			font-size: 26rpx;
			color: #666666;
			margin-bottom: 16rpx;
		}
		
		.placeholder-format {
			font-size: 22rpx;
			color: #999999;
		}
	}
}

.model-section {
	padding: 32rpx;

	.section-title {
		display: block;
		font-size: 32rpx;
		font-weight: 600;
		color: #333333;
		margin-bottom: 24rpx;
	}

	.model-list {
		display: flex;
		flex-direction: column;
		gap: 16rpx;
	}

	.model-item {
		padding: 24rpx;
		background: #F8F8F8;
		border-radius: 16rpx;
		border: 2rpx solid transparent;
		transition: all 0.3s;

		&.active {
			background: #E8F4FF;
			border-color: #007AFF;
		}

		.model-header {
			display: flex;
			align-items: center;
			margin-bottom: 8rpx;
		}

		.model-name {
			font-size: 30rpx;
			font-weight: 600;
			color: #333333;
		}

		.model-badge {
			margin-left: 12rpx;
			padding: 4rpx 12rpx;
			border-radius: 8rpx;
			font-size: 20rpx;
			color: #FFFFFF;

			&.badge-basic {
				background: #34C759;
			}

			&.badge-advanced {
				background: #007AFF;
			}

			&.badge-expert {
				background: #FF9500;
			}
		}

		.model-desc {
			font-size: 24rpx;
			color: #666666;
		}
	}
}

.info-section {

	.upload-placeholder {
		display: flex;
		flex-direction: column;
		align-items: center;
		padding: 64rpx;

		.placeholder-icon {
			font-size: 120rpx;
			margin-bottom: 24rpx;
		}

		.placeholder-text {
			font-size: 32rpx;
			color: #333333;
			font-weight: 500;
		}

		.placeholder-sub {
			font-size: 26rpx;
			color: #666666;
			margin-top: 8rpx;
		}

		.placeholder-format {
			font-size: 24rpx;
			color: #999999;
			margin-top: 16rpx;
		}
	}

	.image-preview {
		display: grid;
		grid-template-columns: repeat(3, 1fr);
		gap: 16rpx;
		padding: 24rpx;

		.preview-image {
			width: 100%;
			aspect-ratio: 1;
			border-radius: 16rpx;
		}

		.add-more {
			width: 100%;
			aspect-ratio: 1;
			background: #FFFFFF;
			border-radius: 16rpx;
			display: flex;
			align-items: center;
			justify-content: center;
			font-size: 64rpx;
			color: #CCCCCC;
		}
	}
}

.info-section {
	padding: 32rpx;

	.info-item {
		margin-bottom: 32rpx;

		.info-label {
			display: block;
			font-size: 28rpx;
			color: #333333;
			font-weight: 500;
			margin-bottom: 16rpx;
		}

		.info-input {
			height: 88rpx;
			background: #F8F8F8;
			border-radius: 16rpx;
			padding: 0 24rpx;
			font-size: 28rpx;
			display: flex;
			align-items: center;

			.placeholder {
				color: #CCCCCC;
			}
		}

		.info-textarea {
			width: 100%;
			height: 160rpx;
			background: #F8F8F8;
			border-radius: 16rpx;
			padding: 24rpx;
			font-size: 28rpx;
			box-sizing: border-box;
		}
	}
}

.tips-section {
	padding: 0 32rpx;

	.tip-item {
		display: flex;
		align-items: flex-start;
		padding: 16rpx 0;

		.tip-icon {
			font-size: 28rpx;
			margin-right: 12rpx;
		}

		.tip-text {
			font-size: 24rpx;
			color: #666666;
			flex: 1;
			line-height: 1.5;
		}
	}
}

.bottom-actions {
	position: fixed;
	bottom: 0;
	left: 0;
	right: 0;
	padding: 24rpx 32rpx;
	padding-bottom: calc(24rpx + env(safe-area-inset-bottom));
	background: #FFFFFF;
	box-shadow: 0 -4rpx 12rpx rgba(0, 0, 0, 0.05);

	.analyze-btn {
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

.warning-toast {
	position: fixed;
	top: 200rpx;
	left: 32rpx;
	right: 32rpx;
	background: #FFF3E0;
	padding: 24rpx;
	border-radius: 16rpx;
	text-align: center;

	text {
		font-size: 28rpx;
		color: #FF9500;
	}
}
</style>
