/**
 * 国际化配置
 */

import { createI18n } from 'vue-i18n'
import zhCN from './zh-CN.js'
import enUS from './en-US.js'

const systemInfo = uni.getSystemInfoSync()
const systemLocale = systemInfo.language || 'zh-CN'

const savedLocale = uni.getStorageSync('locale')
const locale = savedLocale || (systemLocale.startsWith('en') ? 'en-US' : 'zh-CN')

export const i18n = createI18n({
	locale: locale,
	fallbackLocale: 'zh-CN',
	messages: {
		'zh-CN': zhCN,
		'en-US': enUS
	}
})

export const setLocale = (newLocale) => {
	locale = newLocale
	i18n.global.locale = newLocale
	uni.setStorageSync('locale', newLocale)
	uni.setStorageSync('localeIndex', newLocale === 'zh-CN' ? 0 : 1)
}

export const getLocale = () => {
	return locale
}

export const t = (key) => {
	return i18n.global.t(key)
}

export default i18n
