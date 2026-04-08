<template>
	<view class="admin-page">
		<admin-sidebar 
			:collapsed="sidebarCollapsed" 
			:currentMenu="currentMenu"
			:menus="menus"
			@menu-click="switchMenu"
			@logout="handleLogout"
		></admin-sidebar>

		<view class="main-content">
			<view class="header">
				<view class="header-left">
					<view class="collapse-btn" @click="sidebarCollapsed = !sidebarCollapsed">
						<uni-icons :type="sidebarCollapsed ? 'bars' : 'back'" size="20" color="#606266"></uni-icons>
					</view>
					<text class="page-title">套餐管理</text>
				</view>
				<view class="header-right">
					<view class="admin-badge">
						<uni-icons type="person-filled" size="18" color="#00A870"></uni-icons>
						<text class="admin-name">{{ adminName }}</text>
					</view>
				</view>
			</view>

			<scroll-view class="content-body" scroll-y="true">
				<view class="page-section">
					<view class="section-header">
						<text class="section-title">套餐列表</text>
						<view class="add-btn" @click="openPackageModal()">
							<uni-icons type="plusempty" size="14" color="#FFFFFF"></uni-icons>
							<text>添加套餐</text>
						</view>
					</view>
					
					<view v-if="loading" class="loading-state">
						<uni-load-more status="loading" iconType="circle"></uni-load-more>
					</view>
					
					<view v-else-if="packages.length > 0" class="packages-grid">
						<view class="package-card" v-for="pkg in packages" :key="pkg.id">
							<view class="pkg-header">
								<text class="pkg-name">{{ pkg.name }}</text>
								<view class="pkg-status" :class="pkg.isActive ? 'status-active' : 'status-inactive'">
									<text>{{ pkg.isActive ? '启用' : '禁用' }}</text>
								</view>
							</view>
							<view class="pkg-price">
								<text class="price">¥{{ pkg.price }}</text>
								<text v-if="pkg.originalPrice" class="original-price">¥{{ pkg.originalPrice }}</text>
							</view>
							<text class="pkg-count">{{ pkg.count }} 次分析</text>
							<view v-if="pkg.description" class="pkg-desc">{{ pkg.description }}</view>
							<view class="pkg-tags">
								<text v-if="pkg.isRecommended" class="tag tag-recommended">推荐</text>
								<text v-if="pkg.isHot" class="tag tag-hot">热门</text>
							</view>
							<view class="pkg-actions">
								<view class="pkg-btn edit-btn" @click="openPackageModal(pkg)">
									<uni-icons type="compose" size="16" color="#409EFF"></uni-icons>
									<text>编辑</text>
								</view>
								<view class="pkg-btn toggle-btn" @click="togglePackageStatus(pkg)">
									<uni-icons :type="pkg.isActive ? 'closeempty' : 'checkmarkempty'" size="16" :color="pkg.isActive ? '#E6A23C' : '#67C23A'"></uni-icons>
									<text>{{ pkg.isActive ? '禁用' : '启用' }}</text>
								</view>
								<view class="pkg-btn delete-btn" @click="deletePackageConfirm(pkg)">
									<uni-icons type="trash" size="16" color="#F56C6C"></uni-icons>
									<text>删除</text>
								</view>
							</view>
						</view>
					</view>
					
					<view v-else class="empty-state">
						<uni-icons type="wallet" size="48" color="#C0C4CC"></uni-icons>
						<text class="empty-text">暂无套餐数据</text>
						<text class="empty-hint">点击上方按钮添加第一个套餐</text>
					</view>
				</view>
			</scroll-view>
		</view>
		
		<uni-popup ref="packagePopup" type="center" :mask-click="false">
			<view class="popup-card">
				<view class="popup-header">
					<text class="popup-title">{{ editingPackage ? '编辑套餐' : '添加套餐' }}</text>
					<view class="popup-close" @click="closePackageModal">
						<uni-icons type="closeempty" size="18" color="#909399"></uni-icons>
					</view>
				</view>
				<view class="popup-body">
					<view class="form-item">
						<text class="form-label">套餐名称</text>
						<input class="form-input" v-model="packageForm.name" placeholder="请输入套餐名称" />
					</view>
					<view class="form-row">
						<view class="form-item">
							<text class="form-label">分析次数</text>
							<input class="form-input" type="number" v-model="packageForm.count" placeholder="次数" />
						</view>
						<view class="form-item">
							<text class="form-label">排序</text>
							<input class="form-input" type="number" v-model="packageForm.sort" placeholder="数字越小越靠前" />
						</view>
					</view>
					<view class="form-row">
						<view class="form-item">
							<text class="form-label">价格(¥)</text>
							<input class="form-input" type="number" v-model="packageForm.price" placeholder="现价" />
						</view>
						<view class="form-item">
							<text class="form-label">原价(¥)</text>
							<input class="form-input" type="number" v-model="packageForm.originalPrice" placeholder="选填" />
						</view>
					</view>
					<view class="form-item">
						<text class="form-label">套餐描述</text>
						<textarea class="form-textarea" v-model="packageForm.description" placeholder="请输入套餐描述（选填）" />
					</view>
					<view class="form-item form-item-switch">
						<text class="form-label">标签</text>
						<view class="switch-group">
							<view class="switch-item" :class="{ active: packageForm.isRecommended }" @click="packageForm.isRecommended = !packageForm.isRecommended">
								<uni-icons v-if="packageForm.isRecommended" type="checkmarkempty" size="12" color="#FFFFFF"></uni-icons>
								<text>推荐</text>
							</view>
							<view class="switch-item" :class="{ active: packageForm.isHot }" @click="packageForm.isHot = !packageForm.isHot">
								<uni-icons v-if="packageForm.isHot" type="checkmarkempty" size="12" color="#FFFFFF"></uni-icons>
								<text>热门</text>
							</view>
						</view>
					</view>
				</view>
				<view class="popup-footer">
					<button class="btn-cancel" @click="closePackageModal">取消</button>
					<button class="btn-confirm" @click="savePackage" :disabled="saving">
						<text v-if="saving">保存中...</text>
						<text v-else>保存</text>
					</button>
				</view>
			</view>
		</uni-popup>
	</view>
