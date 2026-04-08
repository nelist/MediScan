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
					<text class="page-title">报告管理</text>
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
					<view class="section-card">
						<view class="card-header">
							<text class="card-title">报告列表</text>
							<text class="total-text">共 {{ reportTotal }} 条</text>
						</view>
						
						<view class="filter-row">
							<uni-search-bar 
								v-model="reportSearch" 
								placeholder="搜索报告" 
								@confirm="searchReports"
								@clear="searchReports"
								radius="100"
								bgColor="#F5F7FA"
								class="search-input"
							></uni-search-bar>
						</view>
						
						<view class="table-container">
							<uni-table :loading="tableLoading" stripe emptyText="暂无数据">
								<uni-tr>
									<uni-th width="60" align="center">ID</uni-th>
									<uni-th width="120">用户</uni-th>
									<uni-th width="80" align="center">风险</uni-th>
									<uni-th>诊断结果</uni-th>
									<uni-th width="140">创建时间</uni-th>
									<uni-th width="100" align="center">操作</uni-th>
								</uni-tr>
								<uni-tr v-for="item in reportList" :key="item.id">
									<uni-td align="center">{{ item.id }}</uni-td>
									<uni-td>
										<view class="user-cell">
											<text class="user-name">{{ item.userName || (item.user && item.user.nickname) || item.userPhone || '用户' + item.userId }}</text>
											<text class="user-id" v-if="item.userId">ID: {{ item.userId }}</text>
										</view>
									</uni-td>
									<uni-td align="center">
										<view class="tag" :class="'tag-' + getRiskTagClass(item.riskLevel)">
											<text>{{ getRiskLevelText(item.riskLevel) }}</text>
										</view>
									</uni-td>
									<uni-td class="text-ellipsis">{{ item.diagnosis || '-' }}</uni-td>
									<uni-td>{{ formatDate(item.createTime) }}</uni-td>
									<uni-td align="center">
										<view class="action-btns">
											<view class="action-btn" @click="viewDetail(item)">
												<uni-icons type="eye" size="18" color="#409EFF"></uni-icons>
											</view>
											<view class="action-btn action-delete" @click="handleDelete(item)">
												<uni-icons type="trash" size="18" color="#F56C6C"></uni-icons>
											</view>
										</view>
									</uni-td>
								</uni-tr>
							</uni-table>
						</view>
						
						<view class="pagination" v-if="reportTotal > pageSize">
							<uni-pagination 
								:current="reportPage" 
								:total="reportTotal" 
								:page-size="pageSize"
								@change="onPageChange"
							></uni-pagination>
						</view>
					</view>
				</view>
			</scroll-view>
		</view>
		
		<uni-popup ref="detailPopup" type="center">
			<view class="popup-card popup-lg">
				<view class="popup-header">
					<text class="popup-title">报告详情</text>
					<view class="popup-close" @click="$refs.detailPopup.close()">
						<uni-icons type="closeempty" size="18" color="#909399"></uni-icons>
					</view>
				</view>
				<view class="popup-body" v-if="currentReport">
					<view class="detail-grid">
						<view class="detail-item">
							<text class="detail-label">报告ID</text>
							<text class="detail-value">{{ currentReport.id }}</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">用户ID</text>
							<text class="detail-value">{{ currentReport.userId || '-' }}</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">风险等级</text>
							<view class="tag" :class="'tag-' + getRiskTagClass(currentReport.riskLevel)">
								<text>{{ getRiskLevelText(currentReport.riskLevel) }}</text>
							</view>
						</view>
						<view class="detail-item">
							<text class="detail-label">创建时间</text>
							<text class="detail-value">{{ formatDate(currentReport.createTime) }}</text>
						</view>
						<view class="detail-item full-width">
							<text class="detail-label">诊断结果</text>
							<text class="detail-value">{{ currentReport.diagnosis || '-' }}</text>
						</view>
						<view class="detail-item full-width" v-if="currentReport.suggestion">
							<text class="detail-label">医疗建议</text>
							<text class="detail-value">{{ currentReport.suggestion }}</text>
						</view>
					</view>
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
			currentMenu: 'report',
			adminName: '管理员',
			menus: [
				{ path: 'dashboard', name: '数据概览', icon: 'bars' },
				{ path: 'user', name: '用户管理', icon: 'person' },
				{ path: 'report', name: '报告管理', icon: 'compose' },
				{ path: 'package', name: '套餐管理', icon: 'wallet' },
				{ path: 'recharge', name: '充值记录', icon: 'calendar' },
				{ path: 'setting', name: '系统配置', icon: 'gear' }
			],
			reportList: [],
			reportPage: 1,
			reportTotal: 0,
			reportSearch: '',
			pageSize: 10,
			tableLoading: false,
			currentReport: null
		}
	},
	onLoad() {
		this.checkAdminLogin()
		this.loadReports()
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
			if (path === 'report') return
			const url = path === 'dashboard' ? '/pages/admin/index' : `/pages/admin/${path}`
			uni.navigateTo({ url })
		},
		
		async loadReports() {
			this.tableLoading = true
			try {
				const params = { page: this.reportPage, limit: this.pageSize }
				if (this.reportSearch) params.keyword = this.reportSearch
				
				const res = await adminApi.getReportList(params)
				this.reportList = res.data?.list || []
				this.reportTotal = res.data?.total || 0
			} catch (e) {
				this.reportList = []
				uni.showToast({ title: '加载失败', icon: 'none' })
			} finally {
				this.tableLoading = false
			}
		},
		
		searchReports() {
			this.reportPage = 1
			this.loadReports()
		},
		
		onPageChange(e) {
			this.reportPage = e.current
			this.loadReports()
		},
		
		viewDetail(item) {
			this.currentReport = item
			this.$refs.detailPopup.open()
		},
		
		handleDelete(item) {
			uni.showModal({
				title: '删除确认',
				content: `确定要删除报告 #${item.id} 吗？此操作不可恢复。`,
				confirmColor: '#F56C6C',
				success: async (res) => {
					if (res.confirm) {
						try {
							await adminApi.deleteReport(item.id)
							uni.showToast({ title: '删除成功', icon: 'success' })
							this.loadReports()
						} catch (e) {
							uni.showToast({ title: e.message || '删除失败', icon: 'none' })
						}
					}
				}
			})
		},
		
		getRiskLevelText(level) {
			const map = { 0: '低风险', 1: '中风险', 2: '高风险' }
			return map[level] || '未知'
		},
		
		getRiskTagClass(level) {
			const map = { 0: 'success', 1: 'warning', 2: 'danger' }
			return map[level] || 'default'
		},
		
		formatDate(dateStr) {
			if (!dateStr) return '-'
			const date = new Date(dateStr)
			return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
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
	.section-card {
		background: #FFFFFF;
		border-radius: 12px;
		padding: 20px;
		box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
		
		.card-header {
			display: flex;
			justify-content: space-between;
			align-items: center;
			margin-bottom: 20px;
			
			.card-title {
				font-size: 16px;
				font-weight: 600;
				color: #303133;
			}
			
			.total-text {
				font-size: 13px;
				color: #909399;
			}
		}
	}
}

