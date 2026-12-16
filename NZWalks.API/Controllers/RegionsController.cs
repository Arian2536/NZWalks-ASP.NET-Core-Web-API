using System.Reflection.Metadata.Ecma335;
using System.Security.Permissions;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Controllers
{
    // GET: https://localhost:PORT/api/regions
    [Route("api/[controller]")]
    [ApiController]

    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;

        public RegionsController(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        
            
        // GET ALL REGIONS
        // GET: // GET: https://localhost:Portnumber/api/regions
        [HttpGet]
        public IActionResult GetAll()
        {






           /*
           var regions = new List<Region>
           {

                new Region
                {
                    Id = Guid.NewGuid(),
                    Name = "Auckland Region",
                    Code = "AKL",
                    RegionImageUrl = "https://unsplash.com/de/fotos/eine-luftaufnahme-von-oslo-bei-sonnenuntergang-mit-vielen-gebauden-und-lichtern-umgeben-vom-meer-norwegen-vY6GrOJJcoU"
                },
                 new Region
                {
                    Id = Guid.NewGuid(),
                    Name = "Wellington Region",
                    Code = "WLG",
                    RegionImageUrl = "https://www.istockphoto.com/en/photo/wellington-new-zealand-gm904044502-249323409?phrase=wellington"
                }
            }; */

            var regions = dbContext.Regions.ToList();

            return Ok(regions);
        }


        // GET SINGLE REGION (Get Region By ID)
       // GET: http://localhost:5066/api/regions/{id}
       [HttpGet]
       [Route("{id:Guid}")]
       public IActionResult GetById([FromRoute] Guid id)
        {
           // var region =  dbContext.Regions.Find(id);
            var region =  dbContext.Regions.FirstOrDefault(x => x.Id == id);
            
            if (region == null)
            {
            return NotFound();
            }

            return Ok(region);

            
        }
    }

}
