/**
 * 空状态组件
 */

export default {
	props: {
		type: {
			type: String,
			default: 'noData'
		},
		text: {
			type: String,
			default: ''
		},
		subText: {
			type: String,
			default: ''
		},
		showButton: {
			type: Boolean,
			default: false
		},
		buttonText: {
			type: String,
			default: '去操作'
		}
	},
	computed: {
		iconClass() {
			const icons = {
				noData: '📋',
				noReport: '📄',
				noNetwork: '📡',
				noResult: '🔍',
				error: '❌'
			}
			return icons[this.type] || icons.noData
		},
		defaultText() {
			const texts = {
				noData: '暂无数据',
				noReport: '暂无报告',
				noNetwork: '网络连接失败',
				noResult: '未找到结果',
				error: '出错了'
			}
			return texts[this.type] || texts.noData
		},
		defaultSubText() {
			const texts = {
				noData: '请稍后再试',
				noReport: '开始您的第一次分析',
				noNetwork: '请检查网络后重试',
				noResult: '换个关键词试试',
				error: '请稍后重试'
			}
			return texts[this.type] || ''
		}
	},
	methods: {
		handleClick() {
			this.$emit('click')
		}
	},
	template: `
		<view class="ms-empty">
			<view class="empty-icon">{{ iconClass }}</view>
			<text class="empty-text">{{ text || defaultText }}</text>
			<text v-if="subText || defaultSubText" class="empty-subtext">{{ subText || defaultSubText }}</text>
			<button v-if="showButton" class="empty-button" @click="handleClick">
				{{ buttonText }}
			</button>
		</view>
	`
}
