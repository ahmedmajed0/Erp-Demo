using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Organization
{
    public class OrganizationFormDto
    {
        public OrganizationFormDto()
        {
            OrganizationSizes = new List<OrganizationSizeDto>();
            OrganizationSectors = new List<OrganizationSectorDto>();
        }
        public OrganizationDto Organization { get; set; } = new();

        public IEnumerable<OrganizationSizeDto> OrganizationSizes { get; set; } 
        public IEnumerable<OrganizationSectorDto> OrganizationSectors { get; set; } 
    }
}
