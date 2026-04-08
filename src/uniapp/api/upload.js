/**
 * 上传相关 API
 */

import { upload } from '@/utils/request.js'

export const uploadApi = {
	uploadImage(filePath, params = {}) {
		return upload(filePath, { formData: params })
	},
	
	uploadAvatar(filePath) {
		return upload(filePath, { type: 'avatar' })
	}
}