</template>

<script>
import AdminSidebar from '@/components/admin/Sidebar.vue'
import { adminApi } from '@/api/admin.js'

export default {
	components: { AdminSidebar },
	data() {
		return {
			sidebarCollapsed: false,
			currentMenu: 'package',
			adminName: '管理员',
			menus: [
				{ path: 'dashboard', name: '数据概览', icon: 'bars' },
				{ path: 'user', name: '用户管理', icon: 'person' },
				{ path: 'report', name: '报告管理', icon: 'compose' },
				{ path: 'package', name: '套餐管理', icon: 'wallet' },
				{ path: 'recharge', name: '充值记录', icon: 'calendar' },
				{ path: 'setting', name: '系统配置', icon: 'gear' }
			],
			packages: [],
			loading: false,
			editingPackage: null,
			saving: false,
			packageForm: {
				name: '',
				count: '',
				price: '',
				originalPrice: '',
				description: '',
				sort: 0,
				isRecommended: false,
				isHot: false
			}
		}
	},
	onLoad() {
		this.checkAdminLogin()
		this.loadPackages()
	},
	methods: {
		checkAdminLogin() {
			const token = uni.getStorageSync('adminToken')
			const adminInfo = uni.getStorageSync('adminInfo')
			if (!token) {
				uni.reLaunch({ url: '/pages/admin/login' })
				return
			}
			if (adminInfo?.username) {
				this.adminName = adminInfo.username
			}
		},
		
		switchMenu(path) {
			if (path === 'package') return
			const url = path === 'dashboard' ? '/pages/admin/index' : `/pages/admin/${path}`
			uni.navigateTo({ url })
		},
		
		async loadPackages() {
			this.loading = true
			try {
				const res = await adminApi.getPackageList()
				this.packages = res.data || []
			} catch (e) {
				uni.showToast({ title: e.message || '加载失败', icon: 'none' })
				this.packages = []
			} finally {
				this.loading = false
			}
		},
		
		openPackageModal(pkg) {
			if (pkg) {
				this.editingPackage = pkg
				this.packageForm = {
					name: pkg.name,
					count: pkg.count,
					price: pkg.price,
					originalPrice: pkg.originalPrice || '',
					description: pkg.description || '',
					sort: pkg.sort || 0,
					isRecommended: pkg.isRecommended || false,
					isHot: pkg.isHot || false
				}
			} else {
				this.editingPackage = null
				this.packageForm = {
					name: '',
					count: '',
					price: '',
					originalPrice: '',
					description: '',
					sort: 0,
					isRecommended: false,
					isHot: false
				}
			}
			this.$refs.packagePopup.open()
		},
		
		closePackageModal() {
			this.$refs.packagePopup.close()
			this.editingPackage = null
			this.saving = false
		},
		
		async savePackage() {
			if (!this.packageForm.name.trim()) {
				uni.showToast({ title: '请输入套餐名称', icon: 'none' })
				return
			}
			if (!this.packageForm.count || parseInt(this.packageForm.count) <= 0) {
				uni.showToast({ title: '请输入有效的分析次数', icon: 'none' })
				return
			}
			if (!this.packageForm.price || parseFloat(this.packageForm.price) < 0) {
				uni.showToast({ title: '请输入有效的价格', icon: 'none' })
				return
			}
			
			this.saving = true
			try {
				const data = {
					name: this.packageForm.name.trim(),
					count: parseInt(this.packageForm.count),
					price: parseFloat(this.packageForm.price),
					originalPrice: this.packageForm.originalPrice ? parseFloat(this.packageForm.originalPrice) : null,
					description: this.packageForm.description.trim(),
					sort: parseInt(this.packageForm.sort) || 0,
					isRecommended: this.packageForm.isRecommended,
					isHot: this.packageForm.isHot
				}
				
				if (this.editingPackage) {
					await adminApi.updatePackage(this.editingPackage.id, data)
				} else {
					await adminApi.createPackage(data)
				}
				
				uni.showToast({ title: '保存成功', icon: 'success' })
				this.closePackageModal()
				this.loadPackages()
			} catch (e) {
				uni.showToast({ title: e.message || '保存失败', icon: 'none' })
			} finally {
				this.saving = false
			}
		},
		
		async togglePackageStatus(pkg) {
			const action = pkg.isActive ? '禁用' : '启用'
			const confirmText = pkg.isActive ? '确定要禁用该套餐吗？' : '确定要启用该套餐吗？'
			
			uni.showModal({
				title: '提示',
				content: confirmText,
				success: async (res) => {
					if (res.confirm) {
						try {
							await adminApi.updatePackage(pkg.id, { isActive: !pkg.isActive })
							uni.showToast({ title: `${action}成功`, icon: 'success' })
							this.loadPackages()
						} catch (e) {
							uni.showToast({ title: e.message || `${action}失败`, icon: 'none' })
						}
					}
				}
			})
		},
		
		deletePackageConfirm(pkg) {
			uni.showModal({
				title: '删除确认',
				content: `确定要删除套餐「${pkg.name}」吗？此操作不可恢复。`,
				confirmColor: '#F56C6C',
				success: async (res) => {
					if (res.confirm) {
						try {
							await adminApi.deletePackage(pkg.id)
							uni.showToast({ title: '删除成功', icon: 'success' })
							this.loadPackages()
						} catch (e) {
							uni.showToast({ title: e.message || '删除失败', icon: 'none' })
						}
					}
				}
			})
		},
		
		handleLogout() {
			uni.showModal({
				title: '退出登录',
				content: '确定要退出当前管理员账号吗？',
				success: (res) => {
					if (res.confirm) {
						uni.removeStorageSync('adminToken')
						uni.removeStorageSync('adminInfo')
						uni.reLaunch({ url: '/pages/admin/login' })
					}
				}
			})
		}
	}
}
</script>

