/**
 * Store 入口文件
 */

import { createStore } from 'vuex'
import user from './user.js'
import settings from './settings.js'
import analysis from './analysis.js'

const store = createStore({
	modules: {
		user,
		settings,
		analysis
	}
})

export default store
