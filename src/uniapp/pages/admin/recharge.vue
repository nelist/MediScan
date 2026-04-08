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
					<text class="page-title">充值记录</text>
				</view>
				<view class="header-right">
					<view class="admin-badge">
						<uni-icons type="person" size="18" color="#00A870"></uni-icons>
						<text class="admin-name">{{ adminName }}</text>
					</view>
				</view>
			</view>

			<scroll-view class="content-body" scroll-y="true">
				<view class="stats-row">
					<view class="stat-card">
						<view class="stat-icon">
							<uni-icons type="wallet" size="24" color="#00A870"></uni-icons>
						</view>
						<view class="stat-info">
							<text class="stat-label">总收入</text>
							<text class="stat-value">¥{{ totalRevenue }}</text>
						</view>
					</view>
					<view class="stat-card">
						<view class="stat-icon">
							<uni-icons type="checkmarkempty" size="24" color="#67C23A"></uni-icons>
						</view>
						<view class="stat-info">
							<text class="stat-label">已支付</text>
							<text class="stat-value">{{ paidCount }} 笔</text>
						</view>
					</view>
					<view class="stat-card">
						<view class="stat-icon">
							<uni-icons type="flag" size="24" color="#E6A23C"></uni-icons>
						</view>
						<view class="stat-info">
							<text class="stat-label">待支付</text>
							<text class="stat-value">{{ pendingCount }} 笔</text>
						</view>
					</view>
				</view>

				<view class="section-card">
					<view class="card-header">
						<text class="card-title">充值记录</text>
					</view>
					
					<view class="filter-row">
						<uni-search-bar 
							v-model="rechargeSearch" 
							placeholder="搜索用户/订单号" 
							@confirm="searchRecharges"
							@clear="searchRecharges"
							radius="100"
							bgColor="#F5F7FA"
							class="search-input"
						></uni-search-bar>
						<picker mode="selector" :value="rechargeStatusIndex" :range="rechargeStatusOptions" @change="onRechargeStatusChange">
							<view class="picker-btn">
								<text>{{ rechargeStatusOptions[rechargeStatusIndex] }}</text>
								<uni-icons type="bottom" size="12" color="#909399"></uni-icons>
							</view>
						</picker>
						<picker mode="date" :value="startDate" @change="onStartDateChange">
							<view class="picker-btn date-btn">
								<text>{{ startDate || '开始日期' }}</text>
							</view>
						</picker>
						<text class="date-separator">至</text>
						<picker mode="date" :value="endDate" @change="onEndDateChange">
							<view class="picker-btn date-btn">
								<text>{{ endDate || '结束日期' }}</text>
							</view>
						</picker>
					</view>
					
					<view class="table-container">
						<uni-table :loading="loading" stripe emptyText="暂无充值记录">
							<uni-tr>
								<uni-th width="50" align="center">ID</uni-th>
								<uni-th width="80">用户</uni-th>
								<uni-th>套餐名称</uni-th>
								<uni-th width="70" align="center">次数</uni-th>
								<uni-th width="90" align="right">金额</uni-th>
								<uni-th width="80" align="center">支付方式</uni-th>
								<uni-th width="70" align="center">状态</uni-th>
								<uni-th width="130">创建时间</uni-th>
								<uni-th width="130">支付时间</uni-th>
							</uni-tr>
							<uni-tr v-for="item in recharges" :key="item.id">
								<uni-td align="center">
									<text class="id-text">{{ item.id }}</text>
								</uni-td>
								<uni-td>
									<view class="user-info">
										<text class="user-id">{{ item.userId || '-' }}</text>
										<text class="user-name" v-if="item.userName">{{ item.userName }}</text>
									</view>
								</uni-td>
								<uni-td>
									<text class="package-name">{{ item.packageName || '自定义充值' }}</text>
								</uni-td>
								<uni-td align="center">
									<text class="count-text">x{{ item.count || 0 }}</text>
								</uni-td>
								<uni-td align="right">
									<text class="price-text">¥{{ item.price?.toFixed(2) || '0.00' }}</text>
								</uni-td>
								<uni-td align="center">
									<view class="pay-method">
										<uni-icons :type="getPayMethodIcon(item.payMethod)" size="16" :color="getPayMethodColor(item.payMethod)"></uni-icons>
										<text class="method-text">{{ getPayMethodText(item.payMethod) }}</text>
									</view>
								</uni-td>
								<uni-td align="center">
									<view class="status-tag" :class="getStatusClass(item.status)">
										<text>{{ getStatusText(item.status) }}</text>
									</view>
								</uni-td>
								<uni-td>
									<text class="time-text">{{ formatDate(item.createTime) }}</text>
								</uni-td>
								<uni-td>
									<text class="time-text">{{ item.payTime ? formatDate(item.payTime) : '-' }}</text>
								</uni-td>
							</uni-tr>
						</uni-table>
					</view>
					
					<view class="pagination-wrap" v-if="rechargeTotal > 0">
						<text class="total-text">共 {{ rechargeTotal }} 条记录</text>
						<uni-pagination 
							:current="rechargePage" 
							:total="rechargeTotal" 
							:page-size="pageSize" 
							@change="onRechargePageChange"
							:show-icon="true"
						></uni-pagination>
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
			currentMenu: 'recharge',
			adminName: '管理员',
			pageSize: 10,
			totalRevenue: '0.00',
			paidCount: 0,
			pendingCount: 0,
			loading: false,
			
			recharges: [],
			rechargePage: 1,
			rechargeTotal: 0,
			rechargeSearch: '',
			rechargeStatusIndex: 0,
			rechargeStatusOptions: ['全部状态', '已支付', '待支付', '已取消'],
			
			startDate: '',
			endDate: '',
			
			menus: [
				{ path: 'dashboard', name: '数据概览', icon: 'bars' },
				{ path: 'user', name: '用户管理', icon: 'person' },
				{ path: 'report', name: '报告管理', icon: 'compose' },
				{ path: 'package', name: '套餐管理', icon: 'wallet' },
				{ path: 'recharge', name: '充值记录', icon: 'calendar' },
				{ path: 'setting', name: '系统配置', icon: 'gear' }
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
			this.loadRecharges()
		},
		
		switchMenu(path) {
			if (path === 'recharge') return
			const url = path === 'dashboard' ? '/pages/admin/index' : `/pages/admin/${path}`
			uni.navigateTo({ url })
		},
		
		async loadRecharges() {
			this.loading = true
			try {
				const params = {
					page: this.rechargePage,
					limit: this.pageSize
				}
				if (this.rechargeSearch) {
					params.keyword = this.rechargeSearch
				}
				if (this.rechargeStatusIndex === 1) params.status = 1
				if (this.rechargeStatusIndex === 2) params.status = 0
				if (this.rechargeStatusIndex === 3) params.status = 2
				if (this.startDate) params.startDate = this.startDate
				if (this.endDate) params.endDate = this.endDate
				
				const res = await adminApi.getRechargeList(params)
				this.recharges = res.data?.list || []
				this.rechargeTotal = res.data?.total || 0
				
				this.calculateStats()
			} catch (e) {
				console.error('加载充值记录失败', e)
				this.recharges = []
				uni.showToast({ title: '加载失败', icon: 'none' })
			} finally {
				this.loading = false
			}
		},
		
		calculateStats() {
			let revenue = 0
			let paid = 0
			let pending = 0
			
			this.recharges.forEach(item => {
				if (item.status === 1) {
					paid++
					revenue += parseFloat(item.price) || 0
				} else if (item.status === 0) {
					pending++
				}
			})
			
			this.totalRevenue = revenue.toFixed(2)
			this.paidCount = paid
			this.pendingCount = pending
		},
		
		searchRecharges() {
			this.rechargePage = 1
			this.loadRecharges()
		},
		
		onRechargeStatusChange(e) {
			this.rechargeStatusIndex = e.detail.value
			this.searchRecharges()
		},
		
		onStartDateChange(e) {
			this.startDate = e.detail.value
			this.searchRecharges()
		},
		
		onEndDateChange(e) {
			this.endDate = e.detail.value
			this.searchRecharges()
		},
		
		onRechargePageChange(e) {
			this.rechargePage = e.current
			this.loadRecharges()
		},
		
		formatDate(dateStr) {
			if (!dateStr) return '-'
			const date = new Date(dateStr)
			return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')} ${String(date.getHours()).padStart(2, '0')}:${String(date.getMinutes()).padStart(2, '0')}`
		},
		
		getStatusText(status) {
			const map = { 0: '待支付', 1: '已支付', 2: '已取消' }
			return map[status] || '未知'
		},
		
		getStatusClass(status) {
			const map = { 0: 'status-pending', 1: 'status-success', 2: 'status-canceled' }
			return map[status] || 'status-default'
		},
		
		getPayMethodText(method) {
			const map = { wechat: '微信', alipay: '支付宝', paypal: 'PayPal', stripe: 'Stripe' }
			return map[method] || method || '-'
		},
		
		getPayMethodIcon(method) {
			const map = { wechat: 'weixin', alipay: 'wallet', paypal: 'paperplane', stripe: 'creditcard' }
			return map[method] || 'wallet'
		},
		
		getPayMethodColor(method) {
			const map = { wechat: '#07C160', alipay: '#1677FF', paypal: '#003087', stripe: '#635BFF' }
			return map[method] || '#909399'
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

.stats-row {
	display: flex;
	gap: 16px;
	margin-bottom: 20px;
	
	.stat-card {
		flex: 1;
		display: flex;
		align-items: center;
		gap: 16px;
		padding: 20px;
		background: #FFFFFF;
		border-radius: 12px;
		box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
		
		.stat-icon {
			width: 48px;
			height: 48px;
			border-radius: 12px;
			background: #F5F7FA;
			display: flex;
			align-items: center;
			justify-content: center;
		}
		
		.stat-info {
			display: flex;
			flex-direction: column;
			gap: 4px;
			
			.stat-label {
				font-size: 13px;
				color: #909399;
			}
			
			.stat-value {
				font-size: 20px;
				font-weight: 700;
				color: #303133;
			}
		}
	}
}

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
}

