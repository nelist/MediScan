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
					<text class="page-title">用户管理</text>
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
							<text class="card-title">用户列表</text>
							<text class="total-text">共 {{ userTotal }} 位用户</text>
						</view>
						
						<view class="filter-row">
							<uni-search-bar 
								v-model="userSearch" 
								placeholder="搜索用户" 
								@confirm="searchUsers"
								@clear="searchUsers"
								radius="100"
								bgColor="#F5F7FA"
								class="search-input"
							></uni-search-bar>
							<view class="status-tabs">
								<view 
									v-for="(status, index) in userStatusOptions" 
									:key="index"
									class="status-tab"
									:class="{ active: userStatusIndex === index }"
									@click="selectUserStatus(index)"
								>
									<text>{{ status }}</text>
								</view>
							</view>
						</view>
						
						<view class="table-container">
							<uni-table :loading="tableLoading" stripe emptyText="暂无数据">
								<uni-tr>
									<uni-th width="60" align="center">ID</uni-th>
									<uni-th width="100">昵称</uni-th>
									<uni-th width="120">手机号</uni-th>
									<uni-th width="60" align="center">性别</uni-th>
									<uni-th>邮箱</uni-th>
									<uni-th width="140">注册时间</uni-th>
									<uni-th width="80" align="center">次数</uni-th>
									<uni-th width="80" align="center">状态</uni-th>
									<uni-th width="160" align="center">操作</uni-th>
								</uni-tr>
								<uni-tr v-for="user in users" :key="user.id">
									<uni-td align="center">{{ user.id }}</uni-td>
									<uni-td>
										<text class="nickname">{{ user.nickname || '未设置' }}</text>
									</uni-td>
									<uni-td>{{ user.phone || '-' }}</uni-td>
									<uni-td align="center">{{ getGenderText(user.gender) }}</uni-td>
									<uni-td>{{ user.email || '-' }}</uni-td>
									<uni-td>{{ formatDate(user.createTime) }}</uni-td>
									<uni-td align="center">
										<view class="count-badge">
											<text>{{ user.balance + user.freeTimes }}</text>
										</view>
									</uni-td>
									<uni-td align="center">
										<uni-tag 
											:text="user.status === 0 ? '正常' : '封禁'" 
											:type="user.status === 0 ? 'success' : 'error'" 
											size="small"
										></uni-tag>
									</uni-td>
									<uni-td align="center">
										<view class="action-btns">
											<view class="action-btn" @click="viewUser(user)" title="查看详情">
												<uni-icons type="eye" size="18" color="#00A870"></uni-icons>
											</view>
											<view class="action-btn" @click="toggleBan(user)" :title="user.status === 0 ? '封禁用户' : '解封用户'">
												<uni-icons :type="user.status === 0 ? 'locked' : 'unlock'" size="18" :color="user.status === 0 ? '#F56C6C' : '#67C23A'"></uni-icons>
											</view>
											<view class="action-btn action-delete" @click="deleteUser(user)" title="删除用户">
												<uni-icons type="trash" size="18" color="#F56C6C"></uni-icons>
											</view>
										</view>
									</uni-td>
								</uni-tr>
							</uni-table>
						</view>
						
						<view class="pagination" v-if="userTotal > pageSize">
							<uni-pagination 
								:current="userPage" 
								:total="userTotal" 
								:page-size="pageSize" 
								:show-icon="true"
								@change="onUserPageChange"
							></uni-pagination>
						</view>
					</view>
				</view>
			</scroll-view>
		</view>
		
		<uni-popup ref="userPopup" type="center" :mask-click="true">
			<view class="popup-card popup-lg">
				<view class="popup-header">
					<text class="popup-title">用户详情</text>
					<view class="popup-close" @click="closeUserModal">
						<uni-icons type="closeempty" size="18" color="#909399"></uni-icons>
					</view>
				</view>
				<view class="popup-body" v-if="currentUser">
					<view class="detail-grid">
						<view class="detail-item">
							<text class="detail-label">用户ID</text>
							<text class="detail-value">{{ currentUser.id }}</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">昵称</text>
							<text class="detail-value">{{ currentUser.nickname || '-' }}</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">性别</text>
							<text class="detail-value">{{ getGenderText(currentUser.gender) }}</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">生日</text>
							<text class="detail-value">{{ currentUser.birthday ? formatDate(currentUser.birthday) : '-' }}</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">手机号</text>
							<text class="detail-value">{{ currentUser.phone || '-' }}</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">邮箱</text>
							<text class="detail-value">{{ currentUser.email || '-' }}</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">账户余额</text>
							<text class="detail-value">{{ currentUser.balance || 0 }} 次</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">免费次数</text>
							<text class="detail-value">{{ currentUser.freeTimes || 0 }} 次</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">注册时间</text>
							<text class="detail-value">{{ formatDate(currentUser.createTime) }}</text>
						</view>
						<view class="detail-item">
							<text class="detail-label">最后登录</text>
							<text class="detail-value">{{ currentUser.lastLoginTime ? formatDate(currentUser.lastLoginTime) : '-' }}</text>
						</view>
						<view class="detail-item full-width">
							<text class="detail-label">用户状态</text>
							<uni-tag 
								:text="currentUser.status === 0 ? '正常' : '已封禁'" 
								:type="currentUser.status === 0 ? 'success' : 'error'"
							></uni-tag>
						</view>
					</view>
				</view>
				<view class="popup-footer">
					<button type="primary" size="mini" @click="closeUserModal" class="btn-confirm">关闭</button>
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
			adminName: '管理员',
			pageTitle: '用户管理',
			pageSize: 10,
			tableLoading: false,
			menus: [
				{ path: 'dashboard', name: '数据概览', icon: 'bars' },
				{ path: 'user', name: '用户管理', icon: 'person' },
				{ path: 'report', name: '报告管理', icon: 'compose' },
				{ path: 'package', name: '套餐管理', icon: 'wallet' },
				{ path: 'recharge', name: '充值记录', icon: 'calendar' },
				{ path: 'setting', name: '系统配置', icon: 'gear' }
			],
			currentMenu: 'user',
			users: [],
			userPage: 1,
			userTotal: 0,
			userSearch: '',
			userStatusIndex: 0,
			userStatusOptions: ['全部', '正常', '封禁'],
			currentUser: null
		}
	},
	onLoad() {
		this.checkAdminLogin()
		this.loadUsers()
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
			if (path === 'user') return
			const url = path === 'dashboard' ? '/pages/admin/index' : `/pages/admin/${path}`
			uni.navigateTo({ url })
		},
		
		async loadUsers() {
			this.tableLoading = true
			try {
				const params = { 
					page: this.userPage, 
					limit: this.pageSize 
				}
				if (this.userSearch) params.keyword = this.userSearch
				if (this.userStatusIndex === 1) params.status = 0
				if (this.userStatusIndex === 2) params.status = 1
				
				const res = await adminApi.getUserList(params)
				this.users = res.data?.list || []
				this.userTotal = res.data?.total || 0
			} catch (e) {
				this.users = []
				uni.showToast({ title: '加载失败', icon: 'none' })
			} finally {
				this.tableLoading = false
			}
		},
		
		searchUsers() {
			this.userPage = 1
			this.loadUsers()
		},
		
		selectUserStatus(index) {
			this.userStatusIndex = index
			this.userPage = 1
			this.loadUsers()
		},
		
		onUserPageChange(e) {
			this.userPage = e.current
			this.loadUsers()
		},
		
		async viewUser(user) {
			try {
				uni.showLoading({ title: '加载中...' })
				const res = await adminApi.getUserDetail(user.id)
				this.currentUser = res.data || user
				this.$refs.userPopup.open()
			} catch (e) {
				this.currentUser = user
				this.$refs.userPopup.open()
			} finally {
				uni.hideLoading()
			}
		},
		
		closeUserModal() {
			this.$refs.userPopup.close()
			this.currentUser = null
		},
		
		async toggleBan(user) {
			const action = user.status === 0 ? '封禁' : '解封'
			const confirmContent = user.status === 0 
				? `确定要封禁该用户吗？封禁后该用户将无法登录。`
				: `确定要解封该用户吗？解封后该用户将恢复登录权限。`
			
			uni.showModal({
				title: '提示',
				content: confirmContent,
				success: async (res) => {
					if (res.confirm) {
						try {
							this.tableLoading = true
							await adminApi.toggleUserBan(user.id, user.status === 0)
							uni.showToast({ title: `${action}成功`, icon: 'success' })
							this.loadUsers()
						} catch (e) {
							uni.showToast({ title: e.message || `${action}失败`, icon: 'none' })
						} finally {
							this.tableLoading = false
						}
					}
				}
			})
		},
		
		deleteUser(user) {
			uni.showModal({
				title: '警告',
				content: `确定要删除用户"${user.nickname || user.id}"吗？此操作不可恢复！`,
				success: async (res) => {
					if (res.confirm) {
						try {
							this.tableLoading = true
							await adminApi.deleteUser(user.id)
							uni.showToast({ title: '删除成功', icon: 'success' })
							this.loadUsers()
						} catch (e) {
							uni.showToast({ title: e.message || '删除失败', icon: 'none' })
						} finally {
							this.tableLoading = false
						}
					}
				}
			})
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
		},
		
		formatDate(dateStr) {
			if (!dateStr) return '-'
			const date = new Date(dateStr)
			return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
		},
		
		getGenderText(gender) {
			const map = { 0: '未知', 1: '男', 2: '女' }
			return map[gender] || '未知'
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
	
	.status-tabs {
		display: flex;
		gap: 8px;
		
		.status-tab {
			height: 36px;
			padding: 0 16px;
			background: #F5F7FA;
			border-radius: 8px;
			display: flex;
			align-items: center;
			justify-content: center;
			cursor: pointer;
			transition: all 0.2s;
			
			text {
				font-size: 14px;
				color: #606266;
			}
			
			&.active {
				background: linear-gradient(135deg, #00A870, #36B37E);
				
				text {
					color: #FFFFFF;
					font-weight: 500;
				}
			}
		}
	}
}

.table-container {
	border-radius: 8px;
	overflow: hidden;
	
	.nickname {
		font-size: 14px;
		color: #303133;
	}
	
	.count-badge {
		display: inline-flex;
		align-items: center;
		justify-content: center;
		padding: 4px 8px;
		background: rgba(0, 168, 112, 0.1);
		border-radius: 4px;
		font-size: 12px;
		color: #00A870;
		font-weight: 500;
	}
}

.action-btns {
	display: flex;
	justify-content: center;
	gap: 8px;
	
	.action-btn {
		cursor: pointer;
		padding: 6px;
		border-radius: 4px;
		transition: background 0.2s;
		
		&:hover {
			background: #F5F7FA;
		}
		
		&.action-delete {
			&:hover {
				background: #FEF0F0;
			}
		}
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
		max-height: 50vh;
		overflow-y: auto;
		
		.detail-grid {
			display: grid;
			grid-template-columns: repeat(2, 1fr);
			gap: 12px;
			
			.detail-item {
				padding: 12px;
				background: #F5F7FA;
				border-radius: 8px;
				
				&.full-width {
					grid-column: 1 / -1;
					display: flex;
					justify-content: space-between;
					align-items: center;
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
	
	.popup-footer {
		display: flex;
		justify-content: flex-end;
		gap: 12px;
		padding: 16px 20px;
		border-top: 1px solid #F0F0F0;
		
		.btn-confirm {
			background: linear-gradient(135deg, #00A870, #36B37E);
			border: none;
			color: #FFFFFF;
			
			&::after {
				border: none;
			}
		}
	}
}
</style>
