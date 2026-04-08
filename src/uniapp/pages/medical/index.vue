<template>
	<view class="medical-page">
		<!-- 科室推荐 -->
		<view class="section">
			<view class="section-header">
				<text class="section-title">科室推荐</text>
			</view>
			<view class="department-grid">
				<view 
					v-for="dept in departments" 
					:key="dept.id"
					class="department-item"
					@click="selectDepartment(dept)"
				>
					<view class="dept-icon-wrap">
						<uni-icons :type="dept.iconType || 'plus'" size="28" color="#007AFF"></uni-icons>
					</view>
					<text class="dept-name">{{ dept.name }}</text>
				</view>
			</view>
		</view>

		<!-- 医院推荐 -->
		<view class="section">
			<view class="section-header">
				<text class="section-title">医院推荐</text>
				<view class="section-more" @click="viewAllHospitals">
					<text>查看全部</text>
					<uni-icons type="right" size="14" color="#007AFF"></uni-icons>
				</view>
			</view>
			<view class="hospital-list">
				<view 
					v-for="hospital in hospitals" 
					:key="hospital.id"
					class="hospital-card"
					@click="goHospitalDetail(hospital.id)"
				>
					<view class="hospital-image">
						<image :src="hospital.image || '/static/logo.png'" mode="aspectFill"></image>
					</view>
					<view class="hospital-info">
						<text class="hospital-name">{{ hospital.name }}</text>
						<text class="hospital-level">{{ hospital.level }}</text>
						<text class="hospital-specialty">{{ hospital.specialty }}</text>
						<view class="hospital-tags">
							<text v-for="(tag, index) in hospital.tags" :key="index" class="tag">
								{{ tag }}
							</text>
						</view>
					</view>
					<view class="hospital-actions">
						<view class="action-btn" @click.stop="callHospital(hospital)">
							<uni-icons type="phone" size="20" color="#007AFF"></uni-icons>
						</view>
						<view class="action-btn" @click.stop="navigateHospital(hospital)">
							<uni-icons type="location" size="20" color="#007AFF"></uni-icons>
						</view>
					</view>
				</view>
			</view>
		</view>
	</view>
</template>

<script>
import { medicalApi } from '@/api/medical.js'

export default {
	data() {
		return {
			departments: [],
			hospitals: []
		}
	},
	onLoad() {
		this.loadData()
	},
	methods: {
		async loadData() {
			await Promise.all([
				this.loadDepartments(),
				this.loadHospitals()
			])
		},

		async loadDepartments() {
			try {
				const locale = uni.getStorageSync('locale') || 'zh-CN'
				const list = await medicalApi.getDepartmentList({ locale })
				this.departments = list || this.getDefaultDepartments()
			} catch (e) {
				this.departments = this.getDefaultDepartments()
			}
		},

		getDefaultDepartments() {
			return [
				{ id: 1, iconType: 'heart', name: '呼吸内科' },
				{ id: 2, iconType: 'heart-filled', name: '心血管内科' },
				{ id: 3, iconType: 'brain', name: '神经内科' },
				{ id: 4, iconType: 'medkit', name: '骨科' },
				{ id: 5, iconType: 'plus', name: '外科' },
				{ id: 6, iconType: 'eye', name: '眼科' },
				{ id: 7, iconType: 'sound', name: '耳鼻喉科' },
				{ id: 8, iconType: 'tooth', name: '口腔科' }
			]
		},

		async loadHospitals() {
			try {
				const list = await medicalApi.getHospitalList({ limit: 5 })
				this.hospitals = list || this.getDefaultHospitals()
			} catch (e) {
				this.hospitals = this.getDefaultHospitals()
			}
		},

		getDefaultHospitals() {
			return [
				{
					id: 1,
					name: '北京协和医院',
					level: '三甲医院',
					specialty: '综合实力全国领先',
					tags: ['国家重点', '疑难病诊治'],
					image: '',
					phone: '010-69156114',
					latitude: 39.9042,
					longitude: 116.4074
				},
				{
					id: 2,
					name: '中国人民解放军总医院',
					level: '三甲医院',
					specialty: '多学科综合诊疗',
					tags: ['军队医院', '高端医疗'],
					image: '',
					phone: '010-68182255',
					latitude: 39.9142,
					longitude: 116.4274
				},
				{
					id: 3,
					name: '首都医科大学附属北京天坛医院',
					level: '三甲医院',
					specialty: '神经科权威',
					tags: ['神经外科', '脑血管病'],
					image: '',
					phone: '010-59976555',
					latitude: 39.9442,
					longitude: 116.4174
				}
			]
		},

		selectDepartment(dept) {
			uni.showToast({ title: `查看${dept.name}相关医院`, icon: 'none' })
		},

		viewAllHospitals() {
			uni.showToast({ title: '查看全部医院', icon: 'none' })
		},

		goHospitalDetail(id) {
			uni.navigateTo({ url: `/pages/medical/hospital?id=${id}` })
		},

		callHospital(hospital) {
			if (hospital.phone) {
				uni.makePhoneCall({
					phoneNumber: hospital.phone
				})
			}
		},

		navigateHospital(hospital) {
			uni.openLocation({
				latitude: hospital.latitude,
				longitude: hospital.longitude,
				name: hospital.name,
				address: hospital.address || hospital.name
			})
		}
	}
}
</script>

