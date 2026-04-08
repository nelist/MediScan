/**
 * 通用卡片组件
 */

export default {
	props: {
		title: {
			type: String,
			default: ''
		},
		subtitle: {
			type: String,
			default: ''
		},
		shadow: {
			type: Boolean,
			default: true
		},
		radius: {
			type: Boolean,
			default: true
		},
		padding: {
			type: Boolean,
			default: true
		},
		hover: {
			type: Boolean,
			default: false
		}
	},
	methods: {
		handleClick() {
			this.$emit('click')
		}
	},
	template: `
		<view 
			class="ms-card"
			:class="{ 'is-shadow': shadow, 'is-radius': radius, 'is-hover': hover }"
			@click="handleClick"
		>
			<view v-if="title || subtitle || $slots.header" class="card-header">
				<slot name="header">
					<view v-if="title" class="card-title">{{ title }}</view>
					<view v-if="subtitle" class="card-subtitle">{{ subtitle }}</view>
				</slot>
			</view>
			<view class="card-body" :class="{ 'no-padding': !padding }">
				<slot></slot>
			</view>
			<view v-if="$slots.footer" class="card-footer">
				<slot name="footer"></slot>
			</view>
		</view>
	`
}
