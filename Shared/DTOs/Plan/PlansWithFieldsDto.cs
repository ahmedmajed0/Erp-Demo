using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Package
{
    public class PlansWithFieldsDto
    {
        public PlansWithFieldsDto()
        {
            Plan = new PlanDto();
            PlanFields = new List<PlanFieldDto>();
        }
        public PlanDto Plan { get; set; }
        public List<PlanFieldDto> PlanFields { get; set; }
    }
}
