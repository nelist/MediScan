<template>
	<view class="hospital-detail-page">
		<!-- 医院信息 -->
		<view class="hospital-header">
			<view class="hospital-image">
				<image :src="hospital.image || '/static/logo.png'" mode="aspectFill"></image>
			</view>
			<view class="hospital-basic">
				<text class="hospital-name">{{ hospital.name }}</text>
				<view class="hospital-tags">
					<text class="tag level">{{ hospital.level }}</text>
					<text v-for="(tag, index) in hospital.tags" :key="index" class="tag">
						{{ tag }}
					</text>
				</view>
				<view class="hospital-address-row">
					<uni-icons type="location" size="14" color="#666666"></uni-icons>
					<text class="hospital-address">{{ hospital.address }}</text>
				</view>
			</view>
		</view>

		<!-- 快速操作 -->
		<view class="quick-actions">
			<view class="action-item" @click="callHospital">
				<view class="action-icon-wrap">
					<uni-icons type="phone" size="24" color="#007AFF"></uni-icons>
				</view>
				<text class="action-text">电话咨询</text>
			</view>
			<view class="action-item" @click="navigateHospital">
				<view class="action-icon-wrap">
					<uni-icons type="location" size="24" color="#007AFF"></uni-icons>
				</view>
				<text class="action-text">导航前往</text>
			</view>
			<view class="action-item" @click="onlineConsult">
				<view class="action-icon-wrap">
					<uni-icons type="chat" size="24" color="#007AFF"></uni-icons>
				</view>
				<text class="action-text">在线问诊</text>
			</view>
		</view>

		<!-- 擅长领域 -->
		<view class="section">
			<view class="section-title">擅长领域</view>
			<view class="specialty-list">
				<text v-for="(spec, index) in hospital.specialties" :key="index" class="specialty-item">
					{{ spec }}
				</text>
			</view>
		</view>

		<!-- 科室列表 -->
		<view class="section">
			<view class="section-title">科室列表</view>
			<view class="department-list">
				<view 
					v-for="dept in hospital.departments" 
					:key="dept.id"
					class="department-item"
					@click="selectDepartment(dept)"
				>
					<text class="dept-name">{{ dept.name }}</text>
					<uni-icons type="right" size="16" color="#CCCCCC"></uni-icons>
				</view>
			</view>
		</view>

		<!-- 医院简介 -->
		<view class="section">
			<view class="section-title">医院简介</view>
			<text class="hospital-desc">{{ hospital.description }}</text>
		</view>
	</view>
</template>

<script>
import { medicalApi } from '@/api/medical.js'

export default {
	data() {
		return {
			hospitalId: null,
			hospital: {}
		}
	},
	onLoad(options) {
		if (options.id) {
			this.hospitalId = options.id
			this.loadHospital()
		}
	},
	methods: {
		async loadHospital() {
			try {
				const data = await medicalApi.getHospitalDetail(this.hospitalId)
				this.hospital = data
			} catch (e) {
				// 使用默认数据
				this.hospital = {
					id: 1,
					name: '北京协和医院',
					level: '三甲医院',
					address: '北京市东城区帅府园1号',
					tags: ['国家重点', '疑难病诊治'],
					specialties: ['综合诊疗', '多学科协作', '精准医疗'],
					departments: [
						{ id: 1, name: '呼吸内科' },
						{ id: 2, name: '心血管内科' },
						{ id: 3, name: '神经内科' },
						{ id: 4, name: '骨科' },
						{ id: 5, name: '普外科' }
					],
					description: '北京协和医院是集医疗、教学、科研于一体的大型三级甲等综合医院，是国家卫生健康委指定的全国疑难重症诊治指导中心。'
				}
			}
		},

		callHospital() {
			if (this.hospital.phone) {
				uni.makePhoneCall({ phoneNumber: this.hospital.phone })
			}
		},

		navigateHospital() {
			uni.openLocation({
				latitude: this.hospital.latitude || 39.9042,
				longitude: this.hospital.longitude || 116.4074,
				name: this.hospital.name,
				address: this.hospital.address
			})
		},

		onlineConsult() {
			uni.showToast({ title: '功能开发中', icon: 'none' })
		},

		selectDepartment(dept) {
			uni.showToast({ title: `查看${dept.name}`, icon: 'none' })
		}
	}
}
</script>

<style lang="scss" scoped>
.hospital-detail-page {
	min-height: 100vh;
	background: #F8F8F8;
}

.hospital-header {
	background: #FFFFFF;
	padding: 32rpx;

	.hospital-image {
		width: 100%;
		height: 300rpx;
		border-radius: 24rpx;
		overflow: hidden;
		margin-bottom: 24rpx;

		image {
			width: 100%;
			height: 100%;
		}
	}

	.hospital-basic {
		.hospital-name {
			font-size: 36rpx;
			font-weight: 600;
			color: #333333;
			display: block;
			margin-bottom: 16rpx;
		}

		.hospital-tags {
			display: flex;
			flex-wrap: wrap;
			gap: 12rpx;
			margin-bottom: 16rpx;

			.tag {
				font-size: 24rpx;
				color: #007AFF;
				background: #E8F4FF;
				padding: 8rpx 16rpx;
				border-radius: 8rpx;

				&.level {
					background: #FFF3E0;
					color: #FF9500;
				}
			}
		}

		.hospital-address-row {
			display: flex;
			align-items: center;
			gap: 6rpx;

			.hospital-address {
				font-size: 26rpx;
				color: #666666;
			}
		}
	}
}

.quick-actions {
	display: flex;
	justify-content: space-around;
	padding: 32rpx;
	background: #FFFFFF;
	margin-top: 2rpx;

	.action-item {
		display: flex;
		flex-direction: column;
		align-items: center;

		.action-icon-wrap {
			width: 80rpx;
			height: 80rpx;
			background: linear-gradient(135deg, rgba(0, 122, 255, 0.08) 0%, rgba(0, 191, 165, 0.08) 100%);
			border-radius: 20rpx;
			display: flex;
			align-items: center;
			justify-content: center;
			margin-bottom: 12rpx;
		}

		.action-text {
			font-size: 26rpx;
			color: #666666;
		}
	}
}

.section {
	padding: 32rpx;
	background: #FFFFFF;
	margin-top: 20rpx;

	.section-title {
		font-size: 32rpx;
		font-weight: 600;
		color: #333333;
		margin-bottom: 20rpx;
	}
}

.specialty-list {
	display: flex;
	flex-wrap: wrap;
	gap: 16rpx;

	.specialty-item {
		font-size: 26rpx;
		color: #666666;
		background: #F8F8F8;
		padding: 12rpx 20rpx;
		border-radius: 32rpx;
	}
}

.department-list {
	.department-item {
		display: flex;
		justify-content: space-between;
		align-items: center;
		padding: 24rpx 0;
		border-bottom: 1px solid #F2F2F2;

		&:last-child {
			border-bottom: none;
		}

		.dept-name {
			font-size: 28rpx;
			color: #333333;
		}
	}
}

.hospital-desc {
	font-size: 28rpx;
	color: #666666;
	line-height: 1.8;
}
</style>
