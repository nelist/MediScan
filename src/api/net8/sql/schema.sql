-- MediScan Database Schema
-- PostgreSQL

-- AdminUsers 表
CREATE TABLE "AdminUsers" (
    "Id" SERIAL PRIMARY KEY,
    "Username" VARCHAR(50) NOT NULL UNIQUE,
    "PasswordHash" VARCHAR(100) NOT NULL,
    "CreateTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Users 表
CREATE TABLE "Users" (
    "Id" SERIAL PRIMARY KEY,
    "Nickname" VARCHAR(50) NOT NULL,
    "Phone" VARCHAR(20),
    "Email" VARCHAR(100),
    "Avatar" VARCHAR(500),
    "PasswordHash" VARCHAR(100) NOT NULL,
    "WechatOpenId" VARCHAR(100),
    "Balance" INTEGER DEFAULT 0,
    "FreeTimes" INTEGER DEFAULT 5,
    "LastFreeTimeReset" TIMESTAMP,
    "Status" INTEGER DEFAULT 0,
    "CreateTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "LastLoginTime" TIMESTAMP,
    "Token" VARCHAR(500),
    "TokenExpireTime" TIMESTAMP
);

CREATE UNIQUE INDEX "IX_Users_Email" ON "Users" ("Email") WHERE "Email" IS NOT NULL;
CREATE UNIQUE INDEX "IX_Users_Phone" ON "Users" ("Phone") WHERE "Phone" IS NOT NULL;
CREATE UNIQUE INDEX "IX_Users_WechatOpenId" ON "Users" ("WechatOpenId") WHERE "WechatOpenId" IS NOT NULL;

-- MedicalRecords 表
CREATE TABLE "MedicalRecords" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" INTEGER NOT NULL,
    "Name" VARCHAR(50),
    "Gender" INTEGER DEFAULT 0,
    "Age" INTEGER,
    "PastHistory" TEXT,
    "AllergyHistory" TEXT,
    "UpdateTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT "FK_MedicalRecords_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users"("Id") ON DELETE CASCADE
);

CREATE UNIQUE INDEX "IX_MedicalRecords_UserId" ON "MedicalRecords" ("UserId");

-- AnalysisReports 表
CREATE TABLE "AnalysisReports" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" INTEGER NOT NULL,
    "Type" VARCHAR(20) DEFAULT 'CT',
    "CheckPart" VARCHAR(50),
    "CheckTime" TIMESTAMP,
    "Remarks" VARCHAR(500),
    "RiskLevel" INTEGER DEFAULT 0,
    "Findings" TEXT,
    "Diagnosis" TEXT,
    "HomeCare" TEXT,
    "RecheckAdvice" TEXT,
    "HospitalGuide" TEXT,
    "Lesions" TEXT,
    "Terms" TEXT,
    "Annotations" TEXT,
    "Status" INTEGER DEFAULT 1,
    "CreateTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT "FK_AnalysisReports_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users"("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_AnalysisReports_UserId" ON "AnalysisReports" ("UserId");

-- ReportImages 表
CREATE TABLE "ReportImages" (
    "Id" SERIAL PRIMARY KEY,
    "ReportId" INTEGER NOT NULL,
    "Url" VARCHAR(500) NOT NULL,
    "ThumbnailUrl" VARCHAR(500),
    "FileName" VARCHAR(50),
    "FileSize" BIGINT DEFAULT 0,
    "FileType" VARCHAR(20),
    "UploadTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT "FK_ReportImages_AnalysisReports_ReportId" FOREIGN KEY ("ReportId") REFERENCES "AnalysisReports"("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_ReportImages_ReportId" ON "ReportImages" ("ReportId");

-- RechargeRecords 表
CREATE TABLE "RechargeRecords" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" INTEGER NOT NULL,
    "PackageId" INTEGER NOT NULL,
    "PackageName" VARCHAR(50) NOT NULL,
    "Count" INTEGER NOT NULL,
    "Price" DECIMAL(10, 2) NOT NULL,
    "PayMethod" INTEGER,
    "OrderNo" VARCHAR(100),
    "TransactionId" VARCHAR(100),
    "Status" INTEGER DEFAULT 0,
    "CreateTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "PayTime" TIMESTAMP,
    "ExpireTime" TIMESTAMP,
    CONSTRAINT "FK_RechargeRecords_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_RechargeRecords_Packages_PackageId" FOREIGN KEY ("PackageId") REFERENCES "Packages"("Id")
);

CREATE INDEX "IX_RechargeRecords_UserId" ON "RechargeRecords" ("UserId");

-- Packages 表
CREATE TABLE "Packages" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(50) NOT NULL,
    "Count" INTEGER NOT NULL,
    "Price" DECIMAL(10, 2) NOT NULL,
    "OriginalPrice" DECIMAL(10, 2),
    "Description" VARCHAR(500),
    "Sort" INTEGER DEFAULT 0,
    "IsActive" BOOLEAN DEFAULT TRUE,
    "CreateTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- FreeQuotaConfigs 表
