# Changelog

All notable changes to this project will be documented in this file. See [standard-version](https://github.com/conventional-changelog/standard-version) for commit guidelines.

## [10.23.0](https://github.com/box/box-windows-sdk-v2/compare/v10.22.0...v10.23.0) (2026-12-11)


### ⚠ BREAKING CHANGES

* Add `Access` to file, folder, and web link shared-link fields (box/box-openapi#634) (#1785)

### Bug Fixes

* Add `Access` to file, folder, and web link shared-link fields (box/box-openapi[#634](https://github.com/box/box-windows-sdk-v2/issues/634)) ([#1785](https://github.com/box/box-windows-sdk-v2/issues/1785)) ([47abcb7](https://github.com/box/box-windows-sdk-v2/commit/47abcb7dacfe4bb513305e6601c1af937c6c555c))

## [10.22.0](https://github.com/box/box-windows-sdk-v2/compare/v10.21.0...v10.22.0) (2026-12-03)


### ⚠ BREAKING CHANGES

* Rename search parameter to `deleter_user_ids` (box/box-openapi#631) (#1758)

### New Features and Enhancements

* add `AiSessions` API support (box/box-openapi[#630](https://github.com/box/box-windows-sdk-v2/issues/630)) ([#1754](https://github.com/box/box-windows-sdk-v2/issues/1754)) ([0fa9b5e](https://github.com/box/box-windows-sdk-v2/commit/0fa9b5ecbfeb274bd763e26a78448104e574c14a))


### Bug Fixes

* Rename search parameter to `deleter_user_ids` (box/box-openapi[#631](https://github.com/box/box-windows-sdk-v2/issues/631)) ([#1758](https://github.com/box/box-windows-sdk-v2/issues/1758)) ([4e94b97](https://github.com/box/box-windows-sdk-v2/commit/4e94b97cfde2c6a2ead35de24d3afbd86860a748))

## [10.21.0](https://github.com/box/box-windows-sdk-v2/compare/v10.20.0...v10.21.0) (2026-11-18)


### Bug Fixes

* Regenerate JWT assertions on token request retries (box/box-codegen[#1001](https://github.com/box/box-windows-sdk-v2/issues/1001)) ([29b17a4](https://github.com/box/box-windows-sdk-v2/commit/29b17a4b61425f0bd6c61b735e9a11f24afc14ae))


### New Features and Enhancements

* add `is_auto_roll_in_enabled` and `auto_roll_in_at` to invites API (box/box-openapi[#627](https://github.com/box/box-windows-sdk-v2/issues/627)) ([737401b](https://github.com/box/box-windows-sdk-v2/commit/737401bea812dfbc00f63234b8daaafd92c80091))

## [10.20.0](https://github.com/box/box-windows-sdk-v2/compare/v10.19.0...v10.20.0) (2026-11-10)


### New Features and Enhancements

* add `DocumentSplitManager` and document split APIs + OTP for shared links (box/box-openapi[#621](https://github.com/box/box-windows-sdk-v2/issues/621)) ([401ef4f](https://github.com/box/box-windows-sdk-v2/commit/401ef4f9f1a490a5e4d20139f04921d4bd2ff708))
* Add `metadata_template` support and `filter_fields` to legal holds (box/box-openapi[#625](https://github.com/box/box-windows-sdk-v2/issues/625)) ([26578fa](https://github.com/box/box-windows-sdk-v2/commit/26578fa720fa779d477e2a0aabafe0ba41678990))
* add `Shuttle` manager and `V2026R0` shuttle APIs and models (box/box-openapi[#622](https://github.com/box/box-windows-sdk-v2/issues/622)) ([7f4fd64](https://github.com/box/box-windows-sdk-v2/commit/7f4fd6411bbc79f9c2d5dcc08b7d5f8fcb66aa64))
* add `verification_method` union types for Signer in BoxSign schemas (box/box-openapi[#626](https://github.com/box/box-windows-sdk-v2/issues/626)) ([b5a216e](https://github.com/box/box-windows-sdk-v2/commit/b5a216ef75134f962ca3153567faccc6926a88cc))
* update chunked upload to support `sha512` and add `external_id` to DocGen (box/box-openapi[#620](https://github.com/box/box-windows-sdk-v2/issues/620)) ([0f2ba4d](https://github.com/box/box-windows-sdk-v2/commit/0f2ba4d63524e5f2a899326fc5ade292c0160cf5))

## [10.19.0](https://github.com/box/box-windows-sdk-v2/compare/v10.18.0...v10.19.0) (2026-10-01)

### ⚠ BREAKING CHANGES

* use `FileMini`/`FolderMini`/`WebLinkMini` in `CollaborationItem` (box/box-openapi[#619](https://github.com/box/box-openapi/pull/619)) ([0403b76](https://github.com/box/box-windows-sdk-v2/commit/0403b76e32e979e4f5a0d5328134b60797f45a57))

### Bug Fixes

* use `FileMini`/`FolderMini`/`WebLinkMini` in `CollaborationItem` (box/box-openapi[#619](https://github.com/box/box-openapi/pull/619)) ([0403b76](https://github.com/box/box-windows-sdk-v2/commit/0403b76e32e979e4f5a0d5328134b60797f45a57))

## [10.18.0](https://github.com/box/box-windows-sdk-v2/compare/v10.17.0...v10.18.0) (2026-09-23)


### New Features and Enhancements

* Support upload big file version convenience method (box/box-codegen[#988](https://github.com/box/box-windows-sdk-v2/issues/988)) ([20af5ff](https://github.com/box/box-windows-sdk-v2/commit/20af5ff9c1c66bd851a1d7e5ad2eee18e047acfd))

## [10.17.0](https://github.com/box/box-windows-sdk-v2/compare/v10.16.0...v10.17.0) (2026-09-09)


### New Features and Enhancements

* add Japanese ZIP code validation to sign request (box/box-openapi[#615](https://github.com/box/box-windows-sdk-v2/issues/615)) ([#1627](https://github.com/box/box-windows-sdk-v2/issues/1627)) ([ba8a130](https://github.com/box/box-windows-sdk-v2/commit/ba8a130f3900d75fa44f1d3bd594b4f9fc0e0b7e))
* Support chunk upload session plan API  (box/box-openapi[#616](https://github.com/box/box-windows-sdk-v2/issues/616)) ([#1630](https://github.com/box/box-windows-sdk-v2/issues/1630)) ([339b2c6](https://github.com/box/box-windows-sdk-v2/commit/339b2c6a57fcc2d04d957aed5bb6cd5217fe1fb8))

## [10.16.0](https://github.com/box/box-windows-sdk-v2/compare/v10.15.0...v10.16.0) (2026-08-05)


### New Features and Enhancements

* add `is_collaborated_content_available_when_owner_inactive` property (box/box-openapi[#613](https://github.com/box/box-windows-sdk-v2/issues/613)) ([#1605](https://github.com/box/box-windows-sdk-v2/issues/1605)) ([b22993d](https://github.com/box/box-windows-sdk-v2/commit/b22993dbd89f1b419c7125ee511da1bfdc5245b1))
* Added two missing event types (box/box-openapi[#611](https://github.com/box/box-windows-sdk-v2/issues/611)) ([#1599](https://github.com/box/box-windows-sdk-v2/issues/1599)) ([cdbc6c1](https://github.com/box/box-windows-sdk-v2/commit/cdbc6c112ec4fc99d9a1f417bdb8f303a3ce039b))
* Support query APIs (box/box-openapi[#610](https://github.com/box/box-windows-sdk-v2/issues/610))  ([#1597](https://github.com/box/box-windows-sdk-v2/issues/1597)) ([23ba173](https://github.com/box/box-windows-sdk-v2/commit/23ba173b2357b3b0453135287f1208043813dcc9))

## [10.15.0](https://github.com/box/box-windows-sdk-v2/compare/v10.14.0...v10.15.0) (2026-07-10)


### New Features and Enhancements

* Add new fields to Hubs (box/box-openapi[#606](https://github.com/box/box-windows-sdk-v2/issues/606)) ([#1571](https://github.com/box/box-windows-sdk-v2/issues/1571)) ([b54adb6](https://github.com/box/box-windows-sdk-v2/commit/b54adb62dcecee641fa3000b69ce0b546949157c))
* Setup common default timeout (box/box-codegen[#965](https://github.com/box/box-windows-sdk-v2/issues/965)) ([#1577](https://github.com/box/box-windows-sdk-v2/issues/1577)) ([b48284e](https://github.com/box/box-windows-sdk-v2/commit/b48284e95cbf6581891503125b45b8d6e2feb1e6))

## [10.14.0](https://github.com/box/box-windows-sdk-v2/compare/v10.13.0...v10.14.0) (2026-06-11)


### New Features and Enhancements

* Add Convert Note API (box/box-codegen[#955](https://github.com/box/box-windows-sdk-v2/issues/955)) ([#1536](https://github.com/box/box-windows-sdk-v2/issues/1536)) ([a7ca8d6](https://github.com/box/box-windows-sdk-v2/commit/a7ca8d6378abdd19935824badd734a88d7d7fced))
* Add new event types (box/box-openapi[#1703](https://github.com/box/box-windows-sdk-v2/issues/1703)) (box/box-openapi[#605](https://github.com/box/box-windows-sdk-v2/issues/605)) ([#1559](https://github.com/box/box-windows-sdk-v2/issues/1559)) ([7db6c4b](https://github.com/box/box-windows-sdk-v2/commit/7db6c4b3bb79a5ceb3bc53088f3edbf349f06079))
* Add new parameters to ai extract structured method (box/box-openapi[#604](https://github.com/box/box-windows-sdk-v2/issues/604)) ([#1558](https://github.com/box/box-windows-sdk-v2/issues/1558)) ([8c27b1d](https://github.com/box/box-windows-sdk-v2/commit/8c27b1db593e7fbf3af5041d8fb47cc912a0a76e))
* Expose `errorCode` in sign request schemas (box/box-openapi[#601](https://github.com/box/box-windows-sdk-v2/issues/601)) ([#1555](https://github.com/box/box-windows-sdk-v2/issues/1555)) ([beb3dc2](https://github.com/box/box-windows-sdk-v2/commit/beb3dc290a0f3f75748ba111b1790ecca5adef4c))

## [10.13.0](https://github.com/box/box-windows-sdk-v2/compare/v10.12.0...v10.13.0) (2026-05-20)


### New Features and Enhancements

* add failure related fields to `DocGenJob` (box/box-openapi[#598](https://github.com/box/box-windows-sdk-v2/issues/598)) ([#1523](https://github.com/box/box-windows-sdk-v2/issues/1523)) ([8e1ae71](https://github.com/box/box-windows-sdk-v2/commit/8e1ae71c79d9929b1b4543d32fc526094313fea7))
* Add new event types (box/box-openapi[#597](https://github.com/box/box-windows-sdk-v2/issues/597)) ([#1513](https://github.com/box/box-windows-sdk-v2/issues/1513)) ([64fd0ba](https://github.com/box/box-windows-sdk-v2/commit/64fd0ba56f9784bef307083f6d56ab56b5178094))
* Sanitize request and response body in `BoxAPIException` (box/box-codegen[#948](https://github.com/box/box-windows-sdk-v2/issues/948)) ([#1517](https://github.com/box/box-windows-sdk-v2/issues/1517)) ([7b6453c](https://github.com/box/box-windows-sdk-v2/commit/7b6453c14ddb71360e6f947757f117b73a6db97c))

## [10.12.0](https://github.com/box/box-windows-sdk-v2/compare/v10.11.0...v10.12.0) (2026-05-07)


### ⚠ BREAKING CHANGES

* Mark `id` field of `AIAgentReference` required (box/box-openapi[#1629](https://github.com/box/box-windows-sdk-v2/issues/1629)) (box/box-openapi[#595](https://github.com/box/box-windows-sdk-v2/issues/595)) ([#1499](https://github.com/box/box-windows-sdk-v2/issues/1499)) ([dcb59f8](https://github.com/box/box-windows-sdk-v2/commit/dcb59f8bebe8ef516fe04b0b3bb2f1f936500839))

### Bug Fixes

* Fix error handling for binary responses (box/box-codegen[#947](https://github.com/box/box-windows-sdk-v2/issues/947)) ([#1506](https://github.com/box/box-windows-sdk-v2/issues/1506)) ([b0db448](https://github.com/box/box-windows-sdk-v2/commit/b0db448e4b6e6b080cbff5a90f4de544cc609150))
* Fix metadata template schema (box/box-openapi[#596](https://github.com/box/box-windows-sdk-v2/issues/596)) ([#1500](https://github.com/box/box-windows-sdk-v2/issues/1500)) ([4145bfc](https://github.com/box/box-windows-sdk-v2/commit/4145bfcaa816b80f353518664dec14be383faeef))
* Mark `id` field of `AIAgentReference` required (box/box-openapi[#1629](https://github.com/box/box-windows-sdk-v2/issues/1629)) (box/box-openapi[#595](https://github.com/box/box-windows-sdk-v2/issues/595)) ([#1499](https://github.com/box/box-windows-sdk-v2/issues/1499)) ([dcb59f8](https://github.com/box/box-windows-sdk-v2/commit/dcb59f8bebe8ef516fe04b0b3bb2f1f936500839))

## [10.11.0](https://github.com/box/box-windows-sdk-v2/compare/v10.10.0...v10.11.0) (2026-04-30)


### New Features and Enhancements

* Automate Public API (box/box-openapi[#594](https://github.com/box/box-windows-sdk-v2/issues/594)) ([#1488](https://github.com/box/box-windows-sdk-v2/issues/1488)) ([ba6f6be](https://github.com/box/box-windows-sdk-v2/commit/ba6f6befe999820ac60d70514ecb827dbfaf26b2))

## [10.10.0](https://github.com/box/box-windows-sdk-v2/compare/v10.9.0...v10.10.0) (2026-04-22)


### New Features and Enhancements

* Add `max_extension_length` field to Retention Policies (box/box-codegen[#941](https://github.com/box/box-windows-sdk-v2/issues/941)) ([#1471](https://github.com/box/box-windows-sdk-v2/issues/1471)) ([7715a00](https://github.com/box/box-windows-sdk-v2/commit/7715a0047d54aa5062b4819f9a7addc59f049241))

## [10.9.0](https://github.com/box/box-windows-sdk-v2/compare/v10.8.0...v10.9.0) (2026-04-16)

### Bug Fixes

* Update `RetentionLength` field to accept both string and integer (box/box-codegen[#932](https://github.com/box/box-windows-sdk-v2/issues/932)) ([#1445](https://github.com/box/box-windows-sdk-v2/issues/1445)) ([ed3110e](https://github.com/box/box-windows-sdk-v2/commit/ed3110e0d40544c80a289c48ba7cd34910933e65))


### New Features and Enhancements

* Extensible enum in DotNet (box/box-codegen[#937](https://github.com/box/box-windows-sdk-v2/issues/937)) ([#1460](https://github.com/box/box-windows-sdk-v2/issues/1460)) ([ccb4dd9](https://github.com/box/box-windows-sdk-v2/commit/ccb4dd985a35a674d0e0deeda1f43524ffc7c166))

## [10.8.0](https://github.com/box/box-windows-sdk-v2/compare/v10.7.0...v10.8.0) (2026-04-01)


### ⚠ BREAKING CHANGES

* Correct search content type 'tags' to match API (box/box-openapi#591) (#1431)
* Align `LegalHoldPolicyAssignedItem` with API (box/box-openapi#1554) (box/box-openapi#590) (#1427)

### Bug Fixes

* Align `LegalHoldPolicyAssignedItem` with API (box/box-openapi[#1554](https://github.com/box/box-windows-sdk-v2/issues/1554)) (box/box-openapi[#590](https://github.com/box/box-windows-sdk-v2/issues/590)) ([#1427](https://github.com/box/box-windows-sdk-v2/issues/1427)) ([2079002](https://github.com/box/box-windows-sdk-v2/commit/207900280c25d40b500b4771e163b6fa10228cc7))
* Correct search content type 'tags' to match API (box/box-openapi[#591](https://github.com/box/box-windows-sdk-v2/issues/591)) ([#1431](https://github.com/box/box-windows-sdk-v2/issues/1431)) ([d6bd881](https://github.com/box/box-windows-sdk-v2/commit/d6bd881890f442c80d5fdda9c9ebe0bdda3a8c32))
* Fix Union members to default to null and Enum deserialization (box/box-codegen[#933](https://github.com/box/box-windows-sdk-v2/issues/933)) ([#1438](https://github.com/box/box-windows-sdk-v2/issues/1438)) ([7a5756a](https://github.com/box/box-windows-sdk-v2/commit/7a5756afaedf66009efe1f8d96eb844706a4f676))
* Handle empty API error bodies (box/box-codegen[#934](https://github.com/box/box-windows-sdk-v2/issues/934)) ([#1441](https://github.com/box/box-windows-sdk-v2/issues/1441)) ([183449e](https://github.com/box/box-windows-sdk-v2/commit/183449ea98e2ca073d8f98d41213452070eb1cc1))


### New Features and Enhancements

* Add `reference` to `AI` and `parent_id` to `HubsItems` (box/box-openapi[#588](https://github.com/box/box-windows-sdk-v2/issues/588)) ([#1418](https://github.com/box/box-windows-sdk-v2/issues/1418)) ([8527a35](https://github.com/box/box-windows-sdk-v2/commit/8527a35f5977c4f2721bf33923f3578e111d810a))
* Support Hub Document API (box/box-codegen[#930](https://github.com/box/box-windows-sdk-v2/issues/930)) ([#1433](https://github.com/box/box-windows-sdk-v2/issues/1433)) ([a57db33](https://github.com/box/box-windows-sdk-v2/commit/a57db33fd43ad6f04f33ec81fd74353e83e02714))

## [10.7.0](https://github.com/box/box-windows-sdk-v2/compare/v10.6.0...v10.7.0) (2026-03-18)


### New Features and Enhancements

* add `canPublicSharedLinkBeCreated` to `Hubs` (box/box-codegen[#928](https://github.com/box/box-windows-sdk-v2/issues/928)) ([#1414](https://github.com/box/box-windows-sdk-v2/issues/1414)) ([29ebe15](https://github.com/box/box-windows-sdk-v2/commit/29ebe15915bef4d5d90d7005f857436ea44ce7ac))

## [10.6.0](https://github.com/box/box-windows-sdk-v2/compare/v10.5.0...v10.6.0) (2026-02-18)


### Bug Fixes

* Correct enum value for legal hold policy changes (box/box-openapi[#581](https://github.com/box/box-windows-sdk-v2/issues/581)) ([#1378](https://github.com/box/box-windows-sdk-v2/issues/1378)) ([d756351](https://github.com/box/box-windows-sdk-v2/commit/d756351f13b49da69e4fbd66fe274af38c5d56a1))
* Fix casing for `PATCH` in `Network Client` (box/box-codegen[#913](https://github.com/box/box-windows-sdk-v2/issues/913)) ([#1366](https://github.com/box/box-windows-sdk-v2/issues/1366)) ([53333a0](https://github.com/box/box-windows-sdk-v2/commit/53333a0a53a89435e277332e609f4981a19b547e))


### New Features and Enhancements

* add confidence scores for structured extract (box/box-openapi[#582](https://github.com/box/box-windows-sdk-v2/issues/582)) ([#1380](https://github.com/box/box-windows-sdk-v2/issues/1380)) ([8c18af1](https://github.com/box/box-windows-sdk-v2/commit/8c18af18b5b26e84f256e93a8eeefd7080b9708c))
* Add configurable timeouts (box/box-codegen[#924](https://github.com/box/box-windows-sdk-v2/issues/924)) ([#1403](https://github.com/box/box-windows-sdk-v2/issues/1403)) ([fed7629](https://github.com/box/box-windows-sdk-v2/commit/fed7629d663c2ac868d79855d3ba0236d6df6f77))
* add signer language, cancel sign request reason (box/box-openapi[#584](https://github.com/box/box-windows-sdk-v2/issues/584)) ([#1396](https://github.com/box/box-windows-sdk-v2/issues/1396)) ([29a5332](https://github.com/box/box-windows-sdk-v2/commit/29a5332490a994d955f4aae2285e1d6520c7ddfc))
* Add watermarking permissions and sources information (box/box-openapi[#579](https://github.com/box/box-windows-sdk-v2/issues/579)) ([#1371](https://github.com/box/box-windows-sdk-v2/issues/1371)) ([16e2c6a](https://github.com/box/box-windows-sdk-v2/commit/16e2c6a80c9cb2570220a9814b3a86576e22dcc1))

## [10.5.0](https://github.com/box/box-windows-sdk-v2/compare/v10.4.0...v10.5.0) (2025-12-19)


### Bug Fixes

* add taxonomy to Metadata Field (read) definition (box/box-openapi[#572](https://github.com/box/box-windows-sdk-v2/issues/572)) ([#1344](https://github.com/box/box-windows-sdk-v2/issues/1344)) ([03aea9b](https://github.com/box/box-windows-sdk-v2/commit/03aea9b2aee4ff98d91d0ebdb477e8ebaa3ee22d))
* Fix convert to long in CSharp (box/box-codegen[#911](https://github.com/box/box-windows-sdk-v2/issues/911)) ([#1353](https://github.com/box/box-windows-sdk-v2/issues/1353)) ([aacee77](https://github.com/box/box-windows-sdk-v2/commit/aacee77366a76d18afbd1e7c19600ee4ddd21b54))


### New Features and Enhancements

* add Metadata Taxonomies api (box/box-openapi[#569](https://github.com/box/box-windows-sdk-v2/issues/569)) ([#1330](https://github.com/box/box-windows-sdk-v2/issues/1330)) ([e054a76](https://github.com/box/box-windows-sdk-v2/commit/e054a76609c710a92d998ee1b8622edf495b7bc0))
* text input validation for Box Sign (box/box-openapi[#568](https://github.com/box/box-windows-sdk-v2/issues/568)) ([#1324](https://github.com/box/box-windows-sdk-v2/issues/1324)) ([9710ac9](https://github.com/box/box-windows-sdk-v2/commit/9710ac93223a18959fa30b49c1fcdc4913645dbb))
* Treat `nullable` fields as Optional (box/box-codegen[#906](https://github.com/box/box-windows-sdk-v2/issues/906)) ([#1334](https://github.com/box/box-windows-sdk-v2/issues/1334)) ([0c53bda](https://github.com/box/box-windows-sdk-v2/commit/0c53bda54c30b9afd0b48f7e22a6b7c8a09a770c))

## [10.4.0](https://github.com/box/box-windows-sdk-v2/compare/v10.3.0...v10.4.0) (2025-12-12)


### Bug Fixes

* fix `RetryAfter` function when there's no Retry-After header (box/box-codegen[#903](https://github.com/box/box-windows-sdk-v2/issues/903)) ([#1320](https://github.com/box/box-windows-sdk-v2/issues/1320)) ([5030d1c](https://github.com/box/box-windows-sdk-v2/commit/5030d1c5747afd8f85a54fcccf5695ca5f3ea836))
* remove duplicate optional tag (box/box-codegen[#898](https://github.com/box/box-windows-sdk-v2/issues/898)) ([#1312](https://github.com/box/box-windows-sdk-v2/issues/1312)) ([17b2851](https://github.com/box/box-windows-sdk-v2/commit/17b285197cf276870ec2f3f881e4e03b28d915cc))


### New Features and Enhancements

* Remove `confidence_score` and `include_confidence_score` from AI extract (box/box-openapi[#567](https://github.com/box/box-windows-sdk-v2/issues/567)) ([#1315](https://github.com/box/box-windows-sdk-v2/issues/1315)) ([b4af239](https://github.com/box/box-windows-sdk-v2/commit/b4af2395e45a9a94083e689ff8c30c2c22bda669))

## [10.3.0](https://github.com/box/box-windows-sdk-v2/compare/v10.2.0...v10.3.0) (2025-12-08)


### Bug Fixes

* fix string extension in dotnet (box/box-codegen[#899](https://github.com/box/box-windows-sdk-v2/issues/899)) ([#1307](https://github.com/box/box-windows-sdk-v2/issues/1307)) ([8c46af4](https://github.com/box/box-windows-sdk-v2/commit/8c46af45398c2002b5de8475672923bac524e4d1))


### New Features and Enhancements

* Support long polling event for dotnet (box/box-codegen[#893](https://github.com/box/box-windows-sdk-v2/issues/893)) ([#1298](https://github.com/box/box-windows-sdk-v2/issues/1298)) ([e35cd67](https://github.com/box/box-windows-sdk-v2/commit/e35cd67fe29d9af969ac88dee30896303d4fdc79))
* Support new sign request metadata (box/box-openapi[#565](https://github.com/box/box-windows-sdk-v2/issues/565)) ([#1294](https://github.com/box/box-windows-sdk-v2/issues/1294)) ([da19f7c](https://github.com/box/box-windows-sdk-v2/commit/da19f7cdd4df6537acec50463330944e9d6d4632))

## [10.2.0](https://github.com/box/box-windows-sdk-v2/compare/v10.1.0...v10.2.0) (2025-11-19)


### New Features and Enhancements

* Support Archive API (box/box-codegen[#865](https://github.com/box/box-windows-sdk-v2/issues/865)) ([#1266](https://github.com/box/box-windows-sdk-v2/issues/1266)) ([bca0473](https://github.com/box/box-windows-sdk-v2/commit/bca0473d9ff02f286f3face267a30c2ab17d5b7b))
* Support GET enterprise configuration API (box/box-openapi[#559](https://github.com/box/box-windows-sdk-v2/issues/559)) ([#1198](https://github.com/box/box-windows-sdk-v2/issues/1198)) ([426aaed](https://github.com/box/box-windows-sdk-v2/commit/426aaed8418baf6cbd31dbe884aa91ce9bb7ef52))
* Include `pdb` files when packing .net root project (box/box-codegen[#859](https://github.com/box/box-windows-sdk-v2/issues/859)) ([#1169](https://github.com/box/box-windows-sdk-v2/issues/1169)) ([8b7e7c8](https://github.com/box/box-windows-sdk-v2/commit/8b7e7c89f9f533ee09a8c096afd141abbbc72080))
* Use generated `RetryStrategy` for retrying requests (box/box-codegen[#872](https://github.com/box/box-windows-sdk-v2/issues/872)) ([#1232](https://github.com/box/box-windows-sdk-v2/issues/1232)) ([5567fef](https://github.com/box/box-windows-sdk-v2/commit/5567feff459b91e7b018bda5def60ad45548599f))

## [10.1.0](https://github.com/box/box-windows-sdk-v2/compare/v10.0.0...v10.1.0) (2025-10-06)


### Bug Fixes

* Allow flexible key-value data in `AiExtractResponse.answer` and `Event.additionalDetails` (box/box-openapi[#556](https://github.com/box/box-windows-sdk-v2/issues/556)) ([#1147](https://github.com/box/box-windows-sdk-v2/issues/1147)) ([c41a444](https://github.com/box/box-windows-sdk-v2/commit/c41a4449a27be4484f986c3260950ae863c1285c))
* Make `role` parameter of update collaboration optional (box/box-openapi[#557](https://github.com/box/box-windows-sdk-v2/issues/557)) ([#1156](https://github.com/box/box-windows-sdk-v2/issues/1156)) ([8247918](https://github.com/box/box-windows-sdk-v2/commit/824791817bd4c65770f2ef65bb7b0eb3b48b892b))


### New Features and Enhancements

* Handle Dictionary with object values deserialization (box/box-codegen[#850](https://github.com/box/box-windows-sdk-v2/issues/850)) ([#1144](https://github.com/box/box-windows-sdk-v2/issues/1144)) ([611b474](https://github.com/box/box-windows-sdk-v2/commit/611b47424ff8773b9aabfb772a65f0ebca754e9e))

## [10.0.0](https://github.com/box/box-windows-sdk-v2/compare/v5.8.0...v10.0.0) (2025-09-17)

Introducing **`Box SDK v10`**, a major release designed to elevate your developer experience and streamline integration with Box Content Cloud. Currently available as a separate [`sdk-gen`](https://github.com/box/box-windows-sdk-v2/tree/sdk-gen) branch, `v10` will ultimately become the main branch.

### Breaking Changes

- This SDK version is auto-generated and introduces a new interface for all methods. Extensive documentation is available [here](https://github.com/box/box-windows-sdk-v2/tree/sdk-gen/docs).

### What's New in `v10`

- **Full API Support** — Complete coverage of the Box API ecosystem, giving you access to all the latest features and functionalities to build feature-rich applications.  

- **Rapid API Updates** — Our new auto-generation approach enables Box API additions within days, ensuring you can leverage the most up-to-date features without delay.  

- **Embedded Documentation** — All objects and parameters are documented directly in the SDK source code, keeping essential information in one place.  

- **Enhanced Convenience Methods** — New methods for authentication, chunk uploads, automatic retries, retry strategy, and more.

### Important Notes

This version includes the Box Next Generation SDK artifact, previously developed in parallel to core Box SDKs. To facilitate migration and provide access to the newest features, we'll soon release an additional major version combining both artifacts. Migration to `v10` includes breaking changes, please review the [migration guide](https://github.com/box/box-windows-sdk-v2/blob/sdk-gen/migration-guides/from-v5-to-v10.md) for details.  For more information, see the [SDK versioning strategy document](https://developer.box.com/guides/tooling/sdks/sdk-versioning). Follow developer changelog for future updates.

---

### What’s New Compared to [Dotnet SDK Gen](https://github.com/box/box-dotnet-sdk-gen) `v1.12.0`

#### ⚠ BREAKING CHANGES

* Change names of unions (box/box-openapi[#549](https://github.com/box/box-windows-sdk-v2/issues/549)) ([#1007](https://github.com/box/box-windows-sdk-v2/issues/1007)) ([fcef4ec](https://github.com/box/box-windows-sdk-v2/commit/fcef4ecab38435fb4a79e2db8fcf2c5ad931986b))
* Remove unused models from schemas (box/box-openapi[#547](https://github.com/box/box-windows-sdk-v2/issues/547)) ([#999](https://github.com/box/box-windows-sdk-v2/issues/999)) ([ffcb488](https://github.com/box/box-windows-sdk-v2/commit/ffcb4888e6ad52f10028f92c49b5d919cb1ac620))

#### Bug Fixes

* Fix `net462` debug build ([#1020](https://github.com/box/box-windows-sdk-v2/issues/1020)) ([04f8343](https://github.com/box/box-windows-sdk-v2/commit/04f8343c200e45ebe65bd29f03f55a44e76bcbde))
* Rename external user deletion method (box/box-codegen[#796](https://github.com/box/box-windows-sdk-v2/issues/796)) ([#1024](https://github.com/box/box-windows-sdk-v2/issues/1024)) ([13928c5](https://github.com/box/box-windows-sdk-v2/commit/13928c559bd3e97d060c48997b05ca384333d03d))


#### New Features and Enhancements

* Add External User Deletion API (box/box-openapi[#550](https://github.com/box/box-windows-sdk-v2/issues/550)) ([#1009](https://github.com/box/box-windows-sdk-v2/issues/1009)) ([2178bc8](https://github.com/box/box-windows-sdk-v2/commit/2178bc87c8b724598616e99f0a528c7b21ff12c6))
* Add missing webhook events (box/box-openapi[#554](https://github.com/box/box-windows-sdk-v2/issues/554)) ([#1068](https://github.com/box/box-windows-sdk-v2/issues/1068)) ([7fe3b99](https://github.com/box/box-windows-sdk-v2/commit/7fe3b99cae1cf5be9ad3ec7bec54c97f198fd8c7))
* Add Net Framework 462 support for `v10` (box/box-codegen[#773](https://github.com/box/box-windows-sdk-v2/issues/773)) ([#986](https://github.com/box/box-windows-sdk-v2/issues/986)) ([67366c7](https://github.com/box/box-windows-sdk-v2/commit/67366c7274faa5c758490d393605c76220aa6a79))
* Allow injecting custom decryption mechanism for `jwt` ([#974](https://github.com/box/box-windows-sdk-v2/issues/974)) ([b877355](https://github.com/box/box-windows-sdk-v2/commit/b877355493b60dc6f9c1a576927d6e0c62ec27f3))

For more details check [migration guide](https://github.com/box/box-windows-sdk-v2/blob/sdk-gen/migration-guides/from-dotnet-sdk-gen-v1-to-box-windows-sdk-v10.md) from `box-dotnet-sdk-gen` `v1` to `box-windows-sdk-v2` `v10`.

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
