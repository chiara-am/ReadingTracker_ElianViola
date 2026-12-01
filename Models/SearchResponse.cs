using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ReadingTracker_ElianViola.Models
{


    //reply ffrom the open library search
    public class SearchResponse
    {
        //how many books matched in total
        [JsonPropertyName("numFound")]
        public int NumFound { get; set; }


        //the list if books. epmty list if nothing come back
        [JsonPropertyName("docs")]
        public List<BookResult> Books { get; set; } = new List<BookResult>();

    
    }















}
