using System.Security.Cryptography.X509Certificates;

namespace NZWalks.API.Models.Domain
{
    public class Walk
    {
       public Guid Id {set; get;}
       public string Name {set; get;}
       public string Description {set; get;}
       public double LengthInKm {set; get;}
       public string WalkImageUrl {set; get;}
       public Guid RegionId {set; get;}
       public Guid DifficultyId {set; get;}


       // Navigation properties
       public Difficulty Difficulty {get; set;}
       public Region Region {get; set;}
    }
}