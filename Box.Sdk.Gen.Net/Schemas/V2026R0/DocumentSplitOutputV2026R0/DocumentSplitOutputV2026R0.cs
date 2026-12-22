using Box.Sdk.Gen;
using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Box.Sdk.Gen.Internal;
using Box.Sdk.Gen.Schemas;

namespace Box.Sdk.Gen.Schemas {
    public class DocumentSplitOutputV2026R0 : ISerializable {
        [JsonInclude]
        [JsonPropertyName("_issplit_definitionSet")]
        protected bool _isSplitDefinitionSet { get; set; }

        protected IReadOnlyList<DocumentSplitPageRangeV2026R0>? _splitDefinition { get; set; }

        /// <summary>
        /// References to the files that were created by the split.
        /// </summary>
        [JsonPropertyName("generated_files")]
        public IReadOnlyList<FileReferenceV2026R0>? GeneratedFiles { get; init; }

        /// <summary>
        /// The page ranges that Box produced for a `smart` split created before
        /// smart splits reported `page_selection`. Each entry corresponds to one
        /// generated file with the inclusive page range `[start, end]`. Omitted for
        /// every other split, including newer `smart` splits, which report
        /// `page_selection` instead. A `smart` split may report neither field when
        /// Box could not produce a complete page selection for it.
        /// </summary>
        [JsonPropertyName("split_definition")]
        public IReadOnlyList<DocumentSplitPageRangeV2026R0>? SplitDefinition { get => _splitDefinition; init { _splitDefinition = value; _isSplitDefinitionSet = true; } }

        /// <summary>
        /// The page selection that Box produced for a `smart` split. Each item
        /// corresponds to one generated file and lists the page segments assembled
        /// into it, in the same shape as `split_input.page_selection`. Omitted or
        /// `null` for `manual` and `page_selection` splits, where the
        /// caller-supplied input is available in `split_input`. Also omitted for a
        /// `smart` split when Box could not produce a complete page selection.
        /// </summary>
        [JsonPropertyName("page_selection")]
        public IReadOnlyList<DocumentSplitPageSelectionItemV2026R0>? PageSelection { get; init; }

        public DocumentSplitOutputV2026R0() {
            
        }
        internal string? RawJson { get; set; } = default;

        void ISerializable.SetJson(string json) {
            RawJson = json;
        }

        string? ISerializable.GetJson() {
            return RawJson;
        }

        /// <summary>
        /// Returns raw json response returned from the API.
        /// </summary>
        public Dictionary<string, object?>? GetRawData() {
            return SimpleJsonSerializer.GetAllFields(this);
        }

    }
}