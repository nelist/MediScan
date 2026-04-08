/**
 * 报告相关 API
 */

import { get, post } from '@/utils/request.js'

export const reportApi = {
	// 获取报告列表
	getReportList(params) {
		return get('/api/report/list', params)
	},
	
	// 获取报告详情
	getReportDetail(reportId) {
		return get(`/api/report/${reportId}`)
	},
	
	// 收藏报告
	collectReport(reportId) {
		return post(`/api/report/collect/${reportId}`)
	},
	
	// 取消收藏
	uncollectReport(reportId) {
		return post(`/api/report/uncollect/${reportId}`)
	},
	
	// 重命名报告
	renameReport(reportId, name) {
		return post(`/api/report/rename/${reportId}`, { name })
	},
	
	// 删除报告
	deleteReport(reportId) {
		return post(`/api/report/delete/${reportId}`)
	},
	
	// 导出 PDF
	exportPdf(reportId) {
		return get(`/api/report/export/${reportId}`)
	},
	
	// 生成分享链接
	createShareLink(reportId, options = {}) {
		return post(`/api/report/share/${reportId}`, options)
	},
	
	// 获取分享内容
	getShareContent(shareToken) {
		return get(`/api/report/share/${shareToken}`)
	},
	
	// 获取术语词典
	getTermDictionary() {
		return get('/api/report/terms')
	}
}