.filter-row {
	display: flex;
	align-items: center;
	gap: 16px;
	margin-bottom: 20px;
	
	.search-input {
		flex: 1;
	}
}

.table-container {
	border-radius: 8px;
	overflow: hidden;
}

.text-ellipsis {
	overflow: hidden;
	text-overflow: ellipsis;
	white-space: nowrap;
	max-width: 200px;
}

.action-btns {
	display: flex;
	justify-content: center;
	gap: 12px;
	
	.action-btn {
		display: flex;
		align-items: center;
		justify-content: center;
		width: 32px;
		height: 32px;
		border-radius: 6px;
		cursor: pointer;
		transition: all 0.2s;
		
		&:hover {
			background: rgba(64, 158, 255, 0.1);
		}
		
		&.action-delete {
			&:hover {
				background: rgba(245, 108, 108, 0.1);
			}
		}
	}
}

.user-cell {
	display: flex;
	flex-direction: column;
	gap: 2px;
	
	.user-name {
		font-size: 14px;
		color: #303133;
	}
	
	.user-id {
		font-size: 12px;
		color: #909399;
	}
}

.tag {
	display: inline-flex;
	align-items: center;
	padding: 4px 10px;
	border-radius: 4px;
	font-size: 12px;
	
	&.tag-success {
		background: rgba(103, 194, 58, 0.1);
		color: #67C23A;
	}
	
	&.tag-danger {
		background: rgba(245, 108, 108, 0.1);
		color: #F56C6C;
	}
	
	&.tag-warning {
		background: rgba(230, 162, 60, 0.1);
		color: #E6A23C;
	}
	
	&.tag-default {
		background: rgba(144, 147, 153, 0.1);
		color: #909399;
	}
}

.pagination {
	display: flex;
	justify-content: center;
	margin-top: 20px;
}

.popup-card {
	width: 460px;
	background: #FFFFFF;
	border-radius: 12px;
	overflow: hidden;
	box-shadow: 0 10px 40px rgba(0, 0, 0, 0.15);
	
	&.popup-lg {
		width: 520px;
	}
	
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
	}
	
	.detail-grid {
		display: grid;
		grid-template-columns: repeat(2, 1fr);
		gap: 12px;
		
		.detail-item {
			padding: 12px;
			background: #F5F7FA;
			border-radius: 8px;
			
			&.full-width {
				grid-column: span 2;
			}
			
			.detail-label {
				display: block;
				font-size: 12px;
				color: #909399;
				margin-bottom: 4px;
			}
			
			.detail-value {
				font-size: 14px;
				color: #303133;
				font-weight: 500;
			}
		}
	}
}
</style>