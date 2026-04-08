/**
 * AI 分析相关 API
 */

import { get, post } from '@/utils/request.js'


export const analysisApi = {
	// 开始分析
	startAnalysis(data) {
		return post('/api/analysis/start', data)
	},
	
	// 获取分析进度
	getProgress(analysisId) {
		return get(`/api/analysis/progress/${analysisId}`)
	},
	
	// 获取分析进度 (别名)
	getAnalysisProgress(analysisId) {
		return get(`/api/analysis/progress/${analysisId}`)
	},
	
	// 获取分析结果
	getAnalysisResult(reportId) {
		return get(`/api/analysis/result/${reportId}`)
	},

	
	// 影像 OCR 识别
	ocrRecognition(imageId) {
		return post('/api/analysis/ocr', { imageId })
	},
	
	// 获取分析历史
	getAnalysisHistory(params) {
		return get('/api/analysis/history', params)
	},
	
	// 删除分析记录
	deleteAnalysis(reportId) {
		return post(`/api/analysis/delete/${reportId}`)
	}
}
