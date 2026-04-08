<template>
	<view class="admin-sidebar" :class="{ collapsed: collapsed }">
		<view class="sidebar-header">
			<view class="logo-wrap">
				<image class="logo" src="/static/logo.png" mode="aspectFit"></image>
			</view>
			<text v-if="!collapsed" class="brand-name">MediScan</text>
		</view>
		
		<view class="menu-list">
			<view 
				v-for="menu in menus" 
				:key="menu.path"
				class="menu-item"
				:class="{ active: currentMenu === menu.path }"
				@click="handleMenuClick(menu.path)"
			>
				<uni-icons :type="menu.icon" size="20" :color="currentMenu === menu.path ? '#00A870' : '#8C939D'"></uni-icons>
				<text v-if="!collapsed" class="menu-text">{{ menu.name }}</text>
			</view>
		</view>
		
		<view class="sidebar-footer">
			<view class="logout-btn" @click="handleLogout">
				<uni-icons type="logout" size="16" color="#8C939D"></uni-icons>
				<text v-if="!collapsed" class="logout-text">退出登录</text>
			</view>
		</view>
	</view>
</template>

<script>
export default {
	name: 'AdminSidebar',
	props: {
		collapsed: {
			type: Boolean,
			default: false
		},
		currentMenu: {
			type: String,
			default: ''
		},
		menus: {
			type: Array,
			default: () => []
		}
	},
	methods: {
		handleMenuClick(path) {
			this.$emit('menu-click', path)
		},
		handleLogout() {
			this.$emit('logout')
		}
	}
}
</script>

<style lang="scss" scoped>
.admin-sidebar {
	width: 220px;
	background: #FFFFFF;
	display: flex;
	flex-direction: column;
	box-shadow: 2px 0 8px rgba(0, 0, 0, 0.05);
	transition: width 0.3s;
	flex-shrink: 0;
	
	&.collapsed {
		width: 64px;
	}
	
	.sidebar-header {
		display: flex;
		align-items: center;
		padding: 20px 16px;
		border-bottom: 1px solid #F0F0F0;
		
		.logo-wrap {
			width: 36px;
			height: 36px;
			background: linear-gradient(135deg, #00A870, #36B37E);
			border-radius: 10px;
			display: flex;
			align-items: center;
			justify-content: center;
			flex-shrink: 0;
			
			.logo {
				width: 24px;
				height: 24px;
			}
		}
		
		.brand-name {
			font-size: 18px;
			font-weight: 700;
			color: #303133;
			margin-left: 12px;
			white-space: nowrap;
		}
	}
	
	.menu-list {
		flex: 1;
		padding: 12px 8px;
		overflow-y: auto;
		
		.menu-item {
			display: flex;
			align-items: center;
			padding: 12px 14px;
			border-radius: 8px;
			margin-bottom: 4px;
			cursor: pointer;
			transition: all 0.2s;
			
			.menu-text {
				font-size: 14px;
				color: #606266;
				margin-left: 12px;
				white-space: nowrap;
			}
			
			&:hover {
				background: #F5F7FA;
			}
			
			&.active {
				background: rgba(0, 168, 112, 0.1);
				
				.menu-text {
					color: #00A870;
					font-weight: 600;
				}
			}
		}
	}
	
	.sidebar-footer {
		padding: 12px;
		border-top: 1px solid #F0F0F0;
		
		.logout-btn {
			display: flex;
			align-items: center;
			justify-content: center;
			padding: 10px;
			border-radius: 8px;
			cursor: pointer;
			transition: background 0.2s;
			
			&:hover {
				background: #FEF0F0;
			}
			
			.logout-text {
				font-size: 13px;
				color: #909399;
				margin-left: 8px;
			}
		}
	}
}
</style>