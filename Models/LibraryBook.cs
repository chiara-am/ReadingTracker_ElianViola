using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker_ElianViola.Models
{
    public class LibraryBook
    {
        
        public string Key { get; set; }
        public string Title { get; set; }
        public string AuthorLabel { get; set; }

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




    }
}
