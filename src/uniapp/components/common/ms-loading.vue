/**
 * 加载状态组件
 */

export default {
	props: {
		show: {
			type: Boolean,
			default: true
		},
		type: {
			type: String,
			default: 'full'
		},
		text: {
			type: String,
			default: ''
		},
		icon: {
			type: String,
			default: ''
		}
	},
	data() {
		return {
			defaultText: '加载中...',
			defaultTextEn: 'Loading...'
		}
	},
	template: `
		<view v-if="show" class="ms-loading" :class="'ms-loading--' + type">
			<view class="loading-content">
				<view class="loading-spinner">
					<view class="spinner-circle"></view>
				</view>
				<text class="loading-text">{{ text || defaultText }}</text>
			</view>
		</view>
	`
}
