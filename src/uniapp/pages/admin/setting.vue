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
					<text class="page-title">{{ pageTitle }}</text>
				</view>
				<view class="header-right">
					<view class="admin-badge">
						<uni-icons type="person-filled" size="18" color="#00A870"></uni-icons>
						<text class="admin-name">{{ adminName }}</text>
					</view>
				</view>
			</view>

			<scroll-view class="content-body" scroll-y="true">
				<view class="config-row">
					<view class="section-card">
						<view class="card-header">
							<text class="card-title">免费次数配置</text>
						</view>
						<uni-forms ref="configForm" :modelValue="config" label-width="120">
							<uni-forms-item label="游客免费次数" name="touristFreeCount">
								<uni-easyinput v-model="config.touristFreeCount" type="number" placeholder="请输入次数"></uni-easyinput>
							</uni-forms-item>
							<uni-forms-item label="新用户赠送" name="newUserFreeCount">
								<uni-easyinput v-model="config.newUserFreeCount" type="number" placeholder="请输入次数"></uni-easyinput>
							</uni-forms-item>
						</uni-forms>
						<view class="form-actions">
							<view class="save-btn" @click="saveFreeQuotaConfig" :class="{ saving: saving }">
								<text v-if="saving">保存中...</text>
								<text v-else>保存配置</text>
							</view>
						</view>
					</view>
					
					<view class="section-card">
						<view class="card-header">
							<text class="card-title">系统信息</text>
						</view>
						<view class="info-list">
							<view class="info-item">
								<text class="info-label">系统版本</text>
								<text class="info-value">v1.0.0</text>
							</view>
							<view class="info-item">
								<text class="info-label">数据库状态</text>
								<uni-tag text="正常" type="success" size="small"></uni-tag>
							</view>
							<view class="info-item">
								<text class="info-label">API 服务</text>
								<uni-tag text="运行中" type="success" size="small"></uni-tag>
							</view>
						</view>
					</view>
				</view>
			</scroll-view>
		</view>
	</view>
</template>

<script>
import AdminSidebar from '@/components/admin/Sidebar.vue'
import { adminApi } from '@/api/admin.js'

export default {
	components: {
		AdminSidebar
	},
	data() {
		return {
			sidebarCollapsed: false,
			currentMenu: 'setting',
			adminName: '管理员',
			pageTitle: '系统配置',
			saving: false,
			menus: [
				{ path: 'dashboard', name: '数据概览', icon: 'bars' },
				{ path: 'user', name: '用户管理', icon: 'person' },
				{ path: 'report', name: '报告管理', icon: 'compose' },
				{ path: 'package', name: '套餐管理', icon: 'wallet' },
				{ path: 'recharge', name: '充值记录', icon: 'calendar' },
				{ path: 'setting', name: '系统配置', icon: 'gear' }
			],
			config: {
				touristFreeCount: 3,
				newUserFreeCount: 5
			}
		}
	},
	onLoad() {
		this.checkAdminLogin()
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
			this.loadConfig()
		},
		
		switchMenu(path) {
			if (path === 'setting') return
			const url = path === 'dashboard' ? '/pages/admin/index' : `/pages/admin/${path}`
			uni.navigateTo({ url })
		},
		
		async loadConfig() {
			try {
				const res = await adminApi.getConfig()
				if (res.data) {
					this.config = {
						touristFreeCount: res.data.touristFreeCount ?? 3,
						newUserFreeCount: res.data.newUserFreeCount ?? 5
					}
				}
			} catch (e) {
				console.error('加载配置失败', e)
			}
		},
		
		async saveFreeQuotaConfig() {
			if (this.saving) return
			this.saving = true
			try {
				const data = {
					touristFreeCount: parseInt(this.config.touristFreeCount) || 0,
					newUserFreeCount: parseInt(this.config.newUserFreeCount) || 0
				}
				await adminApi.updateFreeQuotaConfig(data)
				uni.showToast({ title: '保存成功', icon: 'success' })
			} catch (e) {
				uni.showToast({ title: e.message || '保存失败', icon: 'none' })
			}
			this.saving = false
		},
		
		handleLogout() {
			uni.showModal({
				title: '提示',
				content: '确定要退出登录吗？',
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

.config-row {
	display: grid;
	grid-template-columns: repeat(2, 1fr);
	gap: 16px;
	max-width: 100%;
	box-sizing: border-box;
	
	.section-card {
		background: #FFFFFF;
		border-radius: 12px;
		padding: 20px;
		box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
		
		.card-header {
			margin-bottom: 20px;
			
			.card-title {
				font-size: 16px;
				font-weight: 600;
				color: #303133;
			}
		}
		
		.form-actions {
			margin-top: 20px;
		}
		
		.save-btn {
			display: flex;
			align-items: center;
			justify-content: center;
			width: 100px;
			height: 36px;
			background: linear-gradient(135deg, #00A870, #36B37E);
			border-radius: 6px;
			cursor: pointer;
			transition: opacity 0.2s;
			
			text {
				font-size: 14px;
				color: #FFFFFF;
			}
			
			&.saving {
				opacity: 0.6;
			}
			
			&:active {
				opacity: 0.8;
			}
		}
		
		.info-list {
			.info-item {
				display: flex;
				justify-content: space-between;
				align-items: center;
				padding: 12px 0;
				border-bottom: 1px solid #F5F7FA;
				
				&:last-child {
					border-bottom: none;
				}
				
				.info-label {
					font-size: 14px;
					color: #606266;
				}
				
				.info-value {
					font-size: 14px;
					color: #303133;
					font-weight: 500;
				}
			}
		}
	}
}
</style>
