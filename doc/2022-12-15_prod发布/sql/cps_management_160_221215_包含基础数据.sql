/*
 Navicat Premium Data Transfer

 Source Server         : 本地
 Source Server Type    : MySQL
 Source Server Version : 80030
 Source Host           : localhost:3306
 Source Schema         : cps_management

 Target Server Type    : MySQL
 Target Server Version : 80030
 File Encoding         : 65001

 Date: 15/12/2022 10:20:05
*/
--
-- Current Database: `cps_management`
--

CREATE DATABASE IF NOT EXISTS `cps_management` DEFAULT CHARACTER SET utf8mb4;

USE `cps_management`;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for t_allot_materialmap
-- ----------------------------
DROP TABLE IF EXISTS `t_allot_materialmap`;
CREATE TABLE `t_allot_materialmap`  (
  `id` bigint NOT NULL COMMENT '单据内码',
  `book_id` bigint NOT NULL COMMENT '账册Id',
  `material_id` bigint NOT NULL COMMENT '海关料Id',
  `is_disable` bit(1) NOT NULL DEFAULT b'0' COMMENT '是否禁用',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_book_id`(`book_id`) USING BTREE COMMENT '海关账册',
  INDEX `idx_material_id`(`material_id`) USING BTREE COMMENT '海关料件'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_allot_materialmap
-- ----------------------------

-- ----------------------------
-- Table structure for t_allot_materialmapdata
-- ----------------------------
DROP TABLE IF EXISTS `t_allot_materialmapdata`;
CREATE TABLE `t_allot_materialmapdata`  (
  `id` bigint NOT NULL COMMENT '主键Id',
  `map_id` bigint NOT NULL COMMENT '映射主键Id',
  `material_id` bigint NOT NULL COMMENT 'ERP物料Id',
  `material_name` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'ERP物料名称',
  `material_number` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'ERP物料编码',
  `specification` varchar(300) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'ERP规格型号',
  `use_org_name` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT 'ERP物料组织名称',
  `category_id` int NOT NULL COMMENT 'ERP物料存货类别',
  `is_disable` bit(1) NOT NULL DEFAULT b'0' COMMENT '是否禁用',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_map_id`(`map_id`) USING BTREE COMMENT '料件分配Id',
  INDEX `idx_material_id`(`material_id`) USING BTREE COMMENT 'Erp物料内码',
  INDEX `idx_material_number`(`material_number`) USING BTREE COMMENT 'Erp物料编码'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_allot_materialmapdata
-- ----------------------------

-- ----------------------------
-- Table structure for t_allot_materialpmap
-- ----------------------------
DROP TABLE IF EXISTS `t_allot_materialpmap`;
CREATE TABLE `t_allot_materialpmap`  (
  `id` bigint NOT NULL COMMENT '单据内码',
  `book_id` bigint NOT NULL COMMENT '账册Id',
  `materialp_id` bigint NOT NULL COMMENT '海关料Id',
  `eng_name` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '工程名称',
  `is_disable` bit(1) NOT NULL DEFAULT b'0' COMMENT '是否禁用',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_book_id`(`book_id`) USING BTREE COMMENT '海关账册',
  INDEX `idx_materialp_id`(`materialp_id`) USING BTREE COMMENT '海关成品'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_allot_materialpmap
-- ----------------------------

-- ----------------------------
-- Table structure for t_allot_materialpmapdata
-- ----------------------------
DROP TABLE IF EXISTS `t_allot_materialpmapdata`;
CREATE TABLE `t_allot_materialpmapdata`  (
  `id` bigint NOT NULL COMMENT '主键Id',
  `map_id` bigint NOT NULL COMMENT '映射主键Id',
  `material_id` bigint NOT NULL COMMENT 'ERP物料Id',
  `material_name` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'ERP物料名称',
  `material_number` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'ERP物料编码',
  `specification` varchar(300) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'ERP规格型号',
  `use_org_name` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT 'ERP物料组织名称',
  `category_id` int NULL DEFAULT NULL COMMENT 'ERP物料存货类别',
  `is_disable` bit(1) NOT NULL DEFAULT b'0' COMMENT '是否禁用',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_map_id`(`map_id`) USING BTREE COMMENT '成品分配',
  INDEX `idx_material_id`(`material_id`) USING BTREE COMMENT 'Erp成品物料内码',
  INDEX `idx_material_number`(`material_number`) USING BTREE COMMENT 'Erp成品物料编码'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_allot_materialpmapdata
-- ----------------------------

-- ----------------------------
-- Table structure for t_base_book
-- ----------------------------
DROP TABLE IF EXISTS `t_base_book`;
CREATE TABLE `t_base_book`  (
  `id` bigint NOT NULL DEFAULT 0 COMMENT '内码ID',
  `number` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT '账册编码',
  `book_name` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT '账册名称',
  `company_Id` bigint NOT NULL COMMENT '备案公司Id',
  `book_type` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT '账册类型',
  `begin_date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '生效日期',
  `end_date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT '失效日期',
  `unified_coding` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT '统一编号',
  `book_Id` bigint NULL DEFAULT NULL COMMENT '旧账册Id',
  `comments` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '备注',
  `is_disable` bit(1) NOT NULL DEFAULT b'0' COMMENT '是否禁用',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_company_Id`(`company_Id`) USING BTREE COMMENT '备案公司',
  INDEX `idx_number`(`number`) USING BTREE COMMENT '账册编码',
  INDEX `idx_unified_coding`(`unified_coding`) USING BTREE COMMENT '统一编号'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_base_book
-- ----------------------------

-- ----------------------------
-- Table structure for t_base_company
-- ----------------------------
DROP TABLE IF EXISTS `t_base_company`;
CREATE TABLE `t_base_company`  (
  `id` bigint NOT NULL,
  `company_name` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT '备案公司名称',
  `address` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '公司地址',
  `org_Id` bigint NULL DEFAULT 0 COMMENT '组织Id',
  `credit_code` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '信用代码',
  `zip_code` varchar(45) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '邮政编码',
  `phone` varchar(45) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '联系方式',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_org_Id`(`org_Id`) USING BTREE COMMENT 'Erp组织内码'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_base_company
-- ----------------------------
INSERT INTO `t_base_company` VALUES (10000, '品新科技（深圳）有限公司', '深圳市盐田区海山街道鹏湾社区深盐路2015号盐田综合保税区沙头角片区工业区19栋7层', 100053, '914403007839327433', NULL, NULL, b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_company` VALUES (10001, '富润通科技（深圳）有限公司', '深圳市龙华区福城街道桔塘社区溢佳路6号溢佳工业园3号厂房301', 100052, '91440300MA5EQYGEXA', NULL, NULL, b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_company` VALUES (10002, '品鑫泰供应链（深圳）有限公司', '深圳市盐田区盐田街道东海社区明珠道15号盐田综合保税区海格云链大楼1号楼3001C', 1, '91440300073351258E', NULL, NULL, b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_company` VALUES (10003, '兴乔科技（中山）有限公司', '中山市翠亨新区五桂路16号3号楼第三层(住所申报)', 1127751, '91442000MA575M982U', NULL, NULL, b'0', NULL, NULL, NULL, NULL);

-- ----------------------------
-- Table structure for t_base_currency
-- ----------------------------
DROP TABLE IF EXISTS `t_base_currency`;
CREATE TABLE `t_base_currency`  (
  `id` bigint NOT NULL,
  `number` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL,
  `cury_name` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL,
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_cury_name`(`cury_name`) USING BTREE COMMENT '币别名称'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_base_currency
-- ----------------------------
INSERT INTO `t_base_currency` VALUES (10000, 'CNY', '人民币', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10001, 'HKD', '港币', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10002, 'EUR', '欧元', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10003, 'USD', '美元', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10004, 'JPY', '日元', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10005, 'SGD', '新加坡元', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10006, 'AUD', '澳大利亚元', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10007, 'NZD', '新西兰元', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10008, 'CAD', '加拿大元', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10009, 'GBP', '英镑', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10010, 'TWD', '新台币', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_currency` VALUES (10011, 'CHF', '瑞士法郎', b'0', NULL, NULL, NULL, NULL);

-- ----------------------------
-- Table structure for t_base_regions
-- ----------------------------
DROP TABLE IF EXISTS `t_base_regions`;
CREATE TABLE `t_base_regions`  (
  `id` bigint NOT NULL,
  `number` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL COMMENT '编码',
  `enumber` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL COMMENT '英文编码',
  `reg_name` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL COMMENT '名称',
  `reg_ename` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL COMMENT '英文名称',
  `europtronic_rate` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '优/普税率',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_reg_name`(`reg_name`) USING BTREE COMMENT '地区名称'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_base_regions
-- ----------------------------
INSERT INTO `t_base_regions` VALUES (10000, '110', 'HKG', '中国香港', 'Hong Kong', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10001, '111', 'IND', '印度', 'India', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10002, '112', 'IDN', '印度尼西亚', 'Indonesia', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10003, '116', 'JPN', '日本', 'Japan', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10004, '122', 'MYS', '马来西亚', 'Malaysia', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10005, '129', 'PHL', '菲律宾', 'Philippines', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10006, '132', 'SGP', '新加坡', 'Singapore', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10007, '133', 'KOR', '韩国', 'Korea, Rep.', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10008, '136', 'THA', '泰国', 'Thailand', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10009, '141', 'VNM', '越南', 'Viet Nam', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10010, '142', 'CHN', '中国', 'China', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10011, '143', 'TWN', '中国台湾', 'Taiwan, Prov.of China', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10012, '304', 'DEU', '德国', 'Germany', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10013, '305', 'FRA', '法国', 'France', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10014, '309', 'NLD', '荷兰', 'Netherlands', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10015, '324', 'MLT', '马耳他', 'Malta', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10016, '344', 'RUS', '俄罗斯联邦', 'Russian Federation', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10017, '352', 'CZE', '捷克', 'Czech Republic', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10018, '429', 'MEX', '墨西哥', 'Mexico', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10019, '440', 'SLV', '萨尔瓦多', 'El Salvador', 'H', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10020, '444', 'URY', '乌拉圭', 'Uruguay', 'L', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_regions` VALUES (10021, '502', 'USA', '美国', 'United States', 'L', b'0', NULL, NULL, NULL, NULL);

-- ----------------------------
-- Table structure for t_base_tradeway
-- ----------------------------
DROP TABLE IF EXISTS `t_base_tradeway`;
CREATE TABLE `t_base_tradeway`  (
  `id` bigint NOT NULL,
  `number` varchar(45) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `tray_name` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL,
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_base_tradeway
-- ----------------------------
INSERT INTO `t_base_tradeway` VALUES (10000, '0615', '进料对口', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_tradeway` VALUES (10001, '0654', '进料深加工', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_tradeway` VALUES (10002, '0657', '进料余料结转', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_tradeway` VALUES (10003, '0664', '进料料件复出', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_tradeway` VALUES (10004, '0864', '进料边角料复出', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_tradeway` VALUES (10005, '1371', '保税维修', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_tradeway` VALUES (10006, '5000', '料件进出区', b'0', NULL, NULL, NULL, NULL);
INSERT INTO `t_base_tradeway` VALUES (10007, 'AAAA', '库存调整', b'0', NULL, NULL, NULL, NULL);

-- ----------------------------
-- Table structure for t_base_unit
-- ----------------------------
DROP TABLE IF EXISTS `t_base_unit`;
CREATE TABLE `t_base_unit`  (
  `id` bigint NOT NULL,
  `number` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL,
  `unit_name` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL,
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_unit_name`(`unit_name`) USING BTREE COMMENT '单位名称'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_base_unit
-- ----------------------------
INSERT INTO `t_base_unit` VALUES (10000, '001', '台', b'0', '8and8', '2022-11-10 19:47:09', '8and8', '2022-11-10 19:47:09');
INSERT INTO `t_base_unit` VALUES (10001, '007', '个', b'0', '8and8', '2022-11-10 19:47:09', '8and8', '2022-11-10 19:48:09');
INSERT INTO `t_base_unit` VALUES (10002, '010', '张', b'0', '8and8', '2022-11-10 19:49:09', '8and8', '2022-11-10 19:49:09');
INSERT INTO `t_base_unit` VALUES (10003, '017', '块', b'0', '8and8', '2022-11-10 19:50:09', '8and8', '2022-11-10 19:50:09');
INSERT INTO `t_base_unit` VALUES (10004, '035', '千克', b'0', '8and8', '2022-11-10 19:51:09', '8and8', '2022-11-10 19:51:09');
INSERT INTO `t_base_unit` VALUES (10005, '054', '千个', b'0', '8and8', '2022-11-10 19:51:09', '8and8', '2022-11-10 19:52:14');

-- ----------------------------
-- Table structure for t_cust_bom
-- ----------------------------
DROP TABLE IF EXISTS `t_cust_bom`;
CREATE TABLE `t_cust_bom`  (
  `id` bigint NOT NULL COMMENT '单据内码',
  `number` varchar(45) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL COMMENT 'BOM编码',
  `book_Id` bigint NOT NULL COMMENT '账册Id',
  `materialp_Id` bigint NOT NULL COMMENT '成品Id',
  `is_disable` bit(1) NOT NULL DEFAULT b'0' COMMENT '是否禁用',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_materialp_Id`(`materialp_Id`) USING BTREE COMMENT '海关成品',
  INDEX `idx_book_Id`(`book_Id`) USING BTREE COMMENT '备案账册',
  INDEX `idx_number`(`number`) USING BTREE COMMENT 'BOM编码'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_cust_bom
-- ----------------------------

-- ----------------------------
-- Table structure for t_cust_bomchild
-- ----------------------------
DROP TABLE IF EXISTS `t_cust_bomchild`;
CREATE TABLE `t_cust_bomchild`  (
  `id` bigint NOT NULL COMMENT '单据内码',
  `bom_id` bigint NOT NULL COMMENT 'BOM  Id',
  `material_Id` bigint NOT NULL COMMENT '料件Id',
  `bom_used` decimal(23, 8) NOT NULL COMMENT '净耗',
  `bom_vesion_id` int NULL DEFAULT NULL COMMENT '单版本号',
  `tangible_loss` double NULL DEFAULT NULL COMMENT '有形损耗率(%)',
  `intangible_loss` double NULL DEFAULT NULL COMMENT '无形损耗率(%)',
  `bom_status` bit(1) NULL DEFAULT b'0' COMMENT '单耗申报状态',
  `bom_mtrl_rate` double NULL DEFAULT NULL COMMENT '保税料件比例（%）',
  `modify_mark` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改标志',
  `exe_mark` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '企业执行标志',
  `note` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '备注\r\n',
  `is_disable` bit(1) NOT NULL DEFAULT b'0' COMMENT '是否禁用',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_material_Id`(`material_Id`) USING BTREE COMMENT '海关料件',
  INDEX `idx_bom_id`(`bom_id`) USING BTREE COMMENT 'BOM内码'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_cust_bomchild
-- ----------------------------

-- ----------------------------
-- Table structure for t_cust_material
-- ----------------------------
DROP TABLE IF EXISTS `t_cust_material`;
CREATE TABLE `t_cust_material`  (
  `id` bigint NOT NULL COMMENT '单据内码',
  `number` varchar(45) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL COMMENT '料件编码',
  `mtrl_name` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT '料件名称',
  `mtrl_seq` int NOT NULL COMMENT '料件序号',
  `mtrl_no` int NOT NULL COMMENT '料件料号',
  `book_id` bigint NOT NULL COMMENT '账册Id',
  `declare_unit_id` bigint NOT NULL COMMENT '申报计量单位',
  `legal_unit_id` bigint NULL DEFAULT NULL COMMENT '法定计量单位',
  `legal_sed_unit_id` bigint NULL DEFAULT NULL COMMENT '法定第二计量单位',
  `currency_id` bigint NULL DEFAULT NULL COMMENT '币别Id',
  `price` decimal(23, 8) NULL DEFAULT NULL COMMENT '单价',
  `qty` decimal(23, 8) NULL DEFAULT NULL COMMENT '数量',
  `amount` decimal(23, 8) NULL DEFAULT NULL COMMENT '金额',
  `regions_id` bigint NULL DEFAULT NULL COMMENT '产销地区',
  `exem_method` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '免征方式',
  `main_mtrl_mark` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '主料标志',
  `modify_mark` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '修改标志',
  `description` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '规格型号',
  `mtrl_descrip` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '商品属性',
  `customs_mark` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '海关执行标志',
  `remark` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '备注',
  `is_disable` bit(1) NOT NULL DEFAULT b'0' COMMENT '是否禁用',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_mtrlno`(`mtrl_no`) USING BTREE COMMENT '料件料号',
  INDEX `idx_mtrl_seq`(`mtrl_seq`) USING BTREE COMMENT '料件序号',
  INDEX `idx_number`(`number`) USING BTREE COMMENT '料件编码',
  INDEX `idx_book_id`(`book_id`) USING BTREE COMMENT '备案账册'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_cust_material
-- ----------------------------

-- ----------------------------
-- Table structure for t_cust_materialp
-- ----------------------------
DROP TABLE IF EXISTS `t_cust_materialp`;
CREATE TABLE `t_cust_materialp`  (
  `id` bigint NOT NULL COMMENT '单据内码',
  `number` varchar(45) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL COMMENT '成品编码',
  `mtrl_name` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT '成品名称',
  `mtrl_seq` int NOT NULL COMMENT '成品序号',
  `mtrl_no` int NOT NULL COMMENT '成品料号',
  `book_id` bigint NOT NULL COMMENT '账册Id',
  `declare_unit_id` bigint NOT NULL COMMENT '申报计量单位',
  `legal_unit_id` bigint NULL DEFAULT NULL COMMENT '法定计量单位',
  `legal_sed_unit_id` bigint NULL DEFAULT NULL COMMENT '法定第二计量单位',
  `currency_id` bigint NULL DEFAULT NULL COMMENT '币别Id',
  `price` decimal(23, 8) NULL DEFAULT NULL COMMENT '单价',
  `qty` decimal(23, 8) NULL DEFAULT NULL COMMENT '数量',
  `amount` decimal(23, 8) NULL DEFAULT NULL COMMENT '金额',
  `out_bill_lossa` decimal(23, 8) NULL DEFAULT 0.00000000 COMMENT 'A耗',
  `out_bill_lossb` decimal(23, 8) NULL DEFAULT 0.00000000 COMMENT 'B耗',
  `out_bill_lossc` decimal(23, 8) NULL DEFAULT 0.00000000 COMMENT 'C耗',
  `regions_id` bigint NULL DEFAULT NULL COMMENT '产销国',
  `exem_method` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '免征方式',
  `perform_mark` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '单耗质疑标志',
  `modify_mark` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '修改标识',
  `customs_mark` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '海关执行标志',
  `negotiation_mark` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '磋商标志\n\n',
  `description` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '规格型号',
  `mtrl_descrip` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '商品属性',
  `remark` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '备注',
  `is_disable` bit(1) NOT NULL DEFAULT b'0' COMMENT '是否禁用',
  `is_deleted` bit(1) NOT NULL DEFAULT b'0' COMMENT '逻辑删除',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '创建人Id',
  `created_time` datetime NULL DEFAULT NULL COMMENT '禁用日期',
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '修改人Id',
  `modified_time` datetime NULL DEFAULT NULL COMMENT '修改时间',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_book_id`(`book_id`) USING BTREE COMMENT '备案账册',
  INDEX `idx_mtrl_no`(`mtrl_no`) USING BTREE COMMENT '成品料号',
  INDEX `idx_mtrl_seq`(`mtrl_seq`) USING BTREE COMMENT '成品序号',
  INDEX `idx_number`(`number`) USING BTREE COMMENT '成品编码'
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_cust_materialp
-- ----------------------------

-- ----------------------------
-- Table structure for t_sys_fileinfo_record
-- ----------------------------
DROP TABLE IF EXISTS `t_sys_fileinfo_record`;
CREATE TABLE `t_sys_fileinfo_record`  (
  `id` bigint NOT NULL,
  `created_time` datetime NULL DEFAULT NULL,
  `modified_time` datetime NULL DEFAULT NULL,
  `is_deleted` bit(1) NOT NULL DEFAULT b'0',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL,
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL,
  `file_name` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL COMMENT '原文件名包括扩展名',
  `reletivePath` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL COMMENT '相对路径',
  `extension_name` varchar(8) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NOT NULL COMMENT '扩展名',
  `service_flag` varchar(10) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL COMMENT '服务器标识(预留字段)0：本地 1.OSS',
  `app_name` tinyint NULL DEFAULT NULL COMMENT '所属应用',
  `module_name` tinyint NULL DEFAULT NULL COMMENT '所属模块',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_app_name`(`app_name`) USING BTREE,
  INDEX `idx_service_flag`(`service_flag`) USING BTREE,
  INDEX `idx_extension_name`(`extension_name`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_bin ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_sys_fileinfo_record
-- ----------------------------

-- ----------------------------
-- Table structure for t_sys_menus
-- ----------------------------
DROP TABLE IF EXISTS `t_sys_menus`;
CREATE TABLE `t_sys_menus`  (
  `id` bigint NOT NULL,
  `created_time` datetime NULL DEFAULT NULL,
  `modified_time` datetime NULL DEFAULT NULL,
  `is_deleted` bit(1) NOT NULL DEFAULT b'0',
  `created_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL,
  `modified_user_id` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_bin NULL DEFAULT NULL,
  `parentid` bigint NOT NULL COMMENT '父id',
  `domain` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '菜单uri',
  `pagename` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '菜单名称',
  `level` tinyint NOT NULL COMMENT '目录级别 0为一级目录',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of t_sys_menus
-- ----------------------------
INSERT INTO `t_sys_menus` VALUES (10000, '2022-11-16 15:32:26', '2022-11-16 15:32:28', b'0', NULL, NULL, 0, '/', '基础资料', 0);
INSERT INTO `t_sys_menus` VALUES (10001, '2022-11-16 15:33:16', '2022-11-16 15:33:18', b'0', NULL, NULL, 10000, '/recordBook', '备案账册', 1);
INSERT INTO `t_sys_menus` VALUES (10002, '2022-11-16 15:33:54', '2022-11-16 15:33:56', b'0', NULL, NULL, 10000, '/recordMaterial', '备案料件', 1);
INSERT INTO `t_sys_menus` VALUES (10003, '2022-11-16 15:34:20', '2022-11-16 15:34:26', b'0', NULL, NULL, 10000, '/recordMaterialP', '备案成品', 1);
INSERT INTO `t_sys_menus` VALUES (10004, '2022-11-16 15:34:55', '2022-11-16 15:34:57', b'0', NULL, NULL, 10000, '/customsBom', '海关BOM', 1);
INSERT INTO `t_sys_menus` VALUES (10005, '2022-11-16 15:35:25', '2022-11-16 15:35:28', b'0', NULL, NULL, 10000, '/customsMaterialP', '海关成品分配', 1);
INSERT INTO `t_sys_menus` VALUES (10006, '2022-11-16 15:37:02', '2022-11-16 15:37:05', b'0', NULL, NULL, 10000, '/customsMaterial', '海关料件分配', 1);

SET FOREIGN_KEY_CHECKS = 1;