CREATE TABLE "FreeQuotaConfigs" (
    "Id" SERIAL PRIMARY KEY,
    "TouristFreeCount" INTEGER DEFAULT 3,
    "NewUserFreeCount" INTEGER DEFAULT 5,
    "UpdateTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Departments 表
CREATE TABLE "Departments" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(50) NOT NULL,
    "NameEn" VARCHAR(10),
    "Icon" VARCHAR(20),
    "Description" VARCHAR(500),
    "Sort" INTEGER DEFAULT 0,
    "IsActive" BOOLEAN DEFAULT TRUE
);

-- Hospitals 表
CREATE TABLE "Hospitals" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "NameEn" VARCHAR(100),
    "Image" VARCHAR(500),
    "Level" VARCHAR(50),
    "Specialty" VARCHAR(200),
    "Address" VARCHAR(500),
    "Latitude" DOUBLE PRECISION,
    "Longitude" DOUBLE PRECISION,
    "Phone" VARCHAR(20),
    "Tags" TEXT,
    "Specialties" TEXT,
    "Departments" TEXT,
    "Description" VARCHAR(1000),
    "Sort" INTEGER DEFAULT 0,
    "IsActive" BOOLEAN DEFAULT TRUE,
    "CreateTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- SystemConfigs 表
CREATE TABLE "SystemConfigs" (
    "Id" SERIAL PRIMARY KEY,
    "Key" VARCHAR(100) NOT NULL,
    "Value" VARCHAR(1000),
    "Description" VARCHAR(500),
    "UpdateTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Protocols 表
CREATE TABLE "Protocols" (
    "Id" SERIAL PRIMARY KEY,
    "Type" VARCHAR(50) NOT NULL,
    "Content" TEXT NOT NULL,
    "Locale" VARCHAR(10) DEFAULT 'zh-CN',
    "UpdateTime" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 初始化数据
INSERT INTO "Packages" ("Id", "Name", "Count", "Price", "OriginalPrice", "Sort") VALUES
(1, '体验套餐', 1, 9.90, NULL, 1),
(2, '月度套餐', 5, 39.90, 49.50, 2),
(3, '季度套餐', 15, 99.00, 148.50, 3),
(4, '年度套餐', 50, 299.00, 499.00, 4);

INSERT INTO "FreeQuotaConfigs" ("Id", "TouristFreeCount", "NewUserFreeCount") VALUES
(1, 3, 5);

INSERT INTO "Departments" ("Id", "Name", "NameEn", "Icon", "Sort") VALUES
(1, '呼吸内科', 'Respiratory', '🫁', 1),
(2, '心血管内科', 'Cardiology', '❤️', 2),
(3, '神经内科', 'Neurology', '🧠', 3),
(4, '骨科', 'Orthopedics', '🦴', 4),
(5, '外科', 'Surgery', '🔪', 5),
(6, '眼科', 'Ophthalmology', '👁️', 6),
(7, '耳鼻喉科', 'ENT', '👂', 7),
(8, '口腔科', 'Dentistry', '🦷', 8);

INSERT INTO "Hospitals" ("Id", "Name", "Level", "Specialty", "Tags", "Specialties", "Description", "Sort") VALUES
(1, '北京协和医院', '三甲医院', '综合实力全国领先', '["国家重点", "疑难病诊治"]', '["综合诊疗", "多学科协作", "精准医疗"]', '北京协和医院是集医疗、教学、科研于一体的大型三级甲等综合医院', 1),
(2, '中国人民解放军总医院', '三甲医院', '多学科综合诊疗', '["军队医院", "高端医疗"]', '["综合诊疗", "军事医学", "高端体检"]', '中国人民解放军总医院是全军规模最大的综合性医院', 2),
(3, '首都医科大学附属北京天坛医院', '三甲医院', '神经科权威', '["神经外科", "脑血管病"]', '["神经外科", "脑血管病", "脑肿瘤"]', '天坛医院是以神经外科为先导的全国知名医院', 3);

INSERT INTO "Protocols" ("Id", "Type", "Content", "Locale") VALUES
(1, 'user', '一、服务条款的确认和接受\n欢迎使用 MediScan AI 医疗影像诊断服务...', 'zh-CN'),
(2, 'privacy', '一、信息收集\n我们收集您在使用服务时主动提供的信息...', 'zh-CN'),
(3, 'disclaimer', '一、重要声明\nMediScan 提供的 AI 智能分析服务仅作为医疗辅助参考工具...', 'zh-CN');

-- 默认管理员账号 (密码: admin123)
-- 密码哈希 = SHA256("admin123" + "MediScanAdminSalt")
INSERT INTO "AdminUsers" ("Id", "Username", "PasswordHash") VALUES
(1, 'admin', 'K7gNU3sdo+OL0wNhqoVWhr3g6s1xYv72ol/pe/Unols=');
