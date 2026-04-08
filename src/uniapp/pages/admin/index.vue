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
					<text class="page-title">{{ currentMenuName }}</text>
				</view>
				<view class="header-right">
					<view class="admin-badge">
						<uni-icons type="person-filled" size="18" color="#00A870"></uni-icons>
						<text class="admin-name">{{ adminName }}</text>
					</view>
				</view>
			</view>

			<scroll-view class="content-body" scroll-y="true">
				<view class="dashboard">
					<view class="stats-row">
						<view class="stat-card" v-for="(stat, index) in statCards" :key="index">
							<view class="stat-icon" :style="{ background: stat.bgColor }">
								<uni-icons :type="stat.icon" size="24" :color="stat.color"></uni-icons>
							</view>
							<view class="stat-info">
								<text class="stat-value">{{ stat.value }}</text>
								<text class="stat-label">{{ stat.title }}</text>
							</view>
						</view>
					</view>
					
					<view class="charts-row">
						<view class="chart-card">
							<view class="card-header">
								<text class="card-title">报告趋势（近7天）</text>
							</view>
							<view class="chart-container">
								<view class="chart-bars">
									<view v-for="(day, index) in weekStats" :key="index" class="bar-item">
										<view class="bar-wrapper">
											<view class="bar" :style="{ height: Math.max(8, day.reports / maxReports * 120) + 'px' }"></view>
										</view>
										<text class="bar-label">{{ day.date }}</text>
										<text class="bar-value">{{ day.reports }}</text>
									</view>
								</view>
							</view>
						</view>
						
						<view class="quick-card">
							<view class="card-header">
								<text class="card-title">快捷操作</text>
							</view>
							<view class="quick-list">
								<view class="quick-item" v-for="(action, index) in quickActions" :key="index" @click="switchMenu(action.path)">
									<view class="quick-icon" :style="{ background: action.bgColor }">
										<uni-icons :type="action.icon" size="18" :color="action.color"></uni-icons>
									</view>
									<text class="quick-title">{{ action.title }}</text>
								</view>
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
	components: { AdminSidebar },
	data() {
		return {
			sidebarCollapsed: false,
			currentMenu: 'dashboard',
			adminName: '管理员',
			menus: [
				{ path: 'dashboard', name: '数据概览', icon: 'bars' },
				{ path: 'user', name: '用户管理', icon: 'person' },
				{ path: 'report', name: '报告管理', icon: 'compose' },
				{ path: 'package', name: '套餐管理', icon: 'wallet' },
				{ path: 'recharge', name: '充值记录', icon: 'calendar' },
				{ path: 'setting', name: '系统配置', icon: 'gear' }
			],
			quickActions: [
				{ path: 'user', title: '用户管理', icon: 'person', color: '#00A870', bgColor: 'rgba(0, 168, 112, 0.1)' },
				{ path: 'report', title: '报告管理', icon: 'compose', color: '#409EFF', bgColor: 'rgba(64, 158, 255, 0.1)' },
				{ path: 'package', title: '套餐管理', icon: 'wallet', color: '#E6A23C', bgColor: 'rgba(230, 162, 60, 0.1)' },
				{ path: 'setting', title: '系统配置', icon: 'gear', color: '#909399', bgColor: 'rgba(144, 147, 153, 0.1)' }
			],
			stats: {},
			weekStats: [],
			maxReports: 1
		}
	},
	computed: {
		currentMenuName() {
			const menu = this.menus.find(m => m.path === this.currentMenu)
			return menu ? menu.name : ''
		},
		statCards() {
			return [
				{ title: '总用户数', value: this.stats.totalUsers || 0, icon: 'person-filled', color: '#00A870', bgColor: 'rgba(0, 168, 112, 0.15)' },
				{ title: '今日新增', value: this.stats.todayUsers || 0, icon: 'plusempty', color: '#409EFF', bgColor: 'rgba(64, 158, 255, 0.15)' },
				{ title: '总报告数', value: this.stats.totalReports || 0, icon: 'file', color: '#E6A23C', bgColor: 'rgba(230, 162, 60, 0.15)' },
				{ title: '今日收入', value: '¥' + (this.stats.todayRevenue || '0.00'), icon: 'wallet-filled', color: '#F56C6C', bgColor: 'rgba(245, 108, 108, 0.15)' }
			]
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
			this.loadDashboard()
		},
		
		switchMenu(path) {
			if (path === 'dashboard') {
				uni.reLaunch({ url: '/pages/admin/index' })
			} else {
				uni.navigateTo({ url: `/pages/admin/${path}` })
			}
		},
		
		async loadDashboard() {
			try {
				const res = await adminApi.getDashboardStats()
				this.stats = res.data || {}
				this.weekStats = res.data?.weekStats || []
				if (this.weekStats.length > 0) {
					this.maxReports = Math.max(...this.weekStats.map(d => d.reports), 1)
				}
			} catch (e) {
				this.stats = { totalUsers: 0, todayUsers: 0, totalReports: 0, todayRevenue: 0 }
				this.weekStats = []
			}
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

.dashboard {
	.stats-row {
		display: flex;
		gap: 16px;
		margin-bottom: 20px;
		flex-wrap: wrap;
		
		.stat-card {
			flex: 1;
			display: flex;
			align-items: center;
			background: #FFFFFF;
			border-radius: 12px;
			padding: 20px;
			box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
			
			.stat-icon {
				width: 48px;
				height: 48px;
				border-radius: 12px;
				display: flex;
				align-items: center;
				justify-content: center;
				margin-right: 16px;
			}
			
			.stat-info {
				.stat-value {
					display: block;
					font-size: 24px;
					font-weight: 700;
					color: #303133;
				}
				
				.stat-label {
					font-size: 13px;
					color: #909399;
					margin-top: 4px;
				}
			}
		}
	}
	
	.charts-row {
		display: flex;
		gap: 16px;
		flex-wrap: wrap;
		
		.chart-card {
			flex: 2;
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
			
			.chart-container {
				height: 180px;
				
				.chart-bars {
					display: flex;
					justify-content: space-around;
					align-items: flex-end;
					height: 100%;
					
					.bar-item {
						display: flex;
						flex-direction: column;
						align-items: center;
						
						.bar-wrapper {
							height: 130px;
							display: flex;
							align-items: flex-end;
							
							.bar {
								width: 32px;
								background: linear-gradient(180deg, #00A870, #36B37E);
								border-radius: 4px 4px 0 0;
								transition: height 0.3s;
							}
						}
						
						.bar-label {
							font-size: 12px;
							color: #909399;
							margin-top: 8px;
						}
						
						.bar-value {
							font-size: 13px;
							font-weight: 600;
							color: #303133;
							margin-top: 4px;
						}
					}
				}
			}
		}
		
		.quick-card {
			flex: 1;
			background: #FFFFFF;
			border-radius: 12px;
			padding: 20px;
			box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
			
			.card-header {
				margin-bottom: 16px;
				
				.card-title {
					font-size: 16px;
					font-weight: 600;
					color: #303133;
				}
			}
			
			.quick-list {
				.quick-item {
					display: flex;
					align-items: center;
					padding: 12px;
					border-radius: 8px;
					cursor: pointer;
					margin-bottom: 8px;
					transition: background 0.2s;
					
					&:hover {
						background: #F5F7FA;
					}
					
					.quick-icon {
						width: 36px;
						height: 36px;
						border-radius: 8px;
						display: flex;
						align-items: center;
						justify-content: center;
						margin-right: 12px;
					}
					
					.quick-title {
						font-size: 14px;
						color: #303133;
					}
				}
			}
		}
	}
}
</style>