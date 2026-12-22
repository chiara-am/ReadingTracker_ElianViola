using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ReadingTracker_ElianViola.Models
{
    public class LibraryBook
    {

        public string Key { get; set; } = "";
        public string Title { get; set; } = "";
        public string AuthorLabel { get; set; } = "";

        public int FirstPublishYear { get; set; }
        public int CoverId { get; set; }

        //file name of a cover the user picked. empty if none
        public string CustomCover { get; set; } = "";

        //motnh the book was completed (like 202-12) empty if not completed
        public string CompleteMonth { get; set; } = "";



        //builds the cover picture address form the cover number
        
        [JsonIgnore]
       public string CoverUrl
        {
            get
            {
                //the user picked their own cover, so it uses that file
                if (CustomCover != "")
                {
                    string path = Path.Combine(FileSystem.AppDataDirectory, CustomCover);
                    if (File.Exists(path))
                    {
                        return path;
                    }
                }


                //If no cover avialable, show placeholder
                if (CoverId == 0)
                {
                    return "placeholder.jpeg";
                }

                return "https://covers.openlibrary.org/b/id/"
                    + CoverId + "-M.jpg";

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


        //builds a text like page 50 of 300
        [JsonIgnore]
        public string ProgressText
        {
            get
            {
                //if no total pages entered yet show short text
                if (TotalPages == 0)
                {
                    return "No progress yet";

                }

                return "Page " + CurrentPage + " of " + TotalPages;
            }
        }

        //builds a text like rating 4/5 
        [JsonIgnore]
        public string RatingText
        {
            get
            {
                return "Rating: " + Rating + " /5";
            }
        }




    }

}
