<template>
	<view class="protocol-page">
		<!-- 顶部导航 -->
		<view class="nav-bar">
			<view class="nav-back" @click="goBack">
				<text>←</text>
			</view>
			<text class="nav-title">{{ pageTitle }}</text>
			<view class="nav-placeholder"></view>
		</view>

		<!-- 协议内容 -->
		<scroll-view class="protocol-content" scroll-y>
			<view class="protocol-body">
				<!-- 用户协议 -->
				<template v-if="protocolType === 'user'">
					<view class="chapter">
						<text class="chapter-title">一、服务条款的确认和接受</text>
						<text class="chapter-content">
							欢迎使用 MediScan AI 医疗影像诊断服务。在您使用本服务之前，请仔细阅读本协议的所有条款。一旦您开始使用本服务，即表示您已充分理解并同意接受本协议的全部内容。
						</text>
					</view>
					<view class="chapter">
						<text class="chapter-title">二、服务内容</text>
						<text class="chapter-content">
							MediScan 提供基于人工智能技术的医疗影像分析服务，包括但不限于 CT、X光、B超等医学影像的智能识别和分析。本服务仅作为医疗辅助参考，不替代专业医生的诊断。
						</text>
					</view>
					<view class="chapter">
						<text class="chapter-title">三、用户责任</text>
						<text class="chapter-content">
							1. 用户应保证上传的影像资料来源合法，不侵犯他人隐私；
							2. 用户不得利用本服务从事任何违法活动；
							3. 用户应妥善保管账户信息，因个人原因导致的损失由用户自行承担。
						</text>
					</view>
				</template>

				<!-- 隐私政策 -->
				<template v-else-if="protocolType === 'privacy'">
					<view class="chapter">
						<text class="chapter-title">一、信息收集</text>
						<text class="chapter-content">
							我们收集您在使用服务时主动提供的信息，包括但不限于：基本信息（姓名、联系方式）、医疗档案信息、上传的医学影像资料等。
						</text>
					</view>
					<view class="chapter">
						<text class="chapter-title">二、信息使用</text>
						<text class="chapter-content">
							您的信息将用于：提供和优化服务、分析医学影像、生成诊断报告、改进产品功能等。我们承诺不会将您的个人信息用于任何商业目的。
						</text>
					</view>
					<view class="chapter">
						<text class="chapter-title">三、信息保护</text>
						<text class="chapter-content">
							我们采用业界领先的安全技术来保护您的数据安全，包括数据加密传输、加密存储、访问控制等措施，确保您的医疗数据安全。
						</text>
					</view>
				</template>

				<!-- 医疗免责声明 -->
				<template v-else-if="protocolType === 'disclaimer'">
					<view class="chapter">
						<text class="chapter-title">一、重要声明</text>
						<text class="chapter-content">
							MediScan 提供的 AI 智能分析服务仅作为医疗辅助参考工具，不构成医疗诊断意见，不能替代专业医疗人员的诊断和建议。
						</text>
					</view>
					<view class="chapter">
						<text class="chapter-title">二、使用限制</text>
						<text class="chapter-content">
							1. 本服务不能用于紧急医疗情况；
							2. 如有任何健康疑虑，请立即就医；
							3. 在做出任何医疗决定之前，请务必咨询专业医生。
						</text>
					</view>
					<view class="chapter">
						<text class="chapter-title">三、责任免除</text>
						<text class="chapter-content">
							因使用本服务而导致的任何直接或间接损失，我们不承担责任。用户需自行承担使用本服务的风险，并对自己的健康决策负责。
						</text>
					</view>
				</template>
			</view>
		</scroll-view>
	</view>
</template>

<script>
import { configApi } from '@/api/config.js'

export default {
	data() {
		return {
			protocolType: 'user',
			protocolContent: ''
		}
	},
	computed: {
		pageTitle() {
			const titles = {
				user: '用户协议',
				privacy: '隐私政策',
				disclaimer: '医疗免责声明'
			}
			return titles[this.protocolType] || '协议'
		}
	},
	onLoad(options) {
		if (options.type) {
			this.protocolType = options.type
		}
		this.loadProtocol()
	},
	methods: {
		goBack() {
			uni.navigateBack()
		},

		async loadProtocol() {
			try {
				const locale = uni.getStorageSync('locale') || 'zh-CN'
				let content = ''

				switch (this.protocolType) {
					case 'user':
						content = await configApi.getUserProtocol(locale)
						break
					case 'privacy':
						content = await configApi.getPrivacyPolicy(locale)
						break
					case 'disclaimer':
						content = await configApi.getMedicalDisclaimer(locale)
						break
				}

				this.protocolContent = content
			} catch (e) {
				// 使用内置内容
				console.log('Use built-in protocol content')
			}
		}
	}
}
</script>

<style lang="scss" scoped>
.protocol-page {
	min-height: 100vh;
	background: #FFFFFF;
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

	.nav-placeholder {
		width: 60rpx;
	}
}

.protocol-content {
	height: calc(100vh - 88rpx);
	padding: 32rpx;
}

.protocol-body {
	.chapter {
		margin-bottom: 48rpx;

		.chapter-title {
			font-size: 32rpx;
			font-weight: 600;
			color: #333333;
			display: block;
			margin-bottom: 20rpx;
		}

		.chapter-content {
			font-size: 28rpx;
			color: #666666;
			line-height: 2;
			display: block;
		}
	}
}
</style>
