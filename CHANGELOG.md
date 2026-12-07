# Changelog

All notable changes to this project will be documented in this file. See [standard-version](https://github.com/conventional-changelog/standard-version) for commit guidelines.

## [6.24.0](https://github.com/box/box-windows-sdk-v2/compare/v6.23.0...v6.24.0) (2026-12-07)

### ⚠ BREAKING CHANGES

* **boxsdkgen:** Include `access` in shared link fields and constructors ([box/box-openapi#634](https://github.com/box/box-openapi/pull/634)) ([#1786](https://github.com/box/box-windows-sdk-v2/pull/1786)) ([1df8e57](https://github.com/box/box-windows-sdk-v2/commit/1df8e57543c8d4081df012174a9953f821d04615))

### **Bug Fixes:**

* Stop forcing TLS 1.2 so TLS 1.3 can be negotiated ([#1787](https://github.com/box/box-windows-sdk-v2/issues/1787)) ([67bc5b8](https://github.com/box/box-windows-sdk-v2/commit/67bc5b8481f6f7c86f88e7248ab156ee195d8788))

## [6.23.0](https://github.com/box/box-windows-sdk-v2/compare/v6.22.0...v6.23.0) (2026-12-02)

### ⚠ BREAKING CHANGES
* **boxsdkgen:** Rename search parameter to `deleter_user_ids` (box/box-openapi[#631](https://github.com/box/box-windows-sdk-v2/issues/631)) ([#1760](https://github.com/box/box-windows-sdk-v2/issues/1760)) ([4068959](https://github.com/box/box-windows-sdk-v2/commit/4068959670e08096a36d1efe7fb581e64de59a40))


### **New Features and Enhancements:**

* **boxsdkgen:** add AI sessions API support to the .NET SDK (box/box-openapi[#630](https://github.com/box/box-windows-sdk-v2/issues/630)) ([#1755](https://github.com/box/box-windows-sdk-v2/issues/1755)) ([1ff5921](https://github.com/box/box-windows-sdk-v2/commit/1ff5921d9a07df32b09d32cd3a79a51627e75daf))


### **Bug Fixes:**

* **boxsdkgen:** Rename search parameter to `deleter_user_ids` (box/box-openapi[#631](https://github.com/box/box-windows-sdk-v2/issues/631)) ([#1760](https://github.com/box/box-windows-sdk-v2/issues/1760)) ([4068959](https://github.com/box/box-windows-sdk-v2/commit/4068959670e08096a36d1efe7fb581e64de59a40))

## [6.22.0](https://github.com/box/box-windows-sdk-v2/compare/v6.21.0...v6.22.0) (2026-11-18)


### **New Features and Enhancements:**

* **boxsdkgen:** add `is_auto_roll_in_enabled` and `auto_roll_in_at` to invites API (box/box-openapi[#627](https://github.com/box/box-windows-sdk-v2/issues/627)) ([16cce73](https://github.com/box/box-windows-sdk-v2/commit/16cce737dc580bb7ca554d4e2bde80a90e8c18c1))


### **Bug Fixes:**

* **boxsdkgen:** Regenerate JWT assertions on token request retries (box/box-codegen[#1001](https://github.com/box/box-windows-sdk-v2/issues/1001)) ([037fd50](https://github.com/box/box-windows-sdk-v2/commit/037fd50573af8cd9a21b7dd10627620f0a8b0ccd))

## [6.21.0](https://github.com/box/box-windows-sdk-v2/compare/v6.20.2...v6.21.0) (2026-11-10)


### **New Features and Enhancements:**

* **boxsdkgen:** add `DocumentSplit` manager and one-time passcode fields for shared links (box/box-openapi[#621](https://github.com/box/box-windows-sdk-v2/issues/621)) ([660db37](https://github.com/box/box-windows-sdk-v2/commit/660db3727e99769f600f7f02727b69e8adc4d8f6))
* **boxsdkgen:** add `metadata_template` assign type and `filter_fields` to legal hold assignments (box/box-openapi[#625](https://github.com/box/box-windows-sdk-v2/issues/625)) ([1171a34](https://github.com/box/box-windows-sdk-v2/commit/1171a34767fc39ecfda1bcbd3491625b81404e71))
* **boxsdkgen:** add `ShuttleManager` and generate shuttle API models/docs (box/box-openapi[#622](https://github.com/box/box-windows-sdk-v2/issues/622)) ([00c2f8e](https://github.com/box/box-windows-sdk-v2/commit/00c2f8e034c87aaed762030fcf7895514ed0ca8f))
* **boxsdkgen:** add `verification_method` union types for Signer in BoxSign schemas (box/box-openapi[#626](https://github.com/box/box-windows-sdk-v2/issues/626)) ([75fb623](https://github.com/box/box-windows-sdk-v2/commit/75fb62385cb26f5a2465351015c37efa5925ce16))

### [6.20.2](https://github.com/box/box-windows-sdk-v2/compare/v6.20.1...v6.20.2) (2026-10-27)

### **New Features and Enhancements:**

* **boxsdkgen:** support `sha512` for chunked upload parts and add `external_id` (box/box-openapi[#620](https://github.com/box/box-windows-sdk-v2/issues/620)) ([6e20d76](https://github.com/box/box-windows-sdk-v2/commit/6e20d76190b6591ccdd0698beee6aa123b79b092))

## [6.19.0](https://github.com/box/box-windows-sdk-v2/compare/v6.18.0...v6.19.0) (2026-10-01)

### ⚠ BREAKING CHANGES

* **boxsdkgen:** use `FileMini`/`FolderMini`/`WebLinkMini` in `CollaborationItem` (box/box-openapi[#619](https://github.com/box/box-openapi/pull/619)) ([e4f7d0a](https://github.com/box/box-windows-sdk-v2/commit/e4f7d0a76414a0315ec840263c935277273b2c9b))

### **Bug Fixes:**

* **boxsdkgen:** use `FileMini`/`FolderMini`/`WebLinkMini` in `CollaborationItem` (box/box-openapi[#619](https://github.com/box/box-openapi/pull/619)) ([e4f7d0a](https://github.com/box/box-windows-sdk-v2/commit/e4f7d0a76414a0315ec840263c935277273b2c9b))

## [6.18.0](https://github.com/box/box-windows-sdk-v2/compare/v6.17.0...v6.18.0) (2026-09-23)


### **New Features and Enhancements:**

* **boxsdkgen:** Support upload big file version convenience method (box/box-codegen[#988](https://github.com/box/box-windows-sdk-v2/issues/988)) ([9b2c587](https://github.com/box/box-windows-sdk-v2/commit/9b2c587ecf9f369459e5645fe9e7cc14f1d7c246))

## [6.17.0](https://github.com/box/box-windows-sdk-v2/compare/v6.16.0...v6.17.0) (2026-09-09)


### **New Features and Enhancements:**

* **boxsdkgen:** add Japanese ZIP code validation to sign request (box/box-openapi[#615](https://github.com/box/box-windows-sdk-v2/issues/615)) ([#1626](https://github.com/box/box-windows-sdk-v2/issues/1626)) ([0615145](https://github.com/box/box-windows-sdk-v2/commit/0615145a335e3c9667a145495f929e3ced8ff1dc))
* **boxsdkgen:** Support chunk upload session plan API (box/box-openapi[#616](https://github.com/box/box-windows-sdk-v2/issues/616)) ([#1628](https://github.com/box/box-windows-sdk-v2/issues/1628)) ([b4aea5e](https://github.com/box/box-windows-sdk-v2/commit/b4aea5e8d579718d066b85210282b946e19e202d))

## [6.16.0](https://github.com/box/box-windows-sdk-v2/compare/v6.15.0...v6.16.0) (2026-08-05)


### **New Features and Enhancements:**

* **boxsdkgen:** add `is_collaborated_content_available_when_owner_inactive` property (box/box-openapi[#613](https://github.com/box/box-windows-sdk-v2/issues/613)) ([#1604](https://github.com/box/box-windows-sdk-v2/issues/1604)) ([1415ec9](https://github.com/box/box-windows-sdk-v2/commit/1415ec941a73b04ac822982f1533dfe0f1003860))
* **boxsdkgen:** Added two missing event types (box/box-openapi[#611](https://github.com/box/box-windows-sdk-v2/issues/611)) ([#1598](https://github.com/box/box-windows-sdk-v2/issues/1598)) ([5d177f0](https://github.com/box/box-windows-sdk-v2/commit/5d177f09d57ddbe22cf56e6a7ed2bb3b2750d307))
* **boxsdkgen:** Support query APIs (box/box-openapi[#610](https://github.com/box/box-windows-sdk-v2/issues/610))  ([#1596](https://github.com/box/box-windows-sdk-v2/issues/1596)) ([5232dfd](https://github.com/box/box-windows-sdk-v2/commit/5232dfd0436045034595f1205e27e36fc21b5908))

## [6.15.0](https://github.com/box/box-windows-sdk-v2/compare/v6.14.0...v6.15.0) (2026-07-09)


### **New Features and Enhancements:**

* **boxsdkgen:** Add new fields to Hubs (box/box-openapi[#606](https://github.com/box/box-windows-sdk-v2/issues/606)) ([#1570](https://github.com/box/box-windows-sdk-v2/issues/1570)) ([6d22a92](https://github.com/box/box-windows-sdk-v2/commit/6d22a921fd6245c27b97c8f614732ed9f5e5cda8))
* **boxsdkgen:** Setup common default timeout (box/box-codegen[#965](https://github.com/box/box-windows-sdk-v2/issues/965)) ([#1576](https://github.com/box/box-windows-sdk-v2/issues/1576)) ([fe5cfd9](https://github.com/box/box-windows-sdk-v2/commit/fe5cfd95ae155ddffbffdc72433a030f60c581f9))

## [6.14.0](https://github.com/box/box-windows-sdk-v2/compare/v6.13.0...v6.14.0) (2026-06-11)


### **New Features and Enhancements:**

* **boxsdkgen:** Add new event types (box/box-openapi[#1703](https://github.com/box/box-windows-sdk-v2/issues/1703)) (box/box-openapi[#605](https://github.com/box/box-windows-sdk-v2/issues/605)) ([#1552](https://github.com/box/box-windows-sdk-v2/issues/1552)) ([ffcf62b](https://github.com/box/box-windows-sdk-v2/commit/ffcf62b42302d014d1b5f0e799cfcb75cda44a76))
* **boxsdkgen:** Add new parameters to ai extract structured method (box/box-openapi[#604](https://github.com/box/box-windows-sdk-v2/issues/604)) ([#1551](https://github.com/box/box-windows-sdk-v2/issues/1551)) ([02d0970](https://github.com/box/box-windows-sdk-v2/commit/02d0970f8ff9b3531b2a314f1d3076ef0c5be52f))
* **boxsdkgen:** Expose  `errorCode` in sign request schemas (box/box-openapi[#601](https://github.com/box/box-windows-sdk-v2/issues/601)) ([#1550](https://github.com/box/box-windows-sdk-v2/issues/1550)) ([e986f27](https://github.com/box/box-windows-sdk-v2/commit/e986f27122f5d8544dac48f2e0247d4994d1d772))

## [6.13.0](https://github.com/box/box-windows-sdk-v2/compare/v6.12.0...v6.13.0) (2026-05-27)


### **New Features and Enhancements:**

* **boxsdkgen:** Add Convert Note API (box/box-codegen[#955](https://github.com/box/box-windows-sdk-v2/issues/955)) ([#1535](https://github.com/box/box-windows-sdk-v2/issues/1535)) ([0b4c196](https://github.com/box/box-windows-sdk-v2/commit/0b4c19655b2371affd17e65d7837aa3427460524))

## [6.12.0](https://github.com/box/box-windows-sdk-v2/compare/v6.11.0...v6.12.0) (2026-05-20)


### **New Features and Enhancements:**

* **boxsdkgen:** add failure related fields to `DocGenJob` (box/box-openapi[#598](https://github.com/box/box-windows-sdk-v2/issues/598)) ([#1524](https://github.com/box/box-windows-sdk-v2/issues/1524)) ([3549be8](https://github.com/box/box-windows-sdk-v2/commit/3549be8e324124710683ba3c33981222ba5821ef))
* **boxsdkgen:** Add new event types (box/box-openapi[#597](https://github.com/box/box-windows-sdk-v2/issues/597)) ([#1511](https://github.com/box/box-windows-sdk-v2/issues/1511)) ([da5a3fb](https://github.com/box/box-windows-sdk-v2/commit/da5a3fb1a5417cdc6c03ac3022112adf3eacfb08))
* **boxsdkgen:** Sanitize request and response body in `BoxAPIException` (box/box-codegen[#948](https://github.com/box/box-windows-sdk-v2/issues/948)) ([#1518](https://github.com/box/box-windows-sdk-v2/issues/1518)) ([b9a270e](https://github.com/box/box-windows-sdk-v2/commit/b9a270e9493c00998f991ecf070ec63489b8dd7c))

## [6.11.0](https://github.com/box/box-windows-sdk-v2/compare/v6.10.0...v6.11.0) (2026-05-07)


### ⚠ BREAKING CHANGES

* **boxsdkgen:** Mark `id` field of `AIAgentReference` required (box/box-openapi[#1629](https://github.com/box/box-windows-sdk-v2/issues/1629)) (box/box-openapi[#595](https://github.com/box/box-windows-sdk-v2/issues/595)) ([#1498](https://github.com/box/box-windows-sdk-v2/issues/1498)) ([0feb396](https://github.com/box/box-windows-sdk-v2/commit/0feb3963d02f245c18d4558c91637e0fa4236795))

### **Bug Fixes:**

* **boxsdkgen:** Fix error handling for binary responses (box/box-codegen[#947](https://github.com/box/box-windows-sdk-v2/issues/947)) ([#1507](https://github.com/box/box-windows-sdk-v2/issues/1507)) ([7ea8328](https://github.com/box/box-windows-sdk-v2/commit/7ea832817377f0e673958a766a19c403ceb23a06))
* **boxsdkgen:** Fix metadata template schema (box/box-openapi[#596](https://github.com/box/box-windows-sdk-v2/issues/596)) ([#1501](https://github.com/box/box-windows-sdk-v2/issues/1501)) ([db01cba](https://github.com/box/box-windows-sdk-v2/commit/db01cbafe98a49f7852b9976d60d0dca2e46c193))
* **boxsdkgen:** Mark `id` field of `AIAgentReference` required (box/box-openapi[#1629](https://github.com/box/box-windows-sdk-v2/issues/1629)) (box/box-openapi[#595](https://github.com/box/box-windows-sdk-v2/issues/595)) ([#1498](https://github.com/box/box-windows-sdk-v2/issues/1498)) ([0feb396](https://github.com/box/box-windows-sdk-v2/commit/0feb3963d02f245c18d4558c91637e0fa4236795))

## [6.10.0](https://github.com/box/box-windows-sdk-v2/compare/v6.9.0...v6.10.0) (2026-04-30)


### **New Features and Enhancements:**

* **boxsdkgen:** Automate Public API (box/box-openapi[#594](https://github.com/box/box-windows-sdk-v2/issues/594)) ([#1485](https://github.com/box/box-windows-sdk-v2/issues/1485)) ([e342583](https://github.com/box/box-windows-sdk-v2/commit/e342583ade62a076ca192216745cbaa453da31a5))

## [6.9.0](https://github.com/box/box-windows-sdk-v2/compare/v6.8.0...v6.9.0) (2026-04-22)


### **New Features and Enhancements:**

* **boxsdkgen:** Add `max_extension_length` field to Retention Policies (box/box-codegen[#941](https://github.com/box/box-windows-sdk-v2/issues/941)) ([#1472](https://github.com/box/box-windows-sdk-v2/issues/1472)) ([bf0e681](https://github.com/box/box-windows-sdk-v2/commit/bf0e6819d32e4bb08d512c27cccc733dc620144c))

## [6.8.0](https://github.com/box/box-windows-sdk-v2/compare/v6.7.0...v6.8.0) (2026-04-16)


### **New Features and Enhancements:**

* **boxsdkgen:** Update `RetentionLength` field to accept both string and integer (box/box-codegen#932) (#1444)

### **Bug Fixes:**

* **boxsdkgen:** Update `RetentionLength` field to accept both string and integer (box/box-codegen[#932](https://github.com/box/box-windows-sdk-v2/issues/932)) ([#1444](https://github.com/box/box-windows-sdk-v2/issues/1444)) ([86ecc7f](https://github.com/box/box-windows-sdk-v2/commit/86ecc7f0bbd4d87a3aff34fde8757ce4e9a079dd))


### **New Features and Enhancements:**

* **boxsdkgen:** Extensible enum in DotNet (box/box-codegen[#937](https://github.com/box/box-windows-sdk-v2/issues/937)) ([#1459](https://github.com/box/box-windows-sdk-v2/issues/1459)) ([23fc4c8](https://github.com/box/box-windows-sdk-v2/commit/23fc4c8f6f2c2c804517484e2c68584ca85649b5))

## [6.7.0](https://github.com/box/box-windows-sdk-v2/compare/v6.6.0...v6.7.0) (2026-04-01)


### ⚠ BREAKING CHANGES

* **boxsdkgen:** Correct search content type 'tags' to match API (box/box-openapi#591) (#1432)

### **New Features and Enhancements:**

* **boxsdkgen:** Add `reference` to `AI` and `parent_id` to `HubsItems` (box/box-openapi[#588](https://github.com/box/box-windows-sdk-v2/issues/588)) ([#1417](https://github.com/box/box-windows-sdk-v2/issues/1417)) ([a9ad210](https://github.com/box/box-windows-sdk-v2/commit/a9ad2107d31a36af4b0e91f9079295f1dc8e9d2a))
* **boxsdkgen:** Support Hub Document API (box/box-codegen[#930](https://github.com/box/box-windows-sdk-v2/issues/930)) ([#1434](https://github.com/box/box-windows-sdk-v2/issues/1434)) ([3893c0c](https://github.com/box/box-windows-sdk-v2/commit/3893c0c976aed671712e88eab7b66c38c722f129))


### **Bug Fixes:**

* **boxsdkgen:** Correct search content type 'tags' to match API (box/box-openapi[#591](https://github.com/box/box-windows-sdk-v2/issues/591)) ([#1432](https://github.com/box/box-windows-sdk-v2/issues/1432)) ([189afe9](https://github.com/box/box-windows-sdk-v2/commit/189afe958b3f13b68db0167b37ee5eb60eaf8cef))
* **boxsdkgen:** Fix Union members to default to null and Enum deserialization (box/box-codegen[#933](https://github.com/box/box-windows-sdk-v2/issues/933)) ([#1437](https://github.com/box/box-windows-sdk-v2/issues/1437)) ([8d32a69](https://github.com/box/box-windows-sdk-v2/commit/8d32a6929ebc32ddaf39cb945c297a6d0a23dedf))
* **boxsdkgen:** Handle empty API error bodies (box/box-codegen[#934](https://github.com/box/box-windows-sdk-v2/issues/934)) ([#1440](https://github.com/box/box-windows-sdk-v2/issues/1440)) ([63f1d8c](https://github.com/box/box-windows-sdk-v2/commit/63f1d8ca3ccbf74d39fb2d5215e8399688248458))

## [6.6.0](https://github.com/box/box-windows-sdk-v2/compare/v6.5.0...v6.6.0) (2026-03-18)


### **New Features and Enhancements:**

* **boxsdkgen:** add `canPublicSharedLinkBeCreated` to `Hubs` (box/box-codegen[#928](https://github.com/box/box-windows-sdk-v2/issues/928)) ([#1413](https://github.com/box/box-windows-sdk-v2/issues/1413)) ([94d0409](https://github.com/box/box-windows-sdk-v2/commit/94d0409beff1538e29ef5c1f0772187df713207d))

## [6.5.0](https://github.com/box/box-windows-sdk-v2/compare/v6.4.0...v6.5.0) (2026-02-18)


### **Bug Fixes:**

* **boxsdkgen:** Correct enum value for legal hold policy changes (box/box-openapi[#581](https://github.com/box/box-windows-sdk-v2/issues/581)) ([#1377](https://github.com/box/box-windows-sdk-v2/issues/1377)) ([dbd17a9](https://github.com/box/box-windows-sdk-v2/commit/dbd17a92e3670f58357e70ec19cbfa22f089f412))
* **boxsdkgen:** Fix casing for `PATCH` in `Network Client` (box/box-codegen[#913](https://github.com/box/box-windows-sdk-v2/issues/913)) ([#1365](https://github.com/box/box-windows-sdk-v2/issues/1365)) ([c90bfaf](https://github.com/box/box-windows-sdk-v2/commit/c90bfafba4ac5d6b3a018d5c8291609e30ec2530))


### **New Features and Enhancements:**

* **boxsdkgen:** add confidence scores for structured extract (box/box-openapi[#582](https://github.com/box/box-windows-sdk-v2/issues/582)) ([#1379](https://github.com/box/box-windows-sdk-v2/issues/1379)) ([769f39f](https://github.com/box/box-windows-sdk-v2/commit/769f39f3b1504fbd48804fdb16bf7faf26893450))
* **boxsdkgen:** Add configurable timeouts (box/box-codegen[#924](https://github.com/box/box-windows-sdk-v2/issues/924)) ([#1404](https://github.com/box/box-windows-sdk-v2/issues/1404)) ([5824149](https://github.com/box/box-windows-sdk-v2/commit/5824149d9ea5c2c5ea81550f5ad01971aca04087))
* **boxsdkgen:** add signer language, cancel sign request reason (box/box-openapi[#584](https://github.com/box/box-windows-sdk-v2/issues/584)) ([#1395](https://github.com/box/box-windows-sdk-v2/issues/1395)) ([ab436df](https://github.com/box/box-windows-sdk-v2/commit/ab436dfeb06a158d105bd488b488174cc50df07b))
* **boxsdkgen:** Add watermarking permissions and sources information (box/box-openapi[#579](https://github.com/box/box-windows-sdk-v2/issues/579)) ([#1369](https://github.com/box/box-windows-sdk-v2/issues/1369)) ([04bc507](https://github.com/box/box-windows-sdk-v2/commit/04bc507abfab95a04a01152b7684fc63d27d3e27))

## [6.4.0](https://github.com/box/box-windows-sdk-v2/compare/v6.3.0...v6.4.0) (2025-12-19)


### **New Features and Enhancements:**

* **boxsdkgen:** add Metadata Taxonomies api (box/box-openapi[#569](https://github.com/box/box-windows-sdk-v2/issues/569)) ([#1329](https://github.com/box/box-windows-sdk-v2/issues/1329)) ([5908cf2](https://github.com/box/box-windows-sdk-v2/commit/5908cf22ffeb8c14bb727d44fd58b57a3f7d6ea0))
* **boxsdkgen:** text input validation for Box Sign (box/box-openapi[#568](https://github.com/box/box-windows-sdk-v2/issues/568)) ([#1323](https://github.com/box/box-windows-sdk-v2/issues/1323)) ([d094726](https://github.com/box/box-windows-sdk-v2/commit/d094726711e982b889d6caa4378736cb3dde673a))
* **boxsdkgen:** Treat `nullable` fields as Optional (box/box-codegen[#906](https://github.com/box/box-windows-sdk-v2/issues/906)) ([#1333](https://github.com/box/box-windows-sdk-v2/issues/1333)) ([1b61619](https://github.com/box/box-windows-sdk-v2/commit/1b61619142c0896856791a12cae709d5d0d138f6))


### **Bug Fixes:**

* **boxsdkgen:** add taxonomy to Metadata Field (read) definition (box/box-openapi[#572](https://github.com/box/box-windows-sdk-v2/issues/572)) ([#1343](https://github.com/box/box-windows-sdk-v2/issues/1343)) ([8152df7](https://github.com/box/box-windows-sdk-v2/commit/8152df75926b0ee5bad504b0707adb31f099ef9b))
* **boxsdkgen:** Fix convert to long in CSharp (box/box-codegen[#911](https://github.com/box/box-windows-sdk-v2/issues/911)) ([#1354](https://github.com/box/box-windows-sdk-v2/issues/1354)) ([25433e5](https://github.com/box/box-windows-sdk-v2/commit/25433e5a1044cc36ebdb604b4ead55d0db5d1158))

## [6.3.0](https://github.com/box/box-windows-sdk-v2/compare/v6.2.0...v6.3.0) (2025-12-12)


### **New Features and Enhancements:**

* **boxsdkgen:** Remove `confidence_score` and `include_confidence_score` from AI extract (box/box-openapi[#567](https://github.com/box/box-windows-sdk-v2/issues/567)) ([#1314](https://github.com/box/box-windows-sdk-v2/issues/1314)) ([1733727](https://github.com/box/box-windows-sdk-v2/commit/1733727b25c9e7b5a8995daa0e5aa5c63860e77f))


### **Bug Fixes:**

* **boxsdkgen:** fix `RetryAfter` function when there's no Retry-After header (box/box-codegen[#903](https://github.com/box/box-windows-sdk-v2/issues/903)) ([#1319](https://github.com/box/box-windows-sdk-v2/issues/1319)) ([1647641](https://github.com/box/box-windows-sdk-v2/commit/164764159a2f041253ebf0b665286a06526fb3b2))
* **boxsdkgen:** remove duplicate optional tag (box/box-codegen[#898](https://github.com/box/box-windows-sdk-v2/issues/898)) ([#1313](https://github.com/box/box-windows-sdk-v2/issues/1313)) ([5c3cca9](https://github.com/box/box-windows-sdk-v2/commit/5c3cca937949a52502848d92080aa3d69f891208))

## [6.2.0](https://github.com/box/box-windows-sdk-v2/compare/v6.1.0...v6.2.0) (2025-12-08)


### **New Features and Enhancements:**

* **boxsdkgen:** Support long polling event for dotnet (box/box-codegen[#893](https://github.com/box/box-windows-sdk-v2/issues/893)) ([#1297](https://github.com/box/box-windows-sdk-v2/issues/1297)) ([d064e76](https://github.com/box/box-windows-sdk-v2/commit/d064e76e5d047a4f28cad5c4aa597365e46aba26))
* **boxsdkgen:** Support new sign request metadata (box/box-openapi[#565](https://github.com/box/box-windows-sdk-v2/issues/565)) ([#1293](https://github.com/box/box-windows-sdk-v2/issues/1293)) ([3efe490](https://github.com/box/box-windows-sdk-v2/commit/3efe4903bfe94984db2b29f8ec80eb7c32cb1038))


### **Bug Fixes:**

* **boxsdkgen:** fix string extension in dotnet (box/box-codegen[#899](https://github.com/box/box-windows-sdk-v2/issues/899)) ([#1306](https://github.com/box/box-windows-sdk-v2/issues/1306)) ([b97f971](https://github.com/box/box-windows-sdk-v2/commit/b97f971dc50ffcabc3376c73ca83290ff70f0899))

## [6.1.0](https://github.com/box/box-windows-sdk-v2/compare/v6.0.0...v6.1.0) (2025-11-19)


### **New Features and Enhancements:**

* **boxsdkgen:** Support Archive API (box/box-codegen[#865](https://github.com/box/box-windows-sdk-v2/issues/865)) ([#1270](https://github.com/box/box-windows-sdk-v2/issues/1270)) ([307a5d4](https://github.com/box/box-windows-sdk-v2/commit/307a5d43f8ba2b93ce35b3607026b4232cc92042))
* **boxsdkgen:** Support GET enterprise configuration API (box/box-openapi[#559](https://github.com/box/box-windows-sdk-v2/issues/559)) ([#1212](https://github.com/box/box-windows-sdk-v2/issues/1212)) ([0d97d4d](https://github.com/box/box-windows-sdk-v2/commit/0d97d4d858c4bba8b3df0d01234691294a7c8998))
* **boxsdkgen:** Use generated `RetryStrategy` for retrying requests (box/box-codegen[#872](https://github.com/box/box-windows-sdk-v2/issues/872)) ([#1227](https://github.com/box/box-windows-sdk-v2/issues/1227)) ([5b42a3e](https://github.com/box/box-windows-sdk-v2/commit/5b42a3e666751f1a1e529b875eafa8e7b0fbe930))

## [6.0.0](https://github.com/box/box-windows-sdk-v2/compare/v5.8.0...v6.0.0) (2025-10-23)

Introducing a new major version of Box Windows SDK V2 `v6` that includes two namespaces — the manually maintained namespace and the generated namespace. The coexisting namespaces provide easier access to the latest Box API features and support gradual migration to the standalone generated namespace.

### Breaking Changes

- With `v6` of Box Windows SDK V2, support for .NET 6 has been dropped. We follow the official [.NET Release Lifecycle](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core). Since November 12, 2024, .NET 6 is no longer officially supported. While it may still be possible to compile and use this SDK under .NET 6, we do not provide support for issues encountered on that version.

For more information about migrating to v6 visit [v5 to v6 migration guide](https://github.com/box/box-windows-sdk-v2/blob/combined-sdk/migration-guides/from-v5-to-v6.md)

### What's New in `v6`

With this SDK version, alongside the existing `Box.V2` namespace, we’re introducing a new `Box.Sdk.Gen` namespace, which gives you access to:

- **Full API Support** — Complete coverage of the Box API ecosystem, giving you access to all the latest features and functionalities to build feature-rich applications.  

- **Rapid API Updates** — Our new auto-generation approach enables Box API additions within days, ensuring you can leverage the most up-to-date features without delay.  

- **Embedded Documentation** — All objects and parameters are documented directly in the SDK source code, keeping essential information in one place.  

- **Enhanced Convenience Methods** — New methods for authentication, chunk uploads, automatic retries, retry strategy, and more.

### Important Notes

This version allows you to gradually migrate your codebase to the `Box.Sdk.Gen` namespace. The key differences between the namespaces are documented in the [namespace migration guide](https://github.com/box/box-windows-sdk-v2/blob/combined-sdk/migration-guides/from-box-v2-to-box-sdk-gen-namespace.md).

Ultimately, we recommend to migrate to `v10` which includes only the generated namespace `Box.Sdk.Gen`. To migrate from `v6` to `v10` follow this [migration guide](https://github.com/box/box-windows-sdk-v2/blob/combined-sdk/migration-guides/from-v6-to-v10.md). 

For more information, see the [SDK versioning strategy document](https://developer.box.com/guides/tooling/sdks/sdk-versioning/). Follow developer changelog for future updates.

## [5.8.0](https://github.com/box/box-windows-sdk-v2/compare/v5.7.1...v5.8.0) (2024-07-22)


### **New Features and Enhancements:**

* add support for AI ([#965](https://github.com/box/box-windows-sdk-v2/issues/965)) ([a9e130a](https://github.com/box/box-windows-sdk-v2/commit/a9e130a99cf9862f9b50178a6188b2820f9f2c32))

### **Bug Fixes:**

* Bump `System.IdentityModel.Tokens.Jwt` dependency version to `v6.35.0` ([#962](https://github.com/box/box-windows-sdk-v2/issues/962)) ([6e47237](https://github.com/box/box-windows-sdk-v2/commit/6e472378e2fccea2db67bf5ef0eb017a31491703)), closes [#960](https://github.com/box/box-windows-sdk-v2/issues/960) [#961](https://github.com/box/box-windows-sdk-v2/issues/961)
* remove `Microsoft.AspNetCore.StaticFiles` and `System.Web` dependencies ([#964](https://github.com/box/box-windows-sdk-v2/issues/964)) ([2c8eedc](https://github.com/box/box-windows-sdk-v2/commit/2c8eedc91c473aca52249aad443345471ca7eafc))


### [5.7.1](https://github.com/box/box-windows-sdk-v2/compare/v5.7.0...v5.7.1) (2024-06-28)


### **Bug Fixes:**

* Add missing enum values to `BoxSortBy` ([#953](https://github.com/box/box-windows-sdk-v2/issues/953)) ([1f89bb0](https://github.com/box/box-windows-sdk-v2/commit/1f89bb047442dcdc9045aeff1c3d6aadf61e2856)), closes [#952](https://github.com/box/box-windows-sdk-v2/issues/952)
* Add missing fields of `EventSource` ([#956](https://github.com/box/box-windows-sdk-v2/issues/956)) ([138eda5](https://github.com/box/box-windows-sdk-v2/commit/138eda516ad59f08968d88b04e9bb06df3c397f2))
* do not recreate Random each time ([#945](https://github.com/box/box-windows-sdk-v2/issues/945)) ([d03b1ce](https://github.com/box/box-windows-sdk-v2/commit/d03b1ce65d4077e2895acfce3bc286ea501669aa)), closes [#944](https://github.com/box/box-windows-sdk-v2/issues/944) [#944](https://github.com/box/box-windows-sdk-v2/issues/944) [#944](https://github.com/box/box-windows-sdk-v2/issues/944) [#944](https://github.com/box/box-windows-sdk-v2/issues/944)

## [5.7.0](https://github.com/box/box-windows-sdk-v2/compare/v5.6.1...v5.7.0) (2024-02-27)


### **New Features and Enhancements:**

* add marker-based pagination version of `GetFolderItems` ([#936](https://github.com/box/box-windows-sdk-v2/issues/936)) ([f877a8f](https://github.com/box/box-windows-sdk-v2/commit/f877a8f9105d65a3e3ca459fcbf4a1bb653ff0f3))
* Support sign request signer group ID ([#938](https://github.com/box/box-windows-sdk-v2/issues/938)) ([096a098](https://github.com/box/box-windows-sdk-v2/commit/096a09805b189c591289e77ae5f8a8e6f1b466f1))

### **Bug Fixes:**

* Remove delete classification ([#932](https://github.com/box/box-windows-sdk-v2/issues/932)) ([fb59489](https://github.com/box/box-windows-sdk-v2/commit/fb594897850ad9daacf75cab702f3765cc7168c0))


### [5.6.1](https://github.com/box/box-windows-sdk-v2/compare/v5.6.0...v5.6.1) (2023-11-29)


### **Bug Fixes:**

* support object value in `BoxConflictErrorContextInfo` ([#930](https://github.com/box/box-windows-sdk-v2/issues/930)) ([496f758](https://github.com/box/box-windows-sdk-v2/commit/496f758c3436b1834188078027b7305ca6a98fce))

## [5.6.0](https://github.com/box/box-windows-sdk-v2/compare/v5.5.0...v5.6.0) (2023-09-25)


### **New Features and Enhancements:**

* Support `iframeable_embed_url` for sign request ([#925](https://github.com/box/box-windows-sdk-v2/issues/925)) ([e9de994](https://github.com/box/box-windows-sdk-v2/commit/e9de994cea97afcc1c3bc52ddf1cc023b9ee731c))

## [5.5.0](https://github.com/box/box-windows-sdk-v2/compare/v5.4.0...v5.5.0) (2023-09-20)


### **New Features and Enhancements:**

* Add shared link header support in file and folder managers ([#923](https://github.com/box/box-windows-sdk-v2/issues/923)) ([ffbfc72](https://github.com/box/box-windows-sdk-v2/commit/ffbfc72289c70cdd91ea500326944a40b89993e3))

## [5.4.0](https://github.com/box/box-windows-sdk-v2/compare/v5.3.0...v5.4.0) (2023-09-07)


### **New Features and Enhancements:**

* Support Sign Templates and new Sign Request statuses ([#920](https://github.com/box/box-windows-sdk-v2/issues/920)) ([78580fb](https://github.com/box/box-windows-sdk-v2/commit/78580fbd3de553273970376b96bc28c7c5614a97))

## [5.3.0](https://github.com/box/box-windows-sdk-v2/compare/v5.2.2...v5.3.0) (2023-09-04)


### **New Features and Enhancements:**

* add `attachment` content type to `SignRequestSigner` ([#913](https://github.com/box/box-windows-sdk-v2/issues/913)) ([ad612ff](https://github.com/box/box-windows-sdk-v2/commit/ad612ffc7821a9ecbc180e3dbeefe16d3e397820))

### **Bug Fixes:**

* replace deprecated `BouncyCastle` library ([#909](https://github.com/box/box-windows-sdk-v2/issues/909)) ([f00f2af](https://github.com/box/box-windows-sdk-v2/commit/f00f2af9c5277b42e6a62060c1b0229ecff0203e))


### [5.2.2](https://github.com/box/box-windows-sdk-v2/compare/v5.2.1...v5.2.2) (2023-05-23)


### **Bug Fixes:**

* catch exception when .net core version cannot be determined ([#906](https://github.com/box/box-windows-sdk-v2/issues/906)) ([e3be209](https://github.com/box/box-windows-sdk-v2/commit/e3be209b20a5c323f547d7634663883613959180))

### [5.2.1](https://github.com/box/box-windows-sdk-v2/compare/v5.2.0...v5.2.1) (2023-04-18)


### **Bug Fixes:**

* Catch all exceptions when getting User Agent header ([#901](https://github.com/box/box-windows-sdk-v2/issues/901)) ([75d8874](https://github.com/box/box-windows-sdk-v2/commit/75d887470698a5f312610cebd58be58aee7eaa9b))

## [5.2.0](https://github.com/box/box-windows-sdk-v2/compare/v5.1.0...v5.2.0) (2023-03-14)


### **New Features and Enhancements:**

* add `Id` to `MetadataTemplateField` ([#890](https://github.com/box/box-windows-sdk-v2/issues/890)) ([b7fe214](https://github.com/box/box-windows-sdk-v2/commit/b7fe2149e1a0ade8573b497b7bb36e9f3c4f4a82))
* add `start_date_field` and `description` to retention policies ([#888](https://github.com/box/box-windows-sdk-v2/issues/888)) ([100b722](https://github.com/box/box-windows-sdk-v2/commit/100b722ce4909395c00b527677564f37a61ec2cb))
* add configurable `JWTAudience` claim ([#897](https://github.com/box/box-windows-sdk-v2/issues/897)) ([50219fd](https://github.com/box/box-windows-sdk-v2/commit/50219fdfd553d6335b6f0b4341719b09680c4ba0))
* add shared link support to `GetFolderItemsAsync` ([#892](https://github.com/box/box-windows-sdk-v2/issues/892)) ([0eba85c](https://github.com/box/box-windows-sdk-v2/commit/0eba85c693763472c51fe81cbc43222305e9eefb))

### **Bug Fixes:**

* Use fixed value of `aud` field in `JWT` claim ([#896](https://github.com/box/box-windows-sdk-v2/issues/896)) ([8c9982d](https://github.com/box/box-windows-sdk-v2/commit/8c9982d160ec4806c796ee2621b1811232ea59c1))


## [5.1.0](https://github.com/box/box-windows-sdk-v2/compare/v5.0.0...v5.1.0) (2023-01-17)


### **New Features and Enhancements:**

* `BoxCCGAuth` add User and Admin clients factory methods without initial token ([#883](https://github.com/box/box-windows-sdk-v2/issues/883)) ([c1337fc](https://github.com/box/box-windows-sdk-v2/commit/c1337fc9d765bf7d4bc1757ea832bec92a602f76))

## [5.0.0](https://github.com/box/box-windows-sdk-v2/compare/v4.6.0...v5.0.0) (2023-01-12)


### ⚠ BREAKING CHANGES

* upgrade .net framework to 4.6.2 (#881)
* remove deprecated methods (#881)
* remove `use_index` references (#881)
* return proper object from `GetFileVersionsUnderRetentionForAssignmentAsync`(#881)

### **New Features and Enhancements:**

* upgrade .net framework to 4.6.2 ([#881](https://github.com/box/box-windows-sdk-v2/issues/881)) ([f1989aa](https://github.com/box/box-windows-sdk-v2/commit/f1989aa94cd085ad4bec04b4ebedb04f40455569)), closes [#863](https://github.com/box/box-windows-sdk-v2/issues/863) 
* remove deprecated methods ([#881](https://github.com/box/box-windows-sdk-v2/issues/881)) ([f1989aa](https://github.com/box/box-windows-sdk-v2/commit/f1989aa94cd085ad4bec04b4ebedb04f40455569)), closes [#874](https://github.com/box/box-windows-sdk-v2/issues/874)
* remove `use_index` references ([#881](https://github.com/box/box-windows-sdk-v2/issues/881)) ([f1989aa](https://github.com/box/box-windows-sdk-v2/commit/f1989aa94cd085ad4bec04b4ebedb04f40455569)), closes [#870](https://github.com/box/box-windows-sdk-v2/issues/870)

### **Bug Fixes:**

* Added pagination option to `IBoxFilesManager#ViewVersionsAsync` ([#869](https://github.com/box/box-windows-sdk-v2/issues/869)) ([2324495](https://github.com/box/box-windows-sdk-v2/commit/232449531440227a0c8b3489ceda813fe4f4a73f)), closes [#866](https://github.com/box/box-windows-sdk-v2/issues/866)
* return proper object from `GetFileVersionsUnderRetentionForAssignmentAsync` ([#881](https://github.com/box/box-windows-sdk-v2/issues/881)) ([f1989aa](https://github.com/box/box-windows-sdk-v2/commit/f1989aa94cd085ad4bec04b4ebedb04f40455569)), closes [#875](https://github.com/box/box-windows-sdk-v2/issues/875)

## [4.6.0](https://github.com/box/box-windows-sdk-v2/compare/v4.5.0...v4.6.0) (2022-10-18)


### **New Features and Enhancements:**

* Add `redirect_url` and `declined_redirect_url` to Sign Request ([#853](https://github.com/box/box-windows-sdk-v2/issues/853)) ([5ef2f18](https://github.com/box/box-windows-sdk-v2/commit/5ef2f18985d8c3b8e7c0cdba5709785bfb1d5f34))
* Add support for modifiable retention policies & enable deleting retention policy assignment ([#856](https://github.com/box/box-windows-sdk-v2/issues/856)) ([564904f](https://github.com/box/box-windows-sdk-v2/commit/564904fa2ce0b1881a2f07b80cc3bb3e648310d0))

## [4.5.0](https://github.com/box/box-windows-sdk-v2/compare/v4.4.0...v4.5.0) (2022-08-24)


### **New Features and Enhancements:**

* Add `content-type` field to sign request ([#850](https://github.com/box/box-windows-sdk-v2/issues/850)) ([054d3e1](https://github.com/box/box-windows-sdk-v2/commit/054d3e1a5f44b6a4a0292e8f9444266b2de0fff0))
* expose `effective_access` in `BoxSharedLink` [#843](https://github.com/box/box-windows-sdk-v2/issues/843) ([d84ddd4](https://github.com/box/box-windows-sdk-v2/commit/d84ddd48aac489ecdd1d9dc740a7672cb064b0ca))


### **Bug Fixes:**

* fix null reference exception when it's not possible to get `runtime` version from the assembly ([#851](https://github.com/box/box-windows-sdk-v2/issues/851)) ([77046fb](https://github.com/box/box-windows-sdk-v2/commit/77046fb0c1ce80b6e7e2dc30058ed275e46e990c))
* replace infinite retries with exponential backoff strategy in file representations ([#835](https://github.com/box/box-windows-sdk-v2/issues/835)) ([f2a5713](https://github.com/box/box-windows-sdk-v2/commit/f2a57136078de8b1fc59ec2c4a9e98c062d9d19b))

## [4.4.0](https://github.com/box/box-windows-sdk-v2/compare/v4.3.1...v4.4.0) (2022-06-14)


### **New Features and Enhancements:**

* add `can_edit` field to `SharedLink` ([#831](https://github.com/box/box-windows-sdk-v2/issues/831)) ([e0d4197](https://github.com/box/box-windows-sdk-v2/commit/e0d4197070db0dbd947f4a51a6bbb1e01c0b0cdf))
* add `version_number` to `BoxFileVersion` ([#820](https://github.com/box/box-windows-sdk-v2/issues/820)) ([f174358](https://github.com/box/box-windows-sdk-v2/commit/f174358973caefc9262df480208341fd8233dc7f))
* add upload and delete support for Avatar API ([#829](https://github.com/box/box-windows-sdk-v2/issues/829)) ([4dcb84a](https://github.com/box/box-windows-sdk-v2/commit/4dcb84ade78d6bd0bc621ff2ed7f5f886486858a))

### **Bug Fixes:**

* Fix initialization of `BoxAPIException` object ([#828](https://github.com/box/box-windows-sdk-v2/issues/828)) ([a298f01](https://github.com/box/box-windows-sdk-v2/commit/a298f01187f84200825ec6ed4748fe8bbd717d11))
* properly dispose response on exception ([#819](https://github.com/box/box-windows-sdk-v2/issues/819)) ([8415bd3](https://github.com/box/box-windows-sdk-v2/commit/8415bd3dbe42910b99f99535247a26f8d8e645c1))


### [4.3.1](https://github.com/box/box-windows-sdk-v2/compare/v4.3.0...v4.3.1) (2022-04-19)


### **Bug Fixes:**

* simplify base `urls` usage ([#815](https://github.com/box/box-windows-sdk-v2/issues/815)) ([f8e7344](https://github.com/box/box-windows-sdk-v2/commit/f8e73447afa5c0a893c3c4ace922fc360a376f66))

## [4.3.0](https://github.com/box/box-windows-sdk-v2/compare/v4.2.0...v4.3.0) (2022-04-01)


### **New Features and Enhancements:**

* add `SourceLink` support for Core project ([#795](https://github.com/box/box-windows-sdk-v2/issues/795)) ([a9cbede](https://github.com/box/box-windows-sdk-v2/commit/a9cbedece2ffb4f832be880bebf35b715c9cb28b))


### **Bug Fixes:**

* add missing enum to string parsing in several places ([#813](https://github.com/box/box-windows-sdk-v2/issues/813)) ([e370282](https://github.com/box/box-windows-sdk-v2/commit/e3702826216132dfe1fb061af95a8d9700f114d4))
* properly cast response when uploading a new file version using session ([#810](https://github.com/box/box-windows-sdk-v2/issues/810)) ([73d877f](https://github.com/box/box-windows-sdk-v2/commit/73d877ff679b5999ea50cdfa68f14b0e2169ea65))

## [4.2.0](https://github.com/box/box-windows-sdk-v2/compare/v4.1.0...v4.2.0) (2022-02-10)


### **Bug Fixes:**

* correctly pass null when rolling out user from the enterprise ([#792](https://github.com/box/box-windows-sdk-v2/issues/792)) ([c85c573](https://github.com/box/box-windows-sdk-v2/commit/c85c5735865b7dd97ffa1428a8f57d2edff6811b))
* Creating BoxAuthenticationFailedException no longer throws an exception ([#790](https://github.com/box/box-windows-sdk-v2/issues/790)) ([55a706e](https://github.com/box/box-windows-sdk-v2/commit/55a706e4091271aa55208a260b2f4f96e1527698))
* Null Argument Exception in AutoPaginate ([#666](https://github.com/box/box-windows-sdk-v2/issues/666)) ([c61f08c](https://github.com/box/box-windows-sdk-v2/commit/c61f08cc02d5c95ff71ef700e97393a0dc3dc890))


### **New Features and Enhancements:**

* add admin_logs_streaming support ([#797](https://github.com/box/box-windows-sdk-v2/issues/797)) ([a775e1e](https://github.com/box/box-windows-sdk-v2/commit/a775e1e5c7696a1e5f82b5dc7edbed8eb09f640d))
* add Client Credentials Grant auth support ([#799](https://github.com/box/box-windows-sdk-v2/issues/799)) ([b8a64ca](https://github.com/box/box-windows-sdk-v2/commit/b8a64ca3887298feccef5185f6bfec4c3771b5a9))
* add disposition_at field to the File object ([#793](https://github.com/box/box-windows-sdk-v2/issues/793)) ([2766a91](https://github.com/box/box-windows-sdk-v2/commit/2766a914fad1eb40371cd4430b3450360088b331))
* add possibility to set auth token uri in BoxConfig ([#794](https://github.com/box/box-windows-sdk-v2/issues/794)) ([ae8cd8b](https://github.com/box/box-windows-sdk-v2/commit/ae8cd8b91dd91b8a786e53ff5b3501d2700686a4))
* deprecate index_name in ExecuteMetadataQuery ([#800](https://github.com/box/box-windows-sdk-v2/issues/800)) ([6a6a0e4](https://github.com/box/box-windows-sdk-v2/commit/6a6a0e4a0e41ec70ec33acacba00bee6c7ee881f))

## [4.1.0](https://github.com/box/box-windows-sdk-v2/compare/v4.0.0...v4.1.0) (2021-12-14)


### **Bug Fixes:**

* add missing configureAwait(false) when awaiting to prevent deadlocks ([#775](https://github.com/box/box-windows-sdk-v2/issues/775)) ([b16267e](https://github.com/box/box-windows-sdk-v2/commit/b16267e8f3dca5396e87be660e30a1e9405d8139))


### **New Features and Enhancements:**

* add configurable Timeout for BoxClient ([#779](https://github.com/box/box-windows-sdk-v2/issues/779)) ([ac842ed](https://github.com/box/box-windows-sdk-v2/commit/ac842ed4ba1a2dfe499706524441bc6ae3b3c192))
* add file request api ([#777](https://github.com/box/box-windows-sdk-v2/issues/777)) ([1098f75](https://github.com/box/box-windows-sdk-v2/commit/1098f75983e2d784521f13b8d53df0e55d03203b))
* add vanity_name to SharedLink ([#782](https://github.com/box/box-windows-sdk-v2/issues/782)) ([00a1e26](https://github.com/box/box-windows-sdk-v2/commit/00a1e265569d76c2c9593aa259202d7febef629c))

## [4.0.0](https://github.com/box/box-windows-sdk-v2/compare/v3.26.0...v4.0.0) (2021-11-02)


### **Breaking changes:**

* Extract interfaces for BoxClient and Managers to improve testability ([#603](https://github.com/box/box-windows-sdk-v2/pull/603))
* Add BoxConfigBuilder and make BoxConfig immutable ([#737](https://github.com/box/box-windows-sdk-v2/pull/737))
* Expose tasks from async methods ([#742](https://github.com/box/box-windows-sdk-v2/pull/742))
* Use DateTimeOffset instead of DateTime ([#749](https://github.com/box/box-windows-sdk-v2/pull/749))
* Rework returned exceptions ([#753](https://github.com/box/box-windows-sdk-v2/pull/753))
* Upgrade .NET Standard to 2.0 ([#755](https://github.com/box/box-windows-sdk-v2/pull/755))

### **New Features and Enhancements:**

* Add ability to get files under retention for assignment and file versions under retention for assignment ([#734](https://github.com/box/box-windows-sdk-v2/pull/734))
* Add `is_collaboration_restricted_to_enterprise` flag support for `Folder` update ([#732](https://github.com/box/box-windows-sdk-v2/pull/732))
* Replace insensitive language ([#738](https://github.com/box/box-windows-sdk-v2/pull/738))
* Add new, easier to use method for create terms of service user status ([#740](https://github.com/box/box-windows-sdk-v2/pull/740))
* Allow sort and direction parameter to be passed in when getting trashed items ([#754](https://github.com/box/box-windows-sdk-v2/pull/754))
* Add support for Task completion_rule field ([#758](https://github.com/box/box-windows-sdk-v2/pull/758))
* Add BoxSign API support ([#765](https://github.com/box/box-windows-sdk-v2/pull/765))

### **Bug Fixes:**
* Fix `Cannot access a closed Stream.Request` exception during upload ([#739](https://github.com/box/box-windows-sdk-v2/pull/739)) ([#757](https://github.com/box/box-windows-sdk-v2/pull/757))

## 3.26.0 [2021-04-01]

**New Features and Enhancements:**

- Add filter fields to get file version retentions ([#717](https://github.com/box/box-windows-sdk-v2/pull/717))
- Add support for search param to get shared link items ([#721](https://github.com/box/box-windows-sdk-v2/pull/721))
- Add folder lock functionality ([#725](https://github.com/box/box-windows-sdk-v2/pull/725))

## 3.25.0 [2020-10-19]

**New Features and Enhancements:**

- Add support for filtering when getting Groups (#703)
- Add zip functionality (#700)
- Deprecate one of the overloaded `ExecuteMetadataQueryAsync()` methods (#699)
- Add support for `copyInstanceOnItemCopy` field for metadata templates  (#698) 

**Bug Fixes:**

- Fix bug with JWT Authentication automatic retry (#697)

## 3.24.0 [2020-07-21]
- Add path parameter sanitization
- Add support for the classification field for Files and Folders
- Fix bug with notification email field deserializing for `BoxUser` 
- Add `fields` parameter for metadata query
- Add ability to set a request timeout for `FoldersManager.UpdateInformationAsync()` and `UsersManager.MoverUserFolderAsync()`

## 3.23.0 [2020-05-12]
- Add ability to get and set a notification email address for a user
- Fix deadlock issue for JWT authentication in UI elements
- Add support for the uploader display name field for Files and File Versions

## 3.22.0 [2020-02-25]
- Fixed Authentication Request Retries
- Added the ability to query Box items based on their metadata. The method to do so is `MetadataManager.ExecuteMetadataQueryAsync()`.
- Added `TrashedAt` field to `BoxItem` objects (file, folder, weblink).
- Added marker based pagination for get users methods
- Updated retry logic to retry on 503 status codes returned by the API
- Provide better details for debugging, if the HttpClient used to make API requests times out

## 3.21.0 [2019-12-05]
- Added `fields` parameter to `UsersManager.GetUserInformationAsync()`
- Added `ExternalAppUserId` property to `BoxUser` model
- Added the ability to set the `TrackingCodes` property when updating or creating a user (thanks @Cpcrook!)

## 3.20.0 [2019-09-19]
- Added missing fields for File Version object.

## 3.19.0 [2019-08-29]
- Added `FILE_VERSION_RESTORE` constant to Admin Event.
- Added action_by field to Enterprise Event.
- Audited missing fields on BoxFile and BoxFolder objects.
- Better error handling and messaging for errors pertaining to OAuth2 error responses.

## 3.18.0 [2019-06-20]

- Added `sort` and `direction` parameters to `FoldersManager.GetFolderItemsAsync()` to enable
  sorting the folder items returned
- Added a new `SearchManager.QueryAsync()` method with correct types for file size filter parameters
- Deprecated the `SearchManager.SearchAsync()` method, which is superseded by `SearchManager.QueryAsync()`
- Added support for setting the `IsExternalCollabRestricted` parameter when creating and updating Users
- Added a `WebProxy` property to `BoxConfig` instances, which can be used to manually set the network proxy
  used by the SDK

## 3.17.0 [2019-05-09]

- Fixed the encoding of dates in the query parameters for Events and Search endpoints
- Deprecated `FilesManager.DownloadStreamAsync()` and introduced a replacement method with correct parameter types for byte offsets: `FilesManager.DownloadAsync()`

## 3.16.0 [2019-04-29]

- Added `sort` and `direction` parameters to `client.SearchManager.SearchAsync()` to  control sort order
- Added `extension` parameter to `client.FilesManager.GetThumbnailAsync()` to control which thumbnail format is returned (thanks @guilmori!)
- Fixed a bug where query string parameters were not correctly encoded
- Added `SetFileMetadataAsync()` and `SetFolderMetadataAsync()` methods to `client.MetadataManager` to set metadata
  keys and values, overwriting existing values for the provided keys.
- Automatically retry most API calls when the API responds with a transient error status code

## 3.15.0 [2019-03-28]

- Added support for passing custom IBoxService to BoxJWTAuth constructor.

## 3.14.1 [2019-03-07]

- Removed unnecessary package.config from sample files.

## 3.14.0 [2019-02-28]

- Added trace ID to API response exception message.
- Fix deserialization of translated task assignment status.

## 3.13.1 [2019-02-21]

- Fixed an issue where some objects related to Events did not have their `.Id` property correctly deserialized from JSON

## 3.13.0 [2019-02-14]

- Added the `.InviteEmail` property to `BoxCollaboration` objects, which displays the email address for the invited
  user in a pending collaboration
- Added `.Timezone`, `.IsExternalCollabRestricted`, `.Tags`, and `.Hostname` properties to `BoxUser` objects

## 3.12.0 [2019-02-07]

- Added `client.FilesManager.GetCollaborationsCollectionAsync()` and deprecated
  `client.FilesManager.GetCollaborationsAsync()` to enable paging through the entire
  collection of collaborations on a file
- Added `client.WebLinksManager.CopyAsync()`, `client.WebLinksManager.CreateSharedLinkAsync()`,
  and `client.WebLinksManager.DeleteSharedLinkAsync()`
- Added `client.UsersManager.GetUserAvatarAsync()` for retrieving a user's avatar image

## 3.11.0 [2019-01-17]

- Added support for reading and writing more Group fields
- Fixed an issue where the `UnsharedAt` field of a shared link could not be set to `null`
- Fixed renaming a file on new version upload
- Added the ability to set the content modification timestamp on file version upload
- Fixed issues around reading the source of an event when the source item is a web link

## 3.10.0 [2018-12-14]

- Added support for Metadata Cascade Policies

## 3.9.3 [2018-09-04]

- Strong named the assembly.

## 3.9.2 [2018-06-14]

- Added support for [setting flag](https://github.com/box/box-windows-sdk-v2/blob/main/Box.V2/Models/Request/BoxFolderRequest.cs#L39) allowing non owners of a folder to invite collaborators.

## 3.9.1 [2018-06-07]

- Fixed bug where Xamarin applications would run out of connections

## 3.9.0 [2018-05-10]

- Added support for Storage Policies

## 3.8.0 [2018-04-30]

- Fixed an issue where users could not create `BoxClient` on Xamarin
- Added `File` property to `BoxLock` objects in events
- Added `MetadataManager.DeleteMetadataTemplate(string scope, string template)` for deleting a Metadata template 
- Made API URLs modifiable in `BoxConfig`
- Improved API response error objects/messages

## 3.7.0 [2018-04-10]

- Added support for assigning a Retention Policy to a metadata template
- Added `CONTENT_ACCESS` event type to enum

## 3.6.0 [2018-03-27]

- Fixed an issue where a "Security protocol not supported" exception could be thrown on MacOS
- Added `client.FilesManager.GetRepresentationContentAsync()` for fetching a stream over representation contents
- Fixed parsing of some `Source` objects on `BoxEvent` objects

## 3.5.2 [2018-03-21]

- Switched to exponential backoff when the SDK receives a rate limit or server error response. 
- Force support for TLSv1.1 or higher when available to improve the security of connections to the Box API.
- Perform modified retry on JWT auth for when the local clock and the Box Server clock are not aligned as well as if the JWT ID has already been consumed.
- Made `name` parameter optional on `RestoreTrashedAsync()`.

## 3.4.2 [2018-01-31]

- Deprecated `uploadFileVersionUsingSessionAsync()`(which returned just a Box File Version) in favor of `uploadNewVersionUsingSessionAsync()`(which returns the entire Box File object containing the Box File Version).
- Added support for OAuth2 access token creation type to the AdminEventTypesEnum 
- Added `ExpiresAt` param to `BoxCollaborationRequest`. 

## 3.4.1 [2018-01-09]

- Added support for [Collaboration Whitelist](https://github.com/box/box-windows-sdk-v2/blob/main/Box.V2/Managers/BoxCollaborationWhitelistManager.cs) endpoint
- Added [Event Types Enum](https://github.com/box/box-windows-sdk-v2/blob/main/Box.V2/Config/Constants.cs#L287)
- Fixed deserialization issue with BoxRepresentationStatus (#429)

## 3.3.0 [2017-11-22]

- Added support for [Terms of Service](https://github.com/box/box-windows-sdk-v2/blob/main/Box.V2/Managers/BoxTermsOfServiceManager.cs) endpoint
- Added support for [Metadata Template ID](https://github.com/box/box-windows-sdk-v2/blob/main/Box.V2/Managers/BoxMetadataManager.cs#L175) endpoint
- Added missing fields for Folder Model (#414) 

## 3.2.0 [2017-10-04]

- Added support for [Representations](https://github.com/box/box-windows-sdk-v2/blob/main/Box.V2/Managers/BoxFilesManager.cs#L1216) endpoint
- Added support for [Chunked Upload New File Version](https://github.com/box/box-windows-sdk-v2/blob/main/Box.V2/Managers/BoxFilesManager.cs#L423)
- Fixed BoxEventsManager DateTime formatter (#400)

## 3.1.0 [2017-08-18]

- Added Unified Metadata Support (#379)

## 3.0.0 [2017-07-28]

- Major version bump to 3, targeting net45
- Upgrading the whole sln to vs2017
- Added support for [Recents](https://github.com/box/box-windows-sdk-v2/blob/main/Box.V2/Managers/BoxRecentItemsManager.cs#L1) endpoint
- New operation on [Metadata](https://github.com/box/box-windows-sdk-v2/blob/main/Box.V2/Managers/BoxMetadataManager.cs#L1) endpoint
- Progress on [Chunked Upload New File](https://github.com/box/box-windows-sdk-v2/blob/main/Box.V2/Managers/BoxFilesManager.cs#L463)
- Minor bug fixes
