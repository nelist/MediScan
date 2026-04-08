/**
 * 上传组件
 */

export default {
	props: {
		value: {
			type: Array,
			default: () => []
		},
		maxCount: {
			type: Number,
			default: 9
		},
		disabled: {
			type: Boolean,
			default: false
		}
	},
	data() {
		return {
			fileList: []
		}
	},
	watch: {
		value: {
			immediate: true,
			handler(val) {
				this.fileList = val || []
			}
		}
	},
	methods: {
		chooseImage() {
			if (this.disabled) return
			if (this.fileList.length >= this.maxCount) {
				uni.showToast({ title: `最多上传${this.maxCount}张`, icon: 'none' })
				return
			}
			
			const count = this.maxCount - this.fileList.length
			uni.chooseImage({
				count,
				sizeType: ['compressed'],
				sourceType: ['album'],
				success: (res) => {
					this.handleFiles(res.tempFiles)
				}
			})
		},
		
		handleFiles(files) {
			files.forEach(file => {
				const item = {
					id: Date.now() + Math.random(),
					path: file.path || file.url,
					name: file.name || '',
					size: file.size || 0,
					status: 'pending'
				}
				this.fileList.push(item)
				this.$emit('input', this.fileList)
				this.$emit('change', item)
			})
		},
		
		removeFile(index) {
			if (this.disabled) return
			this.fileList.splice(index, 1)
			this.$emit('input', this.fileList)
		},
		
		previewImage(index) {
			const urls = this.fileList.map(f => f.path)
			uni.previewImage({
				current: index,
				urls
			})
		}
	},
	template: `
		<view class="ms-upload">
			<view class="upload-list">
				<view 
					v-for="(item, index) in fileList" 
					:key="item.id"
					class="upload-item"
				>
					<image 
						class="item-image" 
						:src="item.path" 
						mode="aspectFill"
						@click="previewImage(index)"
					></image>
					<view v-if="!disabled" class="item-remove" @click="removeFile(index)">×</view>
					<view v-if="item.status === 'uploading'" class="item-mask">
						<text>上传中</text>
					</view>
				</view>
				
				<view 
					v-if="fileList.length < maxCount && !disabled" 
					class="upload-add"
					@click="chooseImage"
				>
					<text class="add-icon">+</text>
					<text class="add-text">添加图片</text>
				</view>
			</view>
		</view>
	`
}
