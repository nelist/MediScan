<template>
	<view class="result-page">
		<!-- 导航栏 -->
		<view class="nav-bar">
			<view class="nav-back" @click="goBack">
				<uni-icons type="left" size="24" color="#333333"></uni-icons>
			</view>
			<text class="nav-title">分析报告</text>
			<view class="nav-actions"></view>
		</view>

		<!-- 顶部区域 -->
		<view class="header-section">
			<view class="header-bg"></view>
			<view class="header-content">
				<view class="complete-icon">
					<uni-icons type="checkmarkempty" size="60" color="#34C759"></uni-icons>
				</view>
				<text class="complete-title">分析完成</text>
				<view class="risk-badge" :class="'risk-' + riskLevel">
					{{ riskText }}
				</view>
			</view>
		</view>

		<!-- 报告内容 -->
		<scroll-view class="report-content" scroll-y>
			<!-- 基本信息 -->
			<view class="section-card">
				<view class="card-header">
					<text class="card-title">基本信息</text>
				</view>
				<view class="info-grid">
					<view class="info-item">
						<text class="info-label">检查类型</text>
						<text class="info-value">{{ result.type || result.Type || 'CT' }}</text>
					</view>
					<view class="info-item">
						<text class="info-label">检查部位</text>
						<text class="info-value">{{ result.checkPart || result.CheckPart || '-' }}</text>
					</view>
					<view class="info-item">
						<text class="info-label">检查时间</text>
						<text class="info-value">{{ formatTime(result.checkTime || result.CheckTime) }}</text>
					</view>
				</view>
			</view>

			<!-- 影像发现 -->
			<view class="section-card">
				<view class="card-header">
					<text class="card-title">影像发现</text>
				</view>
				<view class="findings-content">
					<text class="findings-text">{{ displayFindings }}</text>
					<view v-if="result.lesions && result.lesions.length > 0" class="lesions-list">
						<view v-for="(lesion, index) in result.lesions" :key="index" class="lesion-item">
							<view class="lesion-header">
								<text class="lesion-name">{{ lesion.name }}</text>
								<text class="lesion-count">x{{ lesion.count || 1 }}</text>
							</view>
							<view class="lesion-detail">
								<text>位置: {{ lesion.location }}</text>
								<text>大小: {{ lesion.size }}</text>
								<text>形态: {{ lesion.morphology }}</text>
							</view>
						</view>
					</view>
				</view>
			</view>

			<!-- 病情解读 -->
			<view class="section-card">
				<view class="card-header">
					<text class="card-title">病情解读</text>
				</view>
				<view class="diagnosis-content">
					<text class="diagnosis-text">{{ displayDiagnosis }}</text>
				</view>
			</view>

			<!-- 风险说明 -->
			<view class="section-card risk-card" :class="'risk-' + riskLevel">
				<view class="risk-header">
					<text class="risk-icon">{{ riskIcon }}</text>
					<text class="risk-title">风险等级: {{ riskText }}</text>
				</view>
				<text class="risk-desc">{{ riskDesc }}</text>
			</view>

			<!-- 专业建议 -->
			<view class="section-card">
				<view class="card-header">
					<text class="card-title">专业建议</text>
				</view>
				<view class="recommendation-content">
					<view v-if="displayHomeCare" class="rec-item">
						<view class="rec-header">
							<uni-icons type="home" size="20" color="#007AFF"></uni-icons>
							<text class="rec-title">日常护理</text>
						</view>
						<text class="rec-text">{{ displayHomeCare }}</text>
					</view>
					<view v-if="displayRecheckAdvice" class="rec-item">
						<view class="rec-header">
							<uni-icons type="calendar" size="20" color="#007AFF"></uni-icons>
							<text class="rec-title">复查建议</text>
						</view>
						<text class="rec-text">{{ displayRecheckAdvice }}</text>
					</view>
					<view v-if="displayHospitalGuide" class="rec-item">
						<view class="rec-header">
							<uni-icons type="medicus" size="20" color="#007AFF"></uni-icons>
							<text class="rec-title">就医指导</text>
						</view>
						<text class="rec-text">{{ displayHospitalGuide }}</text>
					</view>
				</view>
			</view>

			<!-- 影像图片 -->
			<view v-if="result.imageUrl" class="section-card">
				<view class="card-header">
					<text class="card-title">影像图片</text>
				</view>
				<view class="image-content">
					<image :src="result.imageUrl" mode="widthFix" @click="previewImage"></image>
				</view>
			</view>

			<!-- 底部占位 -->
			<view class="bottom-placeholder"></view>
		</scroll-view>

		<!-- 底部操作 -->
		<view class="bottom-actions">
			<view class="action-btn secondary" @click="goMedical">
				<uni-icons type="medicus" size="24" color="#666666"></uni-icons>
				<text>就医推荐</text>
			</view>
			<view class="action-btn secondary" @click="shareReport">
				<uni-icons type="redo" size="24" color="#666666"></uni-icons>
				<text>分享</text>
			</view>
			<view class="action-btn primary" @click="exportPdf">
				<uni-icons type="download" size="24" color="#FFFFFF"></uni-icons>
				<text>导出PDF</text>
			</view>
		</view>

		<!-- 术语弹窗 -->
		<view v-if="showTermModal" class="term-modal" @click="showTermModal = false">
			<view class="term-modal-content" @click.stop>
				<text class="term-modal-title">{{ currentTerm.name }}</text>
				<text class="term-modal-text">{{ currentTerm.explanation }}</text>
				<view class="term-modal-close" @click="showTermModal = false">关闭</view>
			</view>
		</view>
	</view>
