/**
 * 就医辅助相关 API
 */

import { get } from '@/utils/request.js'

export const medicalApi = {
	// 根据病情获取科室推荐
	getDepartmentRecommendation(condition) {
		return get('/api/medical/department/recommend', { condition })
	},
	
	// 获取科室列表
	getDepartmentList(params) {
		return get('/api/medical/department/list', params)
	},
	
	// 获取医院列表
	getHospitalList(params) {
		return get('/api/medical/hospital/list', params)
	},
	
	// 获取医院详情
	getHospitalDetail(hospitalId) {
		return get(`/api/medical/hospital/${hospitalId}`)
	},
	
	// 获取附近医院
	getNearbyHospitals(latitude, longitude, radius = 5000) {
		return get('/api/medical/hospital/nearby', {
			latitude,
			longitude,
			radius
		})
	},
	
	// 搜索医院
	searchHospitals(keyword) {
		return get('/api/medical/hospital/search', { keyword })
	}
}
