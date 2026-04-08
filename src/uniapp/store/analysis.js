/**
 * 分析状态管理
 */

export default {
	namespaced: true,
	
	state: () => ({
		currentReportId: null,
		currentAnalysis: null,
		analysisList: [],
		uploadingImages: [],
		analysisConfig: {
			modelTier: 'basic',
			checkPart: '',
			checkTime: '',
			remarks: ''
		}
	}),
	
	getters: {
		currentReportId: state => state.currentReportId,
		currentAnalysisId: state => state.currentAnalysis?.id,
		hasAnalysis: state => !!state.currentAnalysis,
		uploadCount: state => state.uploadingImages.length,
		isUploading: state => state.uploadingImages.length > 0,
		currentConfig: state => state.analysisConfig
	},
	
	mutations: {
		SET_CURRENT_REPORT_ID(state, id) {
			state.currentReportId = id
		},
		SET_CURRENT_ANALYSIS(state, analysis) {
			state.currentAnalysis = analysis
		},
		SET_ANALYSIS_LIST(state, list) {
			state.analysisList = list
		},
		ADD_UPLOADING_IMAGE(state, image) {
			state.uploadingImages.push(image)
		},
		REMOVE_UPLOADING_IMAGE(state, id) {
			state.uploadingImages = state.uploadingImages.filter(img => img.id !== id)
		},
		CLEAR_UPLOADING_IMAGES(state) {
			state.uploadingImages = []
		},
		SET_ANALYSIS_CONFIG(state, config) {
			state.analysisConfig = { ...state.analysisConfig, ...config }
		},
		CLEAR_ANALYSIS_CONFIG(state) {
			state.analysisConfig = {
				checkType: '',
				checkPart: '',
				checkTime: '',
				remarks: ''
			}
		}
	},
	
	actions: {
		setCurrentReportId({ commit }, id) {
			commit('SET_CURRENT_REPORT_ID', id)
		},
		
		setCurrentAnalysis({ commit }, analysis) {
			commit('SET_CURRENT_ANALYSIS', analysis)
		},
		
		addUploadingImage({ commit }, image) {
			commit('ADD_UPLOADING_IMAGE', {
				...image,
				id: Date.now(),
				status: 'uploading'
			})
		},
		
		removeUploadingImage({ commit }, id) {
			commit('REMOVE_UPLOADING_IMAGE', id)
		},
		
		clearUploadingImages({ commit }) {
			commit('CLEAR_UPLOADING_IMAGES')
		},
		
		updateAnalysisConfig({ commit }, config) {
			commit('SET_ANALYSIS_CONFIG', config)
		},
		
		resetAnalysis({ commit }) {
			commit('SET_CURRENT_ANALYSIS', null)
			commit('CLEAR_UPLOADING_IMAGES')
			commit('CLEAR_ANALYSIS_CONFIG')
		}
	}
}