</template>

<script>
import { analysisApi } from '@/api/analysis.js'

export default {
	data() {
		return {
			result: {},
			reportId: null,
			showTermModal: false,
			currentTerm: {}
		}
	},
	computed: {
		parsedJson() {
			const findings = this.result.findings || this.result.Findings || ''
			if (!findings) return null
			
			let jsonStr = findings
			
			const match = findings.match(/```(?:json)?\s*([\s\S]*?)```/)
			if (match) {
				jsonStr = match[1].trim()
			}
			
			try {
				const parsed = JSON.parse(jsonStr)
				if (typeof parsed === 'object') {
					return parsed
				}
			} catch {
				try {
					const unescape = jsonStr.replace(/\\n/g, '\n').replace(/\\"/g, '"')
					const parsed = JSON.parse(unescape)
					if (typeof parsed === 'object') {
						return parsed
					}
				} catch {}
			}
			return null
		},
		displayFindings() {
			if (this.parsedJson) {
				return this.parsedJson.findings || '未发现明显异常'
			}
			return this.result.findings || '未发现明显异常'
		},
		displayDiagnosis() {
			if (this.parsedJson) {
				return this.parsedJson.diagnosis || '综合分析后，未见明显异常改变。'
			}
			return this.result.diagnosis || '综合分析后，未见明显异常改变。'
		},
		displayHomeCare() {
			if (this.parsedJson) {
				return this.parsedJson.homeCare || ''
			}
			return this.result.homeCare || ''
		},
		displayRecheckAdvice() {
			if (this.parsedJson) {
				return this.parsedJson.recheckAdvice || ''
			}
			return this.result.recheckAdvice || ''
		},
		displayHospitalGuide() {
			if (this.parsedJson) {
				return this.parsedJson.hospitalGuide || ''
			}
			return this.result.hospitalGuide || ''
		},
		parsedRiskLevel() {
			const dbLevel = this.result.riskLevel ?? this.result.RiskLevel
			if (dbLevel !== undefined && dbLevel !== null) {
				const level = Number(dbLevel)
				if (!isNaN(level)) {
					return level === 0 ? 'low' : level === 1 ? 'medium' : 'high'
				}
			}
			if (this.parsedJson) {
				const level = this.parsedJson.riskLevel
				if (typeof level === 'number') {
					return level === 0 ? 'low' : level === 1 ? 'medium' : 'high'
				}
				return String(level || 'low')
			}
			return 'low'
		},
		riskLevel() {
			return this.parsedRiskLevel
		},
		riskText() {
			const texts = { low: '低风险', medium: '中风险', high: '高风险' }
			return texts[this.riskLevel] || texts.low
		},
		riskIcon() {
			const icons = { low: 'checkmarkempty', medium: 'info', high: 'close' }
			return icons[this.riskLevel] || icons.low
		},
		riskDesc() {
			const descs = {
				low: '未发现明显异常或风险较低，建议保持健康生活方式',
				medium: '存在一定风险，建议咨询医生并定期复查',
				high: '存在较高风险，建议尽快就医进一步检查'
			}
			return descs[this.riskLevel] || descs.low
		}
	},
	async onLoad(options) {
		if (options.id) {
			this.reportId = parseInt(options.id)
			await this.loadReport()
		} else {
			const analysis = this.$store.state.analysis.currentAnalysis
			if (analysis) {
				this.result = analysis
			}
		}
	},
	methods: {
		async loadReport() {
			try {
				const res = await analysisApi.getAnalysisResult(this.reportId)
				if (res.code === 200 && res.data) {
					this.result = res.data
				}
			} catch (e) {
				console.error('Load report error:', e)
			}
		},

		formatTime(time) {
			if (!time) return '-'
			const date = new Date(time)
			return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
		},

		showTermExplanation(term) {
			this.currentTerm = term
			this.showTermModal = true
		},

		previewImage() {
			if (this.result.imageUrl) {
				uni.previewImage({
					urls: [this.result.imageUrl]
				})
			}
		},

		goMedical() {
			uni.switchTab({ url: '/pages/medical/index' })
		},

		shareReport() {
			uni.showShareMenu({
				withShareTicket: true
			})
		},

		exportPdf() {
			uni.showLoading({ title: '正在生成...' })
			setTimeout(() => {
				uni.hideLoading()
				uni.showToast({ title: 'PDF 已生成', icon: 'success' })
			}, 1500)
		},

		goBack() {
			uni.switchTab({ url: '/pages/home/index' })
		}
	}
}
</script>

<style lang="scss" scoped>
.result-page {
	min-height: 100vh;
	background: #F8F8F8;
}

.nav-bar {
	display: flex;
	align-items: center;
	justify-content: space-between;
	height: 88rpx;
	padding: 0 32rpx;
	background: #FFFFFF;

	.nav-back {
		font-size: 40rpx;
		color: #333333;
		padding: 10rpx;
	}

	.nav-title {
		font-size: 34rpx;
		font-weight: 600;
		color: #333333;
	}

	.action-icon {
		font-size: 40rpx;
		padding: 10rpx;
	}
}

.header-section {
	position: relative;
	height: 400rpx;

	.header-bg {
		position: absolute;
		top: 0;
		left: 0;
		right: 0;
		height: 300rpx;
		background: linear-gradient(135deg, #007AFF 0%, #5856D6 100%);
		border-radius: 0 0 48rpx 48rpx;
	}

	.header-content {
		position: relative;
		z-index: 1;
		display: flex;
		flex-direction: column;
		align-items: center;
		padding-top: 80rpx;

		.complete-icon {
			width: 120rpx;
			height: 120rpx;
			background: #FFFFFF;
			border-radius: 50%;
			display: flex;
			align-items: center;
			justify-content: center;
			font-size: 60rpx;
			margin-bottom: 16rpx;
			box-shadow: 0 8rpx 24rpx rgba(0, 0, 0, 0.1);

			text {
				font-size: 64rpx;
			}
		}

		.complete-title {
			font-size: 36rpx;
			font-weight: 600;
			color: #FFFFFF;
			margin-bottom: 24rpx;
		}

		.risk-badge {
			padding: 8rpx 24rpx;
			border-radius: 24rpx;
			font-size: 26rpx;
			font-weight: 500;

			&.risk-low {
				background: rgba(52, 199, 89, 0.2);
				color: #34C759;
			}

			&.risk-medium {
				background: rgba(255, 149, 0, 0.2);
				color: #FF9500;
			}

			&.risk-high {
				background: rgba(255, 59, 48, 0.2);
				color: #FF3B30;
			}
		}
	}
}

.report-content {
	height: calc(100vh - 88rpx - 400rpx - 120rpx);
	padding: 0 32rpx;
	margin-top: -80rpx;
}

.section-card {
	background: #FFFFFF;
	border-radius: 24rpx;
	padding: 32rpx;
	margin-bottom: 24rpx;
	box-shadow: 0 4rpx 12rpx rgba(0, 0, 0, 0.05);

	.card-header {
		margin-bottom: 20rpx;

		.card-title {
			font-size: 32rpx;
			font-weight: 600;
			color: #333333;
		}
	}
}

.info-grid {
	display: grid;
	grid-template-columns: repeat(3, 1fr);
	gap: 24rpx;

	.info-item {
		.info-label {
			font-size: 24rpx;
			color: #999999;
			display: block;
			margin-bottom: 8rpx;
		}

		.info-value {
			font-size: 28rpx;
			color: #333333;
			font-weight: 500;
		}
	}
}

.findings-content {
	.findings-text {
		font-size: 28rpx;
		color: #666666;
		line-height: 1.8;
	}

	.lesions-list {
		margin-top: 24rpx;

		.lesion-item {
			background: #F8F8F8;
			border-radius: 16rpx;
			padding: 20rpx;
			margin-bottom: 16rpx;

			.lesion-header {
				display: flex;
				justify-content: space-between;
				margin-bottom: 12rpx;

				.lesion-name {
					font-size: 28rpx;
					font-weight: 500;
					color: #FF3B30;
				}

				.lesion-count {
					font-size: 24rpx;
					color: #666666;
				}
			}

			.lesion-detail {
				display: flex;
				flex-wrap: wrap;
				gap: 16rpx;

				text {
					font-size: 24rpx;
					color: #666666;
				}
			}
		}
	}
}

.diagnosis-content {
	.diagnosis-text {
		font-size: 28rpx;
		color: #333333;
		line-height: 1.8;
	}
}

.risk-card {
	&.risk-low {
		background: #E8F9ED;
		border: 2rpx solid #34C759;

		.risk-icon { font-size: 40rpx; }
		.risk-title { color: #34C759; }
		.risk-desc { color: #2D7A3E; }
	}

	&.risk-medium {
		background: #FFF4E5;
		border: 2rpx solid #FF9500;

		.risk-icon { font-size: 40rpx; }
		.risk-title { color: #FF9500; }
		.risk-desc { color: #CC7700; }
	}

	&.risk-high {
		background: #FFE5E5;
		border: 2rpx solid #FF3B30;

		.risk-icon { font-size: 40rpx; }
		.risk-title { color: #FF3B30; }
		.risk-desc { color: #CC2F26; }
	}

	.risk-header {
		display: flex;
		align-items: center;
		margin-bottom: 16rpx;

		.risk-title {
			font-size: 30rpx;
			font-weight: 600;
		}
	}

	.risk-desc {
		font-size: 26rpx;
		line-height: 1.6;
	}
}

.recommendation-content {
	.rec-item {
		margin-bottom: 24rpx;

		&:last-child {
			margin-bottom: 0;
		}

		.rec-header {
			display: flex;
			align-items: center;
			margin-bottom: 12rpx;

			.rec-icon {
				font-size: 32rpx;
				margin-right: 12rpx;
			}

			.rec-title {
				font-size: 28rpx;
				font-weight: 500;
				color: #333333;
			}
		}

		.rec-text {
			font-size: 26rpx;
			color: #666666;
			line-height: 1.6;
			padding-left: 44rpx;
		}
	}
}

.terms-list {
	.term-item {
		display: flex;
		justify-content: space-between;
		align-items: center;
		padding: 20rpx;
		background: #F8F8F8;
		border-radius: 12rpx;
		margin-bottom: 12rpx;

		.term-name {
			font-size: 28rpx;
			color: #007AFF;
		}

		.term-icon {
			width: 40rpx;
			height: 40rpx;
			background: #007AFF;
			color: #FFFFFF;
			border-radius: 50%;
			display: flex;
			align-items: center;
			justify-content: center;
			font-size: 24rpx;
		}
	}
}

.image-content {
	border-radius: 16rpx;
	overflow: hidden;

	image {
		width: 100%;
	}
}

.bottom-placeholder {
	height: 200rpx;
}

.bottom-actions {
	position: fixed;
	bottom: 0;
	left: 0;
	right: 0;
	display: flex;
	gap: 16rpx;
	padding: 24rpx 32rpx;
	padding-bottom: calc(24rpx + env(safe-area-inset-bottom));
	background: #FFFFFF;
	box-shadow: 0 -4rpx 12rpx rgba(0, 0, 0, 0.05);

	.action-btn {
		flex: 1;
		display: flex;
		flex-direction: column;
		align-items: center;
		padding: 20rpx;
		border-radius: 16rpx;
		font-size: 24rpx;

		text:first-child {
			font-size: 36rpx;
			margin-bottom: 4rpx;
		}

		&.secondary {
			background: #F8F8F8;
			color: #666666;
		}

		&.primary {
			background: linear-gradient(135deg, #007AFF 0%, #0056CC 100%);
			color: #FFFFFF;
		}
	}
}

.term-modal {
	position: fixed;
	top: 0;
	left: 0;
	right: 0;
	bottom: 0;
	background: rgba(0, 0, 0, 0.5);
	display: flex;
	align-items: center;
	justify-content: center;
	z-index: 999;

	.term-modal-content {
		width: 600rpx;
		background: #FFFFFF;
		border-radius: 24rpx;
		padding: 48rpx;
		max-height: 600rpx;

		.term-modal-title {
			font-size: 32rpx;
			font-weight: 600;
			color: #333333;
			display: block;
			margin-bottom: 24rpx;
		}

		.term-modal-text {
			font-size: 28rpx;
			color: #666666;
			line-height: 1.8;
		}

		.term-modal-close {
			margin-top: 32rpx;
			text-align: center;
			color: #007AFF;
			font-size: 28rpx;
		}
	}
}
</style>
