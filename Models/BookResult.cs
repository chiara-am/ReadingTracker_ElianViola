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

    // publishing yeat, if year missing is 0
    [JsonPropertyName("first_publish_year")]
    public int FirstPublishYear { get; set; }

    //book cover. if not cover is 0
    [JsonPropertyName("cover_i")]
    public int CoverId { get; set; }

    [JsonPropertyName("edition_count")]
    public int EditionCount { get; set; }

    //average page count returned, OpenLibrary not always include page count
    [JsonPropertyName("number_of_pages_median")]
    public int TotalPages { get; set; } = 0;



    //joins the authior list into one text
    [JsonIgnore] //is not read from json
    public string AuthorText {

        get {
            //if no authors in the data, show a placeholder text
            if (AuthorNames.Count==0){
                return "Unknown author";
            }

            //joins the list into one text separated by commas
            return string.Join(",",AuthorNames);
        }
    }




    //builds the cover picture address from the cover number
    [JsonIgnore] //is not read from json
    public string CoverUrl
    {

        get
        {
            //if no cover use placeholder image instead
            if ( CoverId == 0)
            {
                return "placeholder.jpeg";
            }

            //open library cover address
            return "https://covers.openlibrary.org/b/id/" +CoverId+ "-M.jpg"; //m means medium size
        }
    }

}