.filter-row {
	display: flex;
	align-items: center;
	gap: 12px;
	margin-bottom: 20px;
	flex-wrap: wrap;
	
	.search-input {
		flex: 1;
		min-width: 200px;
	}
	
	.picker-btn {
		display: flex;
		align-items: center;
		gap: 6px;
		height: 36px;
		padding: 0 12px;
		background: #F5F7FA;
		border-radius: 8px;
		font-size: 14px;
		color: #606266;
	}
	
	.date-btn {
		min-width: 100px;
	}
	
	.date-separator {
		color: #C0C4CC;
		font-size: 14px;
	}
}

.table-container {
	border-radius: 8px;
	overflow: hidden;
	
	.id-text {
		font-size: 13px;
		color: #909399;
	}
	
	.user-info {
		display: flex;
		flex-direction: column;
		gap: 2px;
		
		.user-id {
			font-size: 13px;
			color: #606266;
		}
		
		.user-name {
			font-size: 12px;
			color: #909399;
		}
	}
	
	.package-name {
		font-size: 14px;
		color: #303133;
	}
	
	.count-text {
		font-size: 13px;
		color: #606266;
	}
	
	.price-text {
		font-size: 14px;
		font-weight: 600;
		color: #F56C6C;
	}
	
	.pay-method {
		display: flex;
		align-items: center;
		justify-content: center;
		gap: 4px;
		
		.method-text {
			font-size: 12px;
			color: #606266;
		}
	}
	
	.time-text {
		font-size: 12px;
		color: #909399;
	}
}

.status-tag {
	display: inline-flex;
	align-items: center;
	justify-content: center;
	padding: 4px 10px;
	border-radius: 4px;
	font-size: 12px;
	font-weight: 500;
	
	&.status-success {
		background: rgba(103, 194, 58, 0.1);
		color: #67C23A;
	}
	
	&.status-pending {
		background: rgba(230, 162, 60, 0.1);
		color: #E6A23C;
	}
	
	&.status-canceled {
		background: rgba(144, 147, 153, 0.1);
		color: #909399;
	}
	
	&.status-default {
		background: rgba(144, 147, 153, 0.1);
		color: #909399;
	}
}

.pagination-wrap {
	display: flex;
	justify-content: space-between;
	align-items: center;
	margin-top: 20px;
	padding-top: 16px;
	border-top: 1px solid #F0F0F0;
	
	.total-text {
		font-size: 14px;
		color: #909399;
	}
}
</style>