<style lang="scss" scoped>
$primary-color: #007AFF;
$teal-color: #00BFA5;
$bg-color: #F5F7FA;
$card-bg: #FFFFFF;
$text-primary: #1A1A1A;

.medical-page {
	min-height: 100vh;
	background: $bg-color;
}

.section {
	padding: 24rpx 32rpx;

	.section-header {
		display: flex;
		justify-content: space-between;
		align-items: center;
		margin-bottom: 20rpx;

		.section-title {
			font-size: 32rpx;
			font-weight: 600;
			color: $text-primary;
		}

		.section-more {
			display: flex;
			align-items: center;
			gap: 4rpx;
			font-size: 26rpx;
			color: $primary-color;
		}
	}
}

.department-grid {
	display: grid;
	grid-template-columns: repeat(4, 1fr);
	gap: 16rpx;
	background: $card-bg;
	border-radius: 20rpx;
	padding: 20rpx;

	.department-item {
		display: flex;
		flex-direction: column;
		align-items: center;
		padding: 20rpx 12rpx;
		background: linear-gradient(135deg, rgba(0, 122, 255, 0.06) 0%, rgba(0, 191, 165, 0.06) 100%);
		border-radius: 16rpx;

		.dept-icon-wrap {
			width: 64rpx;
			height: 64rpx;
			display: flex;
			align-items: center;
			justify-content: center;
			margin-bottom: 8rpx;
		}

		.dept-name {
			font-size: 22rpx;
			color: $text-primary;
			text-align: center;
		}
	}
}

.hospital-list {
	.hospital-card {
		display: flex;
		background: $card-bg;
		border-radius: 20rpx;
		padding: 24rpx;
		margin-bottom: 20rpx;
		box-shadow: 0 4rpx 16rpx rgba(0, 0, 0, 0.04);

		.hospital-image {
			width: 140rpx;
			height: 140rpx;
			border-radius: 16rpx;
			overflow: hidden;
			margin-right: 20rpx;
			flex-shrink: 0;
			background: linear-gradient(135deg, rgba(0, 122, 255, 0.08) 0%, rgba(0, 191, 165, 0.08) 100%);

			image {
				width: 100%;
				height: 100%;
			}
		}

		.hospital-info {
			flex: 1;

			.hospital-name {
				font-size: 30rpx;
				font-weight: 600;
				color: $text-primary;
				display: block;
				margin-bottom: 8rpx;
			}

			.hospital-level {
				font-size: 22rpx;
				color: $teal-color;
				background: rgba(0, 191, 165, 0.1);
				padding: 4rpx 12rpx;
				border-radius: 6rpx;
				display: inline-block;
				margin-bottom: 8rpx;
			}

			.hospital-specialty {
				font-size: 24rpx;
				color: #666666;
				display: block;
				margin-bottom: 8rpx;
			}

			.hospital-tags {
				display: flex;
				flex-wrap: wrap;
				gap: 8rpx;

				.tag {
					font-size: 22rpx;
					color: #666666;
					background: #F5F5F5;
					padding: 4rpx 12rpx;
					border-radius: 6rpx;
				}
			}
		}

		.hospital-actions {
			display: flex;
			flex-direction: column;
			justify-content: center;
			gap: 12rpx;

			.action-btn {
				width: 60rpx;
				height: 60rpx;
				background: linear-gradient(135deg, rgba(0, 122, 255, 0.08) 0%, rgba(0, 191, 165, 0.08) 100%);
				border-radius: 12rpx;
				display: flex;
				align-items: center;
				justify-content: center;

				.action-icon {
					font-size: 24rpx;
					color: $primary-color;
					font-weight: bold;
				}
			}
		}
	}
}
</style>
