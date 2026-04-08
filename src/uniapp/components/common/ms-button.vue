/**
 * 通用按钮组件
 */

export default {
	props: {
		type: {
			type: String,
			default: 'primary'
		},
		size: {
			type: String,
			default: 'default'
		},
		disabled: {
			type: Boolean,
			default: false
		},
		loading: {
			type: Boolean,
			default: false
		},
		plain: {
			type: Boolean,
			default: false
		},
		shape: {
			type: String,
			default: 'round'
		},
		icon: {
			type: String,
			default: ''
		},
		lang: {
			type: String,
			default: 'zh-CN'
		}
	},
	data() {
		return {
			buttonText: ''
		}
	},
	watch: {
		lang: {
			immediate: true,
			handler(val) {
				this.updateText()
			}
		}
	},
	methods: {
		updateText() {
			const texts = {
				'zh-CN': {
					primary: '确认',
					default: '取消',
					success: '成功',
					warning: '警告',
					error: '重试'
				},
				'en-US': {
					primary: 'Confirm',
					default: 'Cancel',
					success: 'Success',
					warning: 'Warning',
					error: 'Retry'
				}
			}
			const localeTexts = texts[this.lang] || texts['zh-CN']
			this.buttonText = localeTexts[this.type] || localeTexts.primary
		},
		handleClick(e) {
			if (!this.disabled && !this.loading) {
				this.$emit('click', e)
			}
		}
	},
	template: `
		<button
			class="ms-button"
			:class="[
				'ms-button--' + type,
				'ms-button--' + size,
				'ms-button--' + shape,
				{ 'is-disabled': disabled, 'is-loading': loading, 'is-plain': plain }
			]"
			:disabled="disabled || loading"
			@click="handleClick"
		>
			<text v-if="loading" class="loading-icon">⟳</text>
			<text v-else-if="icon" class="icon">{{ icon }}</text>
			<slot></slot>
		</button>
	`
}
