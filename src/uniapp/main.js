/**
 * MediScan - 医疗影像 AI 诊断分析 APP
 * 入口文件
 */

import { createSSRApp } from 'vue'
import App from './App.vue'
import store from './store/index.js'
import uniIcons from './uni_modules/uni-icons/components/uni-icons/uni-icons.vue'

export function createApp() {
	const app = createSSRApp(App)
	app.use(store)
	app.component('uni-icons', uniIcons)
	return {
		app
	}
}