<style lang="scss" scoped>
.admin-page {
	display: flex;
	width: 100%;
	height: 100vh;
	background: #F5F7FA;
	overflow: hidden;
}

.main-content {
	flex: 1;
	display: flex;
	flex-direction: column;
	overflow: hidden;
	min-width: 0;
}

.header {
	display: flex;
	justify-content: space-between;
	align-items: center;
	padding: 16px 24px;
	background: #FFFFFF;
	border-bottom: 1px solid #EBEEF5;
	flex-shrink: 0;
	
	.header-left {
		display: flex;
		align-items: center;
		gap: 16px;
		
		.collapse-btn {
			cursor: pointer;
			padding: 8px;
			border-radius: 6px;
			
			&:hover {
				background: #F5F7FA;
			}
		}
		
		.page-title {
			font-size: 18px;
			font-weight: 600;
			color: #303133;
		}
	}
	
	.header-right {
		.admin-badge {
			display: flex;
			align-items: center;
			gap: 8px;
			padding: 8px 16px;
			background: rgba(0, 168, 112, 0.1);
			border-radius: 20px;
			
			.admin-name {
				font-size: 14px;
				color: #00A870;
				font-weight: 500;
			}
		}
	}
}

.content-body {
	flex: 1;
	width: 100%;
	padding: 20px;
	overflow-y: auto;
	box-sizing: border-box;
}

