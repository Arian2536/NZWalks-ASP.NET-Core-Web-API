using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;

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


             // Get Data from Database - Domain models
            var regionsDomain = dbContext.Regions.ToList();
            
            
            // Map Domain Models to DTOs
            var regionsDto = new List<RegionDto>();
            foreach (var regionDomain in regionsDomain)
            {
                regionsDto.Add(new RegionDto()
                {
                    
                    Id = regionDomain.Id,
                    Code = regionDomain.Code,
                    Name = regionDomain.Name,
                    RegionImageUrl = regionDomain.RegionImageUrl    
                });

            }

            // Retun DTOs
            return Ok(regionsDto);
        }


        // GET SINGLE REGION (Get Region By ID)
        // GET: http://localhost:5066/api/regions/{id}
       [HttpGet]
       [Route("{id:Guid}")]
       public IActionResult GetById([FromRoute] Guid id)
        {
           // var region =  dbContext.Regions.Find(id);
            // Get egion Domain Model From Database

           
            var region =  dbContext.Regions.FirstOrDefault(x => x.Id == id);
            
            if (region == null)
            {
            return NotFound();
            }

            // Map/Convert Region Domain Model to Region DTO
            var regionDto = new RegionDto
            {
                    Id = region.Id,
                    Code =  region.Code,
                    Name = region.Name,
                    RegionImageUrl = region.RegionImageUrl          
            };

            // Return DTO back to client
            return Ok(regionDto);

            
        } 
         // POST To Create New Region
        // POST: http://localhost:5066/api/regions
        [HttpPost]
        public IActionResult Create([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
           //  Map or Convert DTO to Domain Model
           var regionDomainModel = new Region
           {
               Code = addRegionRequestDto.Code,
               Name = addRegionRequestDto.Name,
               RegionImageUrl = addRegionRequestDto.RegionImageUrl,

           };
           // Use Domain Model to create Region
           dbContext.Regions.Add(regionDomainModel);
           dbContext.SaveChanges();

            // Map Domain model back to DTO
            var regionDto = new RegionDto
            {
                Id = regionDomainModel.Id,
                Code = regionDomainModel.Code,
                Name = regionDomainModel.Name,
                RegionImageUrl = regionDomainModel.RegionImageUrl
            };


           return CreatedAtAction(nameof(GetById), new {id = regionDomainModel.Id }, regionDomainModel);
        }
    }

}
