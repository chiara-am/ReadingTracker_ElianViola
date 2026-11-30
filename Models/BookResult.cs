using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ReadingTracker_ElianViola.Models;

//one book returned by the open library search
public class BookResult
{

    //open library id
    [JsonPropertyName("key")]
    public string Key { get; set; } = "";
    // book title
    [JsonPropertyName("title")]
    public string Title { get; set; } = "";

    // book can have many authors, if missing, the list stays empty
    [JsonPropertyName("author_name")]
    public List<string> AuthorNames { get; set; } = new List<string>();

    // publishing yeat, if year missing -> 0
    [JsonPropertyName("publishing_year")]
    public int PublishingYear { get; set; }

    //book cover. if not cover -> 0
    [JsonPropertyName("cover_id")]
    public int CoverId { get; set; }

    [JsonPropertyName("edition_count")]
    public int EditionCount { get; set; }

}