.page-section {
	.section-header {
		display: flex;
		justify-content: space-between;
		align-items: center;
		margin-bottom: 20px;
		
		.section-title {
			font-size: 18px;
			font-weight: 600;
			color: #303133;
		}
		
		.add-btn {
			display: flex;
			align-items: center;
			height: 36px;
			padding: 0 20px;
			background: linear-gradient(135deg, #00A870, #36B37E);
			border-radius: 8px;
			gap: 6px;
			cursor: pointer;
			
			text {
				font-size: 14px;
				color: #FFFFFF;
			}
		}
	}
}

.loading-state {
	display: flex;
	justify-content: center;
	padding: 60px 0;
}

.packages-grid {
	display: grid;
	grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
	gap: 16px;
}

.package-card {
	background: #FFFFFF;
	border-radius: 12px;
	padding: 20px;
	box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
	border: 1px solid #EBEEF5;
	transition: box-shadow 0.2s, transform 0.2s;
	
	&:hover {
		box-shadow: 0 4px 16px rgba(0, 0, 0, 0.08);
		transform: translateY(-2px);
	}
	
	.pkg-header {
		display: flex;
		justify-content: space-between;
		align-items: center;
		margin-bottom: 16px;
		
		.pkg-name {
			font-size: 16px;
			font-weight: 600;
			color: #303133;
		}
		
		.pkg-status {
			padding: 4px 10px;
			border-radius: 4px;
			font-size: 12px;
			
			&.status-active {
				background: rgba(103, 194, 58, 0.1);
				color: #67C23A;
			}
			
			&.status-inactive {
				background: rgba(144, 147, 153, 0.1);
				color: #909399;
			}
		}
	}
	
	.pkg-price {
		margin-bottom: 12px;
		display: flex;
		align-items: baseline;
		gap: 8px;
		
		.price {
			font-size: 28px;
			font-weight: 700;
			color: #F56C6C;
		}
		
		.original-price {
			font-size: 14px;
			color: #C0C4CC;
			text-decoration: line-through;
		}
	}
	
	.pkg-count {
		font-size: 14px;
		color: #606266;
		margin-bottom: 8px;
		display: block;
	}
	
	.pkg-desc {
		font-size: 12px;
		color: #909399;
		margin-bottom: 12px;
		line-height: 1.4;
		display: -webkit-box;
		-webkit-line-clamp: 2;
		-webkit-box-orient: vertical;
		overflow: hidden;
	}
	
	.pkg-tags {
		display: flex;
		gap: 8px;
		margin-bottom: 16px;
		
		.tag {
			padding: 2px 8px;
			border-radius: 4px;
			font-size: 11px;
			font-weight: 500;
		}
		
		.tag-recommended {
			background: rgba(230, 162, 60, 0.15);
			color: #E6A23C;
		}
		
		.tag-hot {
			background: rgba(245, 108, 108, 0.15);
			color: #F56C6C;
		}
	}
	
	.pkg-actions {
		display: flex;
		gap: 8px;
		padding-top: 16px;
		border-top: 1px solid #F0F0F0;
		
		.pkg-btn {
			flex: 1;
			display: flex;
			align-items: center;
			justify-content: center;
			gap: 4px;
			height: 32px;
			border-radius: 6px;
			background: #F5F7FA;
			cursor: pointer;
			transition: all 0.2s;
			
			text {
				font-size: 12px;
				color: #606266;
			}
			
			&:hover {
				background: #EBEEF5;
			}
		}
		
		.edit-btn:hover {
			background: rgba(64, 158, 255, 0.1);
			text {
				color: #409EFF;
			}
		}
		
		.delete-btn:hover {
			background: rgba(245, 108, 108, 0.1);
			text {
				color: #F56C6C;
			}
		}
	}
}

.empty-state {
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
	padding: 80px 0;
	background: #FFFFFF;
	border-radius: 12px;
	
	.empty-text {
		font-size: 16px;
		color: #909399;
		margin-top: 16px;
	}
	
	.empty-hint {
		font-size: 13px;
		color: #C0C4CC;
		margin-top: 8px;
	}
}

.popup-card {
	width: 480px;
	background: #FFFFFF;
	border-radius: 12px;
	overflow: hidden;
	box-shadow: 0 10px 40px rgba(0, 0, 0, 0.15);
	
	.popup-header {
		display: flex;
		justify-content: space-between;
		align-items: center;
		padding: 16px 20px;
		border-bottom: 1px solid #F0F0F0;
		
		.popup-title {
			font-size: 16px;
			font-weight: 600;
			color: #303133;
		}
		
		.popup-close {
			cursor: pointer;
			padding: 4px;
			border-radius: 4px;
			
			&:hover {
				background: #F5F7FA;
			}
		}
	}
	
	.popup-body {
		padding: 20px;
		max-height: 55vh;
		overflow-y: auto;
		
		.form-row {
			display: flex;
			gap: 16px;
			
			.form-item {
				flex: 1;
			}
		}
		
		.form-item {
			margin-bottom: 16px;
			
			.form-label {
				display: block;
				font-size: 13px;
				color: #606266;
				margin-bottom: 8px;
			}
			
			.form-input {
				width: 100%;
				height: 40px;
				padding: 0 12px;
				border: 1px solid #DCDFE6;
				border-radius: 6px;
				font-size: 14px;
				box-sizing: border-box;
				
				&:focus {
					border-color: #00A870;
				}
			}
			
			.form-textarea {
				width: 100%;
				min-height: 80px;
				padding: 10px 12px;
				border: 1px solid #DCDFE6;
				border-radius: 6px;
				font-size: 14px;
				resize: none;
				box-sizing: border-box;
				
				&:focus {
					border-color: #00A870;
				}
			}
		}
		
		.form-item-switch {
			.switch-group {
				display: flex;
				gap: 12px;
			}
			
			.switch-item {
				display: flex;
				align-items: center;
				gap: 6px;
				padding: 8px 16px;
				border: 1px solid #DCDFE6;
				border-radius: 6px;
				cursor: pointer;
				transition: all 0.2s;
				
				text {
					font-size: 13px;
					color: #606266;
				}
				
				&.active {
					background: #00A870;
					border-color: #00A870;
					
					text {
						color: #FFFFFF;
					}
				}
			}
		}
	}
	
	.popup-footer {
		display: flex;
		justify-content: flex-end;
		gap: 12px;
		padding: 16px 20px;
		border-top: 1px solid #F0F0F0;
		
		.btn-cancel {
			height: 36px;
			line-height: 36px;
			padding: 0 24px;
			background: #F5F7FA;
			color: #606266;
			border: none;
			border-radius: 6px;
			font-size: 14px;
		}
		
		.btn-confirm {
			height: 36px;
			line-height: 36px;
			padding: 0 24px;
			background: linear-gradient(135deg, #00A870, #36B37E);
			color: #FFFFFF;
			border: none;
			border-radius: 6px;
			font-size: 14px;
			
			&[disabled] {
				opacity: 0.6;
			}
		}
	}
}
</style>
