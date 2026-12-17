using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker_ElianViola.Models
{
    public class LibraryBook
    {

        public string Key { get; set; } = "";
        public string Title { get; set; } = "";
        public string AuthorLabel { get; set; } = "";

        public int FirstPublishYear { get; set; }
        public int CoverId { get; set; }

        //builds the cover picture address form the cover number
        public string CoverUrl
        {
            get {

                //If no cover avialable, show placeholder
                if (CoverId == 0) {
                    return "placeholder.jpeg";
                }

                return "https://covers.openlibrary.org/b/id/" 
                    +CoverId+ "-M.jpg";

            }


        }


        //reading status: want to read, currently reading and completed
        public string Status { get; set; } = "Want to read";


        //progress: page user is on and the total pages
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        //rating 0 to 5 and review
        public int Rating { get; set; }
        public String Review { get; set; } = "";




    }
}
